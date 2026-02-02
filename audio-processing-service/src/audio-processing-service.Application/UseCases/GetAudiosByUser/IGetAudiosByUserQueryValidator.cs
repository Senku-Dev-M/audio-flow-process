namespace audio_processing_service.Application.UseCases.GetAudiosByUser;

public interface IGetAudiosByUserQueryValidator
{
    void Validate(GetAudiosByUserQuery query);
}
