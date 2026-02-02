namespace audio_processing_service.Infrastructure.AudioProcessing.Transcription;

using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using audio_processing_service.Application.Ports.Out;
using audio_processing_service.Infrastructure.AudioProcessing.Summarization;
using Microsoft.Extensions.Logging;

public sealed class GroqAudioSummaryExtractor : IAudioSummaryExtractor
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    private static readonly IReadOnlyDictionary<string, string> LanguageNameToIso =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["english"] = "en",
            ["spanish"] = "es",
            ["portuguese"] = "pt",
            ["french"] = "fr",
            ["german"] = "de",
            ["italian"] = "it",
            ["dutch"] = "nl",
            ["russian"] = "ru",
            ["japanese"] = "ja",
            ["korean"] = "ko",
            ["chinese"] = "zh",
            ["arabic"] = "ar",
            ["hindi"] = "hi",
            ["turkish"] = "tr",
            ["polish"] = "pl",
            ["swedish"] = "sv",
            ["norwegian"] = "no",
            ["danish"] = "da",
            ["finnish"] = "fi",
            ["ukrainian"] = "uk",
            ["greek"] = "el"
        };

    private readonly GroqOptions _options;
    private readonly OpenRouterOptions _openRouterOptions;
    private readonly HttpClient _httpClient;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<GroqAudioSummaryExtractor> _logger;

    public GroqAudioSummaryExtractor(
        GroqOptions options,
        HttpClient httpClient,
        OpenRouterOptions openRouterOptions,
        IHttpClientFactory httpClientFactory,
        ILogger<GroqAudioSummaryExtractor> logger)
    {
        _options = options;
        _httpClient = httpClient;
        _openRouterOptions = openRouterOptions;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<AudioSummaryExtraction> ExtractAsync(
        AudioSummaryRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        if (request.Content is null)
        {
            throw new ArgumentNullException(nameof(request.Content));
        }

        var startTime = DateTimeOffset.UtcNow;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation("Starting audio transcription at {StartTimeUtc}.", startTime);

        var transcriptionResponse = await TranscribeAsync(request, cancellationToken);
        var transcription = transcriptionResponse.Text ?? string.Empty;
        var detectedLanguage = NormalizeDetectedLanguage(transcriptionResponse.Language);
        var summary = await GenerateSummaryAsync(transcription, detectedLanguage, cancellationToken);

        stopwatch.Stop();
        var endTime = DateTimeOffset.UtcNow;

        _logger.LogInformation(
            "Finished audio transcription at {EndTimeUtc}. DurationMs: {DurationMs}",
            endTime,
            stopwatch.ElapsedMilliseconds);

        return new AudioSummaryExtraction(summary, transcription, detectedLanguage);
    }

    private async Task<GroqTranscriptionResponse> TranscribeAsync(
        AudioSummaryRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new InvalidOperationException("Groq API key is not configured.");
        }

        if (request.Content.CanSeek)
        {
            request.Content.Position = 0;
        }

        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(_options.Model), "model");
        form.Add(new StringContent("0"), "temperature");
        form.Add(new StringContent("verbose_json"), "response_format");

        using var fileContent = new StreamContent(request.Content);
        if (!string.IsNullOrWhiteSpace(request.ContentType))
        {
            fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(request.ContentType);
        }

        var fileName = string.IsNullOrWhiteSpace(request.FileName) ? "audio" : request.FileName;
        form.Add(fileContent, "file", fileName);

        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "audio/transcriptions")
        {
            Content = form
        };

        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var payload = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Groq transcription failed with status {(int)response.StatusCode}. {payload}");
        }

        var transcription = DeserializeTranscription(payload);
        if (transcription is null || string.IsNullOrWhiteSpace(transcription.Text))
        {
            throw new InvalidOperationException("Groq transcription returned an empty response.");
        }

        return transcription;
    }

    private static GroqTranscriptionResponse? DeserializeTranscription(string payload)
    {
        return JsonSerializer.Deserialize<GroqTranscriptionResponse>(payload, SerializerOptions);
    }

    private async Task<string> GenerateSummaryAsync(
        string transcription,
        string? detectedLanguage,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(transcription))
        {
            return string.Empty;
        }

        if (string.IsNullOrWhiteSpace(_openRouterOptions.ApiKey))
        {
            throw new InvalidOperationException("OpenRouter API key is not configured.");
        }

        var client = _httpClientFactory.CreateClient("OpenRouter");
        var request = new OpenRouterChatRequest(
            _openRouterOptions.Model,
            BuildSummaryMessages(transcription, detectedLanguage),
            _openRouterOptions.ReasoningEnabled ? new OpenRouterReasoning(true) : null);

        var payload = JsonSerializer.Serialize(request, SerializerOptions);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
        {
            Content = new StringContent(payload, Encoding.UTF8, "application/json")
        };

        httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _openRouterOptions.ApiKey);
        httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await client.SendAsync(
            httpRequest,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var responsePayload = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"OpenRouter summary failed with status {(int)response.StatusCode}. {responsePayload}");
        }

        var chatResponse = JsonSerializer.Deserialize<OpenRouterChatResponse>(responsePayload, SerializerOptions);
        var summary = chatResponse?.Choices?.FirstOrDefault()?.Message?.Content;
        if (string.IsNullOrWhiteSpace(summary))
        {
            throw new InvalidOperationException("OpenRouter summary returned an empty response.");
        }

        return summary.Trim();
    }

    private static IReadOnlyList<OpenRouterChatMessage> BuildSummaryMessages(
        string transcription,
        string? detectedLanguage)
    {
        var languageHint = string.IsNullOrWhiteSpace(detectedLanguage) ? "unknown" : detectedLanguage;
        var prompt = $"""
            Resume la siguiente transcripción de audio de forma clara y concisa.
            Debes responder en el mismo idioma de la transcripción (no traduzcas).
            Devuelve solo el resumen, sin títulos ni listas.
            Idioma detectado (ISO-639-1): {languageHint}

            Transcripción:
            \"\"\"
            {transcription}
            \"\"\"
            """;

        return new[]
        {
            new OpenRouterChatMessage("system", "You summarize audio transcripts faithfully and concisely."),
            new OpenRouterChatMessage("user", prompt)
        };
    }

    private static string? NormalizeDetectedLanguage(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return null;
        }

        var normalized = language.Trim().ToLowerInvariant();
        if (normalized.Length == 2 && normalized.All(char.IsLetter))
        {
            return normalized;
        }

        var hyphenIndex = normalized.IndexOf('-');
        if (hyphenIndex > 0)
        {
            var prefix = normalized[..hyphenIndex].Trim();
            if (prefix.Length == 2 && prefix.All(char.IsLetter))
            {
                return prefix;
            }
        }

        var trimmed = normalized;
        var separatorIndex = trimmed.IndexOfAny(new[] { '(', '[', '{' });
        if (separatorIndex > 0)
        {
            trimmed = trimmed[..separatorIndex].Trim();
        }

        if (LanguageNameToIso.TryGetValue(trimmed, out var iso))
        {
            return iso;
        }

        return null;
    }

    private sealed class GroqTranscriptionResponse
    {
        [JsonPropertyName("text")]
        public string? Text { get; init; }

        [JsonPropertyName("language")]
        public string? Language { get; init; }
    }

    private sealed record OpenRouterChatRequest(
        [property: JsonPropertyName("model")] string Model,
        [property: JsonPropertyName("messages")] IReadOnlyList<OpenRouterChatMessage> Messages,
        [property: JsonPropertyName("reasoning")] OpenRouterReasoning? Reasoning);

    private sealed record OpenRouterChatMessage(
        [property: JsonPropertyName("role")] string Role,
        [property: JsonPropertyName("content")] string Content);

    private sealed record OpenRouterReasoning(
        [property: JsonPropertyName("enabled")] bool Enabled);

    private sealed class OpenRouterChatResponse
    {
        [JsonPropertyName("choices")]
        public IReadOnlyList<OpenRouterChatChoice>? Choices { get; init; }
    }

    private sealed class OpenRouterChatChoice
    {
        [JsonPropertyName("message")]
        public OpenRouterChatMessage? Message { get; init; }
    }
}
