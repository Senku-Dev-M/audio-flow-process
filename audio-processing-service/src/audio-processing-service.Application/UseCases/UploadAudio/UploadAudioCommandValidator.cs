namespace audio_processing_service.Application.UseCases.UploadAudio;

using audio_processing_service.Domain.Exceptions;

public sealed class UploadAudioCommandValidator : IUploadAudioCommandValidator
{
    public void Validate(UploadAudioCommand command)
    {
        if (command is null)
        {
            throw new InvalidAudioException("Upload command is required.");
        }

        if (string.IsNullOrWhiteSpace(command.OriginalFileName))
        {
            throw new InvalidAudioException("Original file name is required.");
        }

        if (string.IsNullOrWhiteSpace(command.MimeType))
        {
            throw new InvalidAudioException("Mime type is required.");
        }

        if (command.Content is null)
        {
            throw new InvalidAudioException("File content is required.");
        }

        if (!command.MimeType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidAudioException("Only audio files are allowed.");
        }

        if (command.FileSize <= 0)
        {
            throw new InvalidAudioException("File size must be greater than zero.");
        }

    }
}
