namespace audio_processing_service.Application.Ports.Out;

using audio_processing_service.Domain.Entities;

public interface IAudioRepository
{
    Task AddAsync(AudioFile audioFile, CancellationToken cancellationToken = default);
    Task<AudioFile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AudioFile>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default);
}
