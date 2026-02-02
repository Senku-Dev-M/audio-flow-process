namespace audio_processing_service.Application.UseCases.GetAudiosByUser;

using audio_processing_service.Application.Ports.In;
using audio_processing_service.Application.Ports.Out;

public sealed class GetAudiosByUserHandler : IGetAudiosByUserUseCase
{
    private readonly IAudioRepository _audioRepository;
    private readonly IGetAudiosByUserQueryValidator _queryValidator;

    public GetAudiosByUserHandler(
        IAudioRepository audioRepository,
        IGetAudiosByUserQueryValidator queryValidator)
    {
        _audioRepository = audioRepository;
        _queryValidator = queryValidator;
    }

    public async Task<IReadOnlyList<GetAudiosByUserItem>> GetByUserIdAsync(
        GetAudiosByUserQuery query,
        CancellationToken cancellationToken = default)
    {
        _queryValidator.Validate(query);

        var audioFiles = await _audioRepository.GetByUserIdAsync(query.UserId, cancellationToken);

        return audioFiles
            .Select(audioFile => new GetAudiosByUserItem(
                audioFile.Id,
                audioFile.UserId,
                audioFile.OriginalFilename,
                audioFile.MimeType,
                audioFile.FileSize,
                audioFile.FileUrl,
                audioFile.UploadedAt,
                audioFile.Summary,
                audioFile.Language))
            .ToList();
    }
}
