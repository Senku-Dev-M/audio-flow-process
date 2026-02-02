namespace audio_processing_service.Application.Ports.In;

using audio_processing_service.Application.UseCases.GetAudiosByUser;

public interface IGetAudiosByUserUseCase
{
    Task<IReadOnlyList<GetAudiosByUserItem>> GetByUserIdAsync(
        GetAudiosByUserQuery query,
        CancellationToken cancellationToken = default);
}
