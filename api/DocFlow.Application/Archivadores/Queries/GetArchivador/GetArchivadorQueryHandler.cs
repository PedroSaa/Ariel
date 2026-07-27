using DocFlow.Application.Archivadores.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Archivadores.Queries.GetArchivador;

public class GetArchivadorQueryHandler : IRequestHandler<GetArchivadorQuery, ArchiverDetalleDto>
{
    private readonly IArchivadorRepository _repo;

    public GetArchivadorQueryHandler(IArchivadorRepository repo) => _repo = repo;

    public async Task<ArchiverDetalleDto> Handle(GetArchivadorQuery q, CancellationToken ct)
    {
        var archivador = await _repo.GetWithPrestamosAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Archivador {q.Id} no encontrado.");

        var prestamos = archivador.Prestamos
            .Select(p => new PrestamoDto(
                p.Id,
                p.UsuarioId,
                p.Usuario?.NombreCompleto,
                p.FechaPrestamo,
                p.FechaDevolucion,
                p.Observacion,
                p.Estado.ToString(),
                EsVencido(p)))
            .ToList();

        return new ArchiverDetalleDto(
            archivador.Id,
            archivador.Anio,
            archivador.Mes,
            archivador.Caja,
            archivador.Descripcion,
            archivador.Estado.ToString(),
            archivador.CreadoEn.ToString("o"),
            archivador.ActualizadoEn.ToString("o"),
            prestamos);
    }

    private static bool EsVencido(Domain.Entities.Prestamo p)
    {
        // Vencido = activo y más de 30 días sin devolución
        return p.Estado == Domain.Enums.EstadoPrestamo.Activo
            && p.FechaPrestamo < DateTime.UtcNow.AddDays(-30);
    }
}
