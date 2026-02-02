namespace audio_processing_service.Application.Ports.Out;

public interface IAudioSummaryExtractor
{
    Task<AudioSummaryExtraction> ExtractAsync(AudioSummaryRequest request, CancellationToken cancellationToken = default);
}

public sealed record AudioSummaryRequest(string FileName, string ContentType, Stream Content);

public sealed record AudioSummaryExtraction(string Summary, string Transcription, string? Language);
