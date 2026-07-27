namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Contract for DocDigital OAuth2 Client Credentials authentication.
/// The infrastructure layer provides the concrete implementation
/// (stub with dummy token for development, HTTP client for production).
/// </summary>
public interface IDocDigitalAuthService
{
    /// <summary>
    /// Obtains a valid OAuth2 access token for DocDigital API calls.
    /// Implementations should cache the token and refresh it before expiry.
    /// </summary>
    /// <returns>The Bearer access token string.</returns>
    Task<string> ObtenerTokenAsync(CancellationToken cancellationToken = default);
}
