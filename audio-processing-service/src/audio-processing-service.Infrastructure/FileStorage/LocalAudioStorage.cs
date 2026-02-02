namespace audio_processing_service.Infrastructure.FileStorage;

using audio_processing_service.Application.Ports.Out;

public sealed class LocalAudioStorage : IAudioStorage
{
    private readonly string _basePath;

    public LocalAudioStorage(string basePath)
    {
        _basePath = basePath;
        Directory.CreateDirectory(_basePath);
    }

    public async Task<StoredAudioFile> UploadAsync(
        string storedFileName,
        Stream content,
        string mimeType,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(storedFileName);
        var fullPath = Path.Combine(_basePath, safeFileName);

        await using var fileStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await content.CopyToAsync(fileStream, cancellationToken);

        return new StoredAudioFile(safeFileName, fullPath);
    }
}
