namespace audio_processing_service.Application.UseCases.GetAudioById;

public sealed record GetAudioByIdResult(
    Guid Id,
    string? UserId,
    string OriginalFileName,
    string MimeType,
    long FileSize,
    string FileUrl,
    DateTimeOffset UploadedAt,
    string Summary,
    string Transcription,
    string? Language);
