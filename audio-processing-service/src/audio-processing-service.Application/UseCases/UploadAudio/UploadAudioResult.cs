namespace audio_processing_service.Application.UseCases.UploadAudio;

public sealed record UploadAudioResult(Guid Id, string FileUrl, DateTimeOffset UploadedAt);
