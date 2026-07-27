using System.Collections.Concurrent;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// OAuth2 Client Credentials authentication for DocDigital API.
/// Manages an in-memory token cache via <see cref="ConcurrentDictionary{TKey, TValue}"/>.
/// Stub implementation returns a dummy token; production implementation will use
/// <see cref="System.Net.Http.IHttpClientFactory"/> to call the real OAuth2 endpoint.
/// </summary>
public class DocDigitalAuthService : IDocDigitalAuthService
{
    private readonly ConcurrentDictionary<string, TokenCacheEntry> _cache = new();
    private readonly ILogger<DocDigitalAuthService> _logger;

    private const string CacheKey = "docdigital-token";

    public DocDigitalAuthService(ILogger<DocDigitalAuthService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Returns a cached valid token or obtains a new one.
    /// Stub: always returns a dummy token string with a 1-hour expiry.
    /// </summary>
    public Task<string> ObtenerTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(CacheKey, out var entry) && !entry.IsExpired())
        {
            _logger.LogDebug("DocDigital token retrieved from cache. Expires at {ExpiresAt}", entry.ExpiresAt);
            return Task.FromResult(entry.AccessToken);
        }

        // STUB: generate a dummy token. Production would call the OAuth2 endpoint.
        var token = $"stub-docdigital-token-{Guid.NewGuid():N}";
        var expiresAt = DateTime.UtcNow.AddHours(1);

        _cache[CacheKey] = new TokenCacheEntry(token, expiresAt);

        _logger.LogInformation("DocDigital stub token generated. Expires at {ExpiresAt}", expiresAt);
        return Task.FromResult(token);
    }

    private sealed record TokenCacheEntry(string AccessToken, DateTime ExpiresAt)
    {
        public bool IsExpired() => DateTime.UtcNow >= ExpiresAt;
    }
}
