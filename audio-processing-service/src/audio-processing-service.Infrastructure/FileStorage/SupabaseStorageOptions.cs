namespace audio_processing_service.Infrastructure.FileStorage;

public sealed class SupabaseStorageOptions
{
    public string Url { get; set; } = string.Empty;
    public string AnonKey { get; set; } = string.Empty;
    public string Bucket { get; set; } = "audio-files";
}
