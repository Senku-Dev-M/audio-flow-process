namespace audio_processing_service.Application.Ports.Out;

public sealed record StoredAudioFile(string StoredFileName, string FileUrl);

public interface IAudioStorage
{
    Task<StoredAudioFile> UploadAsync(
        string storedFileName,
        Stream content,
        string mimeType,
        CancellationToken cancellationToken = default);
}
