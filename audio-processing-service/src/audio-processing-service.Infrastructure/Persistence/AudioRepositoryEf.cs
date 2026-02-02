namespace audio_processing_service.Infrastructure.Persistence;

using audio_processing_service.Application.Ports.Out;
using audio_processing_service.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public sealed class AudioRepositoryEf : IAudioRepository
{
    private readonly AudioDbContext _dbContext;

    public AudioRepositoryEf(AudioDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(AudioFile audioFile, CancellationToken cancellationToken = default)
    {
        _dbContext.AudioFiles.Add(audioFile);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<AudioFile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AudioFiles.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<AudioFile>> GetByUserIdAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.AudioFiles
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UploadedAt)
            .ToListAsync(cancellationToken);
    }
}
