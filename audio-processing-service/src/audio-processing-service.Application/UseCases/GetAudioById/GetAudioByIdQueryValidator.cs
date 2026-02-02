namespace audio_processing_service.Application.UseCases.GetAudioById;

using audio_processing_service.Domain.Exceptions;

public sealed class GetAudioByIdQueryValidator : IGetAudioByIdQueryValidator
{
    public void Validate(GetAudioByIdQuery query)
    {
        if (query is null)
        {
            throw new InvalidAudioException("Audio query is required.");
        }

        if (query.Id == Guid.Empty)
        {
            throw new InvalidAudioException("Audio id is required.");
        }
    }
}
