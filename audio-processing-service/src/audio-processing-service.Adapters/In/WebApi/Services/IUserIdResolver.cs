namespace audio_processing_service.Adapters.In.WebApi.Services;

using Microsoft.AspNetCore.Http;

public interface IUserIdResolver
{
    string? Resolve(string? queryUserId, string? requestUserId, IHeaderDictionary headers);
}
