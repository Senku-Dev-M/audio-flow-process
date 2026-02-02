namespace audio_processing_service.Application.UseCases.GetAudioById;

using audio_processing_service.Application.Ports.In;
using audio_processing_service.Application.Ports.Out;

public sealed class GetAudioByIdHandler : IGetAudioByIdUseCase
{
    private readonly IAudioRepository _audioRepository;
    private readonly IGetAudioByIdQueryValidator _queryValidator;

    public GetAudioByIdHandler(IAudioRepository audioRepository, IGetAudioByIdQueryValidator queryValidator)
    {
        _audioRepository = audioRepository;
        _queryValidator = queryValidator;
    }

    public async Task<GetAudioByIdResult?> GetByIdAsync(
        GetAudioByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        _queryValidator.Validate(query);

        var audioFile = await _audioRepository.GetByIdAsync(query.Id, cancellationToken);
        if (audioFile is null)
        {
            return null;
        }

        return new GetAudioByIdResult(
            audioFile.Id,
            audioFile.UserId,
            audioFile.OriginalFilename,
            audioFile.MimeType,
            audioFile.FileSize,
            audioFile.FileUrl,
            audioFile.UploadedAt,
            audioFile.Summary,
            audioFile.Transcription,
            audioFile.Language);
    }
}
