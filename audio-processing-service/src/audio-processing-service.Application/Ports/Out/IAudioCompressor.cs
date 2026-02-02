namespace audio_processing_service.Application.Ports.Out;

public interface IAudioCompressor
{
    Task<CompressedAudio> CompressToAacAsync(Stream content, CancellationToken cancellationToken = default);
}

public sealed record CompressedAudio(Stream Content, string MimeType, long FileSize);
