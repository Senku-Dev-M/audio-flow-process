namespace audio_processing_service.Adapters.In.WebApi.DependencyInjection;

using audio_processing_service.Adapters.In.WebApi.Controllers;
using audio_processing_service.Adapters.In.WebApi.Filters;
using audio_processing_service.Adapters.In.WebApi.Services;
using audio_processing_service.Adapters.In.WebApi.Validation;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IMvcBuilder AddWebApiControllers(this IServiceCollection services)
    {
        return services
            .AddControllers(options =>
            {
                options.Filters.Add<InvalidAudioExceptionFilter>();
                options.Filters.Add<RequestCanceledExceptionFilter>();
            })
            .AddApplicationPart(typeof(AudioController).Assembly);
    }

    public static IServiceCollection AddWebApiAdapterServices(this IServiceCollection services)
    {
        services.AddScoped<IUploadAudioRequestValidator, UploadAudioRequestValidator>();
        services.AddScoped<IUserIdResolver, UserIdResolver>();

        return services;
    }
}
