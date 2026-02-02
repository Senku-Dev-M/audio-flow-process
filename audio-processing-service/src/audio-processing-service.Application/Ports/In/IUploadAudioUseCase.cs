namespace audio_processing_service.Application.Ports.In;

using audio_processing_service.Application.UseCases.UploadAudio;

public interface IUploadAudioUseCase
{
    Task<UploadAudioResult> UploadAsync(UploadAudioCommand command, CancellationToken cancellationToken = default);
}
