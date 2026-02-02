namespace audio_processing_service.Adapters.In.WebApi.Validation;

using audio_processing_service.Adapters.In.WebApi.Models;
using audio_processing_service.Domain.Exceptions;

public sealed class UploadAudioRequestValidator : IUploadAudioRequestValidator
{
    public void Validate(UploadAudioRequest request)
    {
        if (request?.File is null || request.File.Length == 0)
        {
            throw new InvalidAudioException("File is required.");
        }

        if (string.IsNullOrWhiteSpace(request.File.ContentType) ||
            !request.File.ContentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidAudioException("Only audio files are allowed.");
        }
    }
}
