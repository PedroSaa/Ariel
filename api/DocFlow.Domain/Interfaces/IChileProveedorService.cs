namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Result from ChileProveedor verification lookup.
/// </summary>
/// <param name="RazonSocial">Legal business name.</param>
/// <param name="Giro">Business activity description.</param>
/// <param name="Direccion">Optional address.</param>
public sealed record ChileProveedorResult(string RazonSocial, string Giro, string? Direccion);

/// <summary>
/// Contract for ChileProveedor external verification service.
/// The infrastructure layer provides the concrete implementation
/// (stub for development, HTTP client for production).
/// </summary>
public interface IChileProveedorService
{
    /// <summary>
    /// Queries ChileProveedor by RUT.
    /// </summary>
    /// <param name="rut">Raw RUT string (e.g. "12345678-5").</param>
    /// <returns>
    /// Populated <see cref="ChileProveedorResult"/> if the RUT is found in ChileProveedor;
    /// null if the RUT is not registered or the service is unavailable.
    /// </returns>
    Task<ChileProveedorResult?> ConsultarPorRutAsync(string rut, CancellationToken cancellationToken = default);
}
