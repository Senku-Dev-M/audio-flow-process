namespace audio_processing_service.Application.UseCases.GetAudiosByUser;

using audio_processing_service.Domain.Exceptions;

public sealed class GetAudiosByUserQueryValidator : IGetAudiosByUserQueryValidator
{
    public void Validate(GetAudiosByUserQuery query)
    {
        if (query is null)
        {
            throw new InvalidAudioException("Audio query is required.");
        }

        if (string.IsNullOrWhiteSpace(query.UserId))
        {
            throw new InvalidAudioException("User id is required.");
        }
    }
}
