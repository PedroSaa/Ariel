namespace DocFlow.Application.Firmas.DTOs;

public record FirmaTicketDetalleDto(
    Guid Id,
    Guid DocumentoId,
    string? ExternalTicketId,
    string Estado,
    Guid SolicitadoPor,
    string SolicitadoPorNombre,
    DateTime FechaSolicitud,
    DateTime? FechaValidacion,
    string? Observacion,
    string DocumentoNumero,
    string DocumentoEstado);

public record FirmaTicketResumenDto(
    Guid Id,
    Guid DocumentoId,
    string DocumentoNumero,
    string Estado,
    Guid SolicitadoPor,
    DateTime FechaSolicitud,
    DateTime? FechaValidacion);

public record SolicitarFirmaResponse(
    Guid TicketId,
    Guid DocumentoId,
    string ExternalTicketId,
    string Estado,
    DateTime FechaSolicitud);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public bool HasNextPage => PageNumber * PageSize < TotalCount;
}
