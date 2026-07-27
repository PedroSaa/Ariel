using DocFlow.Application.Documentos.DTOs;
using MediatR;

namespace DocFlow.Application.Documentos.Queries.SearchDocumentos;

public record SearchDocumentsQuery(
    string? Remitente,
    string? Destinatario,
    string? Estado,
    Guid? DepartamentoId,
    DateOnly? FechaDesde,
    DateOnly? FechaHasta,
    string? Formato,
    string? Materia,
    string? Numero,
    int? Correlativo,
    string? SortColumn,
    string? SortDirection,
    int Pagina = 1,
    int TamanoPagina = 50
) : IRequest<PaginatedResult<DocumentoSearchItemDto>>;
