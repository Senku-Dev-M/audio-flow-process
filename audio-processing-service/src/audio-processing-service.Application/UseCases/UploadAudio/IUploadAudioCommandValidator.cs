namespace audio_processing_service.Application.UseCases.UploadAudio;

public interface IUploadAudioCommandValidator
{
    void Validate(UploadAudioCommand command);
}
