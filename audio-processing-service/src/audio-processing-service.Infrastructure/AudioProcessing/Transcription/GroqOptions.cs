namespace audio_processing_service.Infrastructure.AudioProcessing.Transcription;

public sealed class GroqOptions
{
    public string ApiKey { get; init; } = string.Empty;
    public string BaseUrl { get; init; } = "https://api.groq.com/openai/v1/";
    public string Model { get; init; } = "whisper-large-v3";
}
