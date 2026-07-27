using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Proveedores.Queries.VerificarChileProveedor;

public record VerificarChileProveedorQuery(string Rut) : IRequest<ChileProveedorResultDto>;

public class VerificarChileProveedorHandler : IRequestHandler<VerificarChileProveedorQuery, ChileProveedorResultDto>
{
    private readonly IChileProveedorService _chileProveedor;

    public VerificarChileProveedorHandler(IChileProveedorService chileProveedor) => _chileProveedor = chileProveedor;

    public async Task<ChileProveedorResultDto> Handle(VerificarChileProveedorQuery q, CancellationToken ct)
    {
        try
        {
            var result = await _chileProveedor.ConsultarPorRutAsync(q.Rut, ct);

            if (result == null)
            {
                return new ChileProveedorResultDto(
                    Encontrado: false,
                    Advertencia: "No encontrado en ChileProveedor");
            }

            return new ChileProveedorResultDto(
                Encontrado: true,
                RazonSocial: result.RazonSocial,
                Giro: result.Giro,
                Direccion: result.Direccion);
        }
        catch
        {
            // Graceful degradation: service unavailable
            return new ChileProveedorResultDto(
                Encontrado: false,
                Advertencia: "ChileProveedor no disponible");
        }
    }
}
