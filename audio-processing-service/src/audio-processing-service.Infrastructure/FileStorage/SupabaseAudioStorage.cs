namespace audio_processing_service.Infrastructure.FileStorage;

using System.Net.Http.Headers;
using audio_processing_service.Application.Ports.Out;

public sealed class SupabaseAudioStorage : IAudioStorage
{
    private readonly HttpClient _httpClient;
    private readonly SupabaseStorageOptions _options;

    public SupabaseAudioStorage(HttpClient httpClient, SupabaseStorageOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<StoredAudioFile> UploadAsync(
        string storedFileName,
        Stream content,
        string mimeType,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
        {
            throw new ArgumentException("Stored file name is required.", nameof(storedFileName));
        }

        if (string.IsNullOrWhiteSpace(_options.Url))
        {
            throw new InvalidOperationException("Supabase URL is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.AnonKey))
        {
            throw new InvalidOperationException("Supabase anon key is not configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.Bucket))
        {
            throw new InvalidOperationException("Supabase bucket is not configured.");
        }

        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"storage/v1/object/{_options.Bucket}/{storedFileName}");

        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.AnonKey);
        request.Headers.Add("apikey", _options.AnonKey);

        var contentType = string.IsNullOrWhiteSpace(mimeType) ? "application/octet-stream" : mimeType;
        request.Content = new StreamContent(content);
        request.Content.Headers.ContentType = new MediaTypeHeaderValue(contentType);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                $"Supabase storage upload failed: {(int)response.StatusCode} {response.ReasonPhrase}. {errorBody}");
        }

        var fileUrl = $"{_options.Url.TrimEnd('/')}/storage/v1/object/public/{_options.Bucket}/{storedFileName}";
        return new StoredAudioFile(storedFileName, fileUrl);
    }
}
