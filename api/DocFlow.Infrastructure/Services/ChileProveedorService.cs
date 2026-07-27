using DocFlow.Domain.Interfaces;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Stub implementation of ChileProveedor verification service.
/// Returns null for all queries in development mode.
/// Reserved for future HTTP implementation via <see cref="IHttpClientFactory"/>.
/// </summary>
public class ChileProveedorService : IChileProveedorService
{
    private readonly IHttpClientFactory? _httpClientFactory;

    public ChileProveedorService(IHttpClientFactory? httpClientFactory = null)
    {
        _httpClientFactory = httpClientFactory;
    }

    /// <summary>
    /// Stub: always returns null — RUT not found in ChileProveedor (dev mode).
    /// The HTTP implementation (production) would use the injected <see cref="IHttpClientFactory"/>
    /// to query the real ChileProveedor API.
    /// </summary>
    public Task<ChileProveedorResult?> ConsultarPorRutAsync(
        string rut,
        CancellationToken cancellationToken = default)
    {
        // STUB: dev mode — no external call
        return Task.FromResult<ChileProveedorResult?>(null);

        // Future HTTP implementation:
        // var client = _httpClientFactory!.CreateClient("ChileProveedor");
        // var response = await client.GetAsync($"/api/proveedores?rut={rut}", cancellationToken);
        // ... parse response into ChileProveedorResult or return null
    }
}
