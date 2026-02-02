namespace audio_processing_service.Application.UseCases.UploadAudio;

public sealed record UploadAudioCommand(
    string? UserId,
    string OriginalFileName,
    string MimeType,
    long FileSize,
    Stream Content);
