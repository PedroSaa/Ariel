using DocFlow.Domain.Entities;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Interfaces;

public interface IPortalCiudadanoOirsGateway
{
    Task RegistrarSolicitudAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
    Task ActualizarEstadoAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default);
    Task<SolicitudOirs?> ObtenerPorCodigoSeguimientoAsync(CodigoSeguimientoOirs codigoSeguimiento, CancellationToken cancellationToken = default);
}
