namespace audio_processing_service.Application.Ports.In;

using audio_processing_service.Application.UseCases.GetAudioById;

public interface IGetAudioByIdUseCase
{
    Task<GetAudioByIdResult?> GetByIdAsync(GetAudioByIdQuery query, CancellationToken cancellationToken = default);
}
