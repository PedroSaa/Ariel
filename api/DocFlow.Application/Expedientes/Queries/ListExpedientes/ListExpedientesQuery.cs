using DocFlow.Application.Expedientes.DTOs;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.ListExpedientes;

public record ListExpedientesQuery(
    string? Busqueda = null,
    string? Estado = null,
    string? Tipo = null,
    Guid? DepartamentoId = null,
    Guid? ResponsableId = null,
    DateTime? FechaDesde = null,
    DateTime? FechaHasta = null,
    string? SortColumn = null,
    string? SortDirection = null,
    int Pagina = 1,
    int TamanoPagina = 20
) : IRequest<PaginatedExpedientesResponse>;
