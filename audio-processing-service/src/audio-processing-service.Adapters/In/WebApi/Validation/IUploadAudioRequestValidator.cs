namespace audio_processing_service.Adapters.In.WebApi.Validation;

using audio_processing_service.Adapters.In.WebApi.Models;

public interface IUploadAudioRequestValidator
{
    void Validate(UploadAudioRequest request);
}
