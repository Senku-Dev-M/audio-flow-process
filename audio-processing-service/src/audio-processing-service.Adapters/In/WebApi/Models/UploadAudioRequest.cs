namespace audio_processing_service.Adapters.In.WebApi.Models;

using Microsoft.AspNetCore.Http;

public sealed class UploadAudioRequest
{
    public string? UserId { get; init; }

    public IFormFile? File { get; init; }
}
