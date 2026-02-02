namespace audio_processing_service.Infrastructure.DependencyInjection;

using audio_processing_service.Application.Ports.Out;
using audio_processing_service.Infrastructure.AudioProcessing.Compression;
using audio_processing_service.Infrastructure.AudioProcessing.Summarization;
using audio_processing_service.Infrastructure.AudioProcessing.Transcription;
using audio_processing_service.Infrastructure.FileStorage;
using audio_processing_service.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddAudioPersistence(configuration);
        services.AddAudioStorage(configuration);
        services.AddAudioCompression(configuration);
        services.AddAudioSummaryExtraction(configuration);

        return services;
    }

    public static IServiceCollection AddAudioPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AudioProcessing");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'AudioProcessing' is not configured.");
        }

        services.AddDbContext<AudioDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsqlOptions =>
            {
                npgsqlOptions.CommandTimeout(60);
                npgsqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(5), null);
            });
        });

        services.AddScoped<IAudioRepository, AudioRepositoryEf>();

        return services;
    }

    public static IServiceCollection AddAudioStorage(this IServiceCollection services, IConfiguration configuration)
    {
        var supabaseUrl = configuration["NEXT_PUBLIC_SUPABASE_URL"] ?? configuration["Supabase:Url"];
        var supabaseAnonKey = configuration["NEXT_PUBLIC_SUPABASE_ANON_KEY"] ?? configuration["Supabase:AnonKey"];
        var supabaseBucket = configuration["Supabase:StorageBucket"] ?? "audio-files";

        if (string.IsNullOrWhiteSpace(supabaseUrl))
        {
            throw new InvalidOperationException("Supabase URL is not configured.");
        }

        if (string.IsNullOrWhiteSpace(supabaseAnonKey))
        {
            throw new InvalidOperationException("Supabase anon key is not configured.");
        }

        var storageOptions = new SupabaseStorageOptions
        {
            Url = supabaseUrl,
            AnonKey = supabaseAnonKey,
            Bucket = supabaseBucket
        };

        services.AddSingleton(storageOptions);
        services.AddHttpClient<IAudioStorage, SupabaseAudioStorage>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<SupabaseStorageOptions>();
            client.BaseAddress = new Uri(options.Url.TrimEnd('/') + "/");
        });

        return services;
    }

    public static IServiceCollection AddAudioCompression(this IServiceCollection services, IConfiguration configuration)
    {
        var ffmpegPath = configuration["Ffmpeg:Path"];
        var options = string.IsNullOrWhiteSpace(ffmpegPath)
            ? new FfmpegOptions()
            : new FfmpegOptions { BinaryPath = ffmpegPath };

        services.AddSingleton(options);
        services.AddScoped<IAudioCompressor, FfmpegAudioCompressor>();

        return services;
    }

    public static IServiceCollection AddAudioSummaryExtraction(this IServiceCollection services, IConfiguration configuration)
    {
        var apiKey = configuration["GROQ_API_KEY"] ?? configuration["Groq:ApiKey"];
        var baseUrl = configuration["Groq:BaseUrl"];
        var model = configuration["Groq:Model"];
        var openRouterApiKey = configuration["OPENROUTER_API_KEY"] ?? configuration["OpenRouter:ApiKey"];
        var openRouterBaseUrl = configuration["OpenRouter:BaseUrl"];
        var openRouterModel = configuration["OpenRouter:Model"];
        var openRouterReasoningEnabled = configuration.GetValue<bool?>("OpenRouter:ReasoningEnabled");

        var options = new GroqOptions
        {
            ApiKey = apiKey ?? string.Empty,
            BaseUrl = string.IsNullOrWhiteSpace(baseUrl) ? "https://api.groq.com/openai/v1/" : baseUrl,
            Model = string.IsNullOrWhiteSpace(model) ? "whisper-large-v3" : model
        };

        var openRouterOptions = new OpenRouterOptions
        {
            ApiKey = openRouterApiKey ?? string.Empty,
            BaseUrl = string.IsNullOrWhiteSpace(openRouterBaseUrl) ? "https://openrouter.ai/api/v1/" : openRouterBaseUrl,
            Model = string.IsNullOrWhiteSpace(openRouterModel)
                ? "arcee-ai/trinity-large-preview:free"
                : openRouterModel,
            ReasoningEnabled = openRouterReasoningEnabled ?? true
        };

        services.AddSingleton(options);
        services.AddSingleton(openRouterOptions);
        services.AddHttpClient<IAudioSummaryExtractor, GroqAudioSummaryExtractor>((serviceProvider, client) =>
        {
            var groqOptions = serviceProvider.GetRequiredService<GroqOptions>();
            client.BaseAddress = new Uri(groqOptions.BaseUrl.TrimEnd('/') + "/");
        });
        services.AddHttpClient("OpenRouter", (serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<OpenRouterOptions>();
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
        });

        return services;
    }
}
