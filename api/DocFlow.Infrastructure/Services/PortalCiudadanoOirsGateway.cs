using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Infrastructure.Services;

public class PortalCiudadanoOirsGateway : IPortalCiudadanoOirsGateway
{
    private readonly IOirsRepository _repo;

    public PortalCiudadanoOirsGateway(IOirsRepository repo) => _repo = repo;

    public Task RegistrarSolicitudAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
        => _repo.AddAsync(solicitud, cancellationToken);

    public Task ActualizarEstadoAsync(SolicitudOirs solicitud, CancellationToken cancellationToken = default)
        => _repo.SaveAsync(solicitud, cancellationToken);

    public Task<SolicitudOirs?> ObtenerPorCodigoSeguimientoAsync(
        CodigoSeguimientoOirs codigoSeguimiento,
        CancellationToken cancellationToken = default)
        => _repo.GetByCodigoSeguimientoAsync(codigoSeguimiento, cancellationToken);
}
