namespace audio_processing_service.Application.DependencyInjection;

using audio_processing_service.Application.Ports.In;
using audio_processing_service.Application.UseCases.GetAudioById;
using audio_processing_service.Application.UseCases.GetAudiosByUser;
using audio_processing_service.Application.UseCases.UploadAudio;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IGetAudioByIdUseCase, GetAudioByIdHandler>();
        services.AddScoped<IGetAudioByIdQueryValidator, GetAudioByIdQueryValidator>();
        services.AddScoped<IGetAudiosByUserUseCase, GetAudiosByUserHandler>();
        services.AddScoped<IGetAudiosByUserQueryValidator, GetAudiosByUserQueryValidator>();
        services.AddScoped<IUploadAudioUseCase, UploadAudioHandler>();
        services.AddScoped<IUploadAudioCommandValidator, UploadAudioCommandValidator>();

        return services;
    }
}
