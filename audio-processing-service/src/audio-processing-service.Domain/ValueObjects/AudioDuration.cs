namespace audio_processing_service.Domain.ValueObjects;

public readonly record struct AudioDuration(TimeSpan Value)
{
    public static AudioDuration Zero => new(TimeSpan.Zero);
}
