namespace audio_processing_service.Adapters.In.WebApi.Models;

public sealed record UploadAudioResponse(Guid Id, string FileUrl, DateTimeOffset UploadedAt);
