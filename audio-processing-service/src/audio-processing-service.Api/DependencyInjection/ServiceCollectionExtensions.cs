namespace audio_processing_service.Api.DependencyInjection;

using audio_processing_service.Adapters.In.WebApi.DependencyInjection;
using audio_processing_service.Application.DependencyInjection;
using audio_processing_service.Infrastructure.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAudioProcessingService(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddWebApiControllers();
        services.AddWebApiAdapterServices();
        services.AddApplicationServices();
        services.AddInfrastructureServices(configuration);
        services.AddSwaggerDocumentation();

        return services;
    }

    private static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }
}
