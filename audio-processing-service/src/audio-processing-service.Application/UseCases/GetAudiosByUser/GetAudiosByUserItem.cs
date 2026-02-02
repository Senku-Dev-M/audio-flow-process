namespace audio_processing_service.Application.UseCases.GetAudiosByUser;

public sealed record GetAudiosByUserItem(
    Guid Id,
    string? UserId,
    string OriginalFileName,
    string MimeType,
    long FileSize,
    string FileUrl,
    DateTimeOffset UploadedAt,
    string Summary,
    string? Language);
