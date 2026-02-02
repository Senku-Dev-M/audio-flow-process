namespace audio_processing_service.Domain.Exceptions;

public sealed class InvalidAudioException : Exception
{
    public InvalidAudioException()
    {
    }

    public InvalidAudioException(string message)
        : base(message)
    {
    }

    public InvalidAudioException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
