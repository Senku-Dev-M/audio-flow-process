namespace audio_processing_service.Infrastructure.AudioProcessing.Summarization;

public sealed class OpenRouterOptions
{
    public string ApiKey { get; init; } = string.Empty;
    public string BaseUrl { get; init; } = "https://openrouter.ai/api/v1/";
    public string Model { get; init; } = "arcee-ai/trinity-large-preview:free";
    public bool ReasoningEnabled { get; init; } = true;
}
