namespace audio_processing_service.Application.UseCases.UploadAudio;

using audio_processing_service.Application.Ports.In;
using audio_processing_service.Application.Ports.Out;
using audio_processing_service.Domain.Entities;
using Microsoft.Extensions.Logging;

public sealed class UploadAudioHandler : IUploadAudioUseCase
{
    private readonly IAudioStorage _audioStorage;
    private readonly IAudioRepository _audioRepository;
    private readonly IAudioCompressor _audioCompressor;
    private readonly IAudioSummaryExtractor _audioSummaryExtractor;
    private readonly IUploadAudioCommandValidator _commandValidator;
    private readonly ILogger<UploadAudioHandler> _logger;

    public UploadAudioHandler(
        IAudioStorage audioStorage,
        IAudioRepository audioRepository,
        IAudioCompressor audioCompressor,
        IAudioSummaryExtractor audioSummaryExtractor,
        IUploadAudioCommandValidator commandValidator,
        ILogger<UploadAudioHandler> logger)
    {
        _audioStorage = audioStorage;
        _audioRepository = audioRepository;
        _audioCompressor = audioCompressor;
        _audioSummaryExtractor = audioSummaryExtractor;
        _commandValidator = commandValidator;
        _logger = logger;
    }

    public async Task<UploadAudioResult> UploadAsync(UploadAudioCommand command, CancellationToken cancellationToken = default)
    {
        _commandValidator.Validate(command);

        var sourcePath = await CreateTempSourceFileAsync(command.Content, cancellationToken);
        try
        {
            await using var compressionStream = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous);
            await using var transcriptionStream = new FileStream(
                sourcePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read,
                81920,
                FileOptions.Asynchronous);

            var compressionTask = _audioCompressor.CompressToAacAsync(compressionStream, cancellationToken);
            var extractionTask = _audioSummaryExtractor.ExtractAsync(
                new AudioSummaryRequest(command.OriginalFileName, command.MimeType, transcriptionStream),
                cancellationToken);

            await Task.WhenAll(compressionTask, extractionTask);

            var compressionResult = await compressionTask;
            var extractionResult = await extractionTask;

            await using var compressedContent = compressionResult.Content;
            var compressedMimeType = string.IsNullOrWhiteSpace(compressionResult.MimeType)
                ? "audio/aac"
                : compressionResult.MimeType;

            var audioId = Guid.NewGuid();
            var storedFileName = audioId.ToString("D");

            var storageResult = await _audioStorage.UploadAsync(
                storedFileName,
                compressedContent,
                compressedMimeType,
                cancellationToken);

            var uploadedAt = DateTimeOffset.UtcNow;

            var audioFile = new AudioFile(
                id: audioId,
                userId: command.UserId,
                originalFilename: command.OriginalFileName,
                storedFilename: storageResult.StoredFileName,
                mimeType: compressedMimeType,
                fileSize: compressionResult.FileSize,
                fileUrl: storageResult.FileUrl,
                transcription: extractionResult.Transcription,
                summary: extractionResult.Summary,
                language: extractionResult.Language,
                uploadedAt: uploadedAt);

            await _audioRepository.AddAsync(audioFile, cancellationToken);

            return new UploadAudioResult(audioFile.Id, audioFile.FileUrl, audioFile.UploadedAt);
        }
        finally
        {
            TryDeleteTempFile(sourcePath);
        }
    }

    private async Task<string> CreateTempSourceFileAsync(Stream content, CancellationToken cancellationToken)
    {
        if (content is null)
        {
            throw new ArgumentNullException(nameof(content));
        }

        if (content.CanSeek)
        {
            content.Position = 0;
        }

        var tempPath = Path.Combine(Path.GetTempPath(), $"audio-source-{Guid.NewGuid():N}.tmp");

        try
        {
            await using var fileStream = new FileStream(
                tempPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous);
            await content.CopyToAsync(fileStream, cancellationToken);
        }
        catch
        {
            TryDeleteTempFile(tempPath);
            throw;
        }

        return tempPath;
    }

    private void TryDeleteTempFile(string path)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to delete temporary audio source at {Path}", path);
        }
    }
}
