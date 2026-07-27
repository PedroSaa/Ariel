using DocFlow.Application.Bandeja.DTOs;
using DocFlow.Domain.Enums;
using MediatR;

namespace DocFlow.Application.Bandeja.Queries.GetBandeja;

public record GetBandejaQuery(
    Guid UsuarioId,
    SubBandeja SubBandeja,
    DateOnly? FechaDesde,
    DateOnly? FechaHasta,
    string? Busqueda,
    string? Formato,
    string? Numero,
    int? Correlativo,
    DateOnly? FechaDocumento,
    string? Remitente,
    string? Destinatario,
    string? Materia,
    string? DestinoInterno,
    string? Estado,
    string? SortColumn,
    string? SortDirection,
    int Pagina = 1,
    int TamanoPagina = 50
) : IRequest<PaginatedBandejaResponse>;
