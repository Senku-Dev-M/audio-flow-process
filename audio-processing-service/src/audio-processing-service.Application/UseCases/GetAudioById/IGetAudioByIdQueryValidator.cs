namespace audio_processing_service.Application.UseCases.GetAudioById;

public interface IGetAudioByIdQueryValidator
{
    void Validate(GetAudioByIdQuery query);
}
