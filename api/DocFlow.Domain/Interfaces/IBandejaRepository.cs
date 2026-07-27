using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public interface IBandejaRepository
{
    Task<(IReadOnlyList<Documento> Items, int Total)> GetBandejaAsync(
        Guid usuarioId,
        SubBandeja subBandeja,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta,
        string? busqueda,
        string? formato,
        string? numero,
        int? correlativo,
        DateOnly? fechaDocumento,
        string? remitente,
        string? destinatario,
        string? materia,
        string? destinoInterno,
        string? estado,
        string? sortColumn,
        string? sortDirection,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);

    Task<Documento?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Documento?> GetDetalleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<int> GetNextCorrelativoAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(Documento documento, CancellationToken cancellationToken = default);
    Task AddMovimientoAsync(Movimiento movimiento, CancellationToken cancellationToken = default);
}
