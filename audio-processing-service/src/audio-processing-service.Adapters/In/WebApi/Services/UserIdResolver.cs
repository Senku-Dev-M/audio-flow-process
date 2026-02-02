namespace audio_processing_service.Adapters.In.WebApi.Services;

using Microsoft.AspNetCore.Http;

public sealed class UserIdResolver : IUserIdResolver
{
    public string? Resolve(string? queryUserId, string? requestUserId, IHeaderDictionary headers)
    {
        var resolvedUserId = string.IsNullOrWhiteSpace(queryUserId) ? null : queryUserId;

        if (string.IsNullOrWhiteSpace(resolvedUserId) &&
            headers.TryGetValue("X-User-Id", out var headerUserId))
        {
            resolvedUserId = headerUserId.ToString();
        }

        if (string.IsNullOrWhiteSpace(resolvedUserId))
        {
            resolvedUserId = requestUserId;
        }

        if (string.IsNullOrWhiteSpace(resolvedUserId))
        {
            return null;
        }

        return resolvedUserId;
    }
}
