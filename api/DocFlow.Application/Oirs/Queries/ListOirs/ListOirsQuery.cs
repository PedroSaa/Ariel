using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Oirs.Queries.ListOirs;

public record ListOirsQuery(
    string? Busqueda = null,
    EstadoOIRS? Estado = null,
    DateOnly? FechaDesde = null,
    DateOnly? FechaHasta = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedOirsResponse>;

public class ListOirsQueryHandler : IRequestHandler<ListOirsQuery, PaginatedOirsResponse>
{
    private readonly IOirsRepository _repository;

    public ListOirsQueryHandler(IOirsRepository repository) => _repository = repository;

    public async Task<PaginatedOirsResponse> Handle(ListOirsQuery query, CancellationToken ct)
    {
        var page = query.Page > 0 ? query.Page : 1;
        var pageSize = query.PageSize > 0 ? query.PageSize : 20;

        var filters = new OirsQueryFilters
        {
            Page = page,
            PageSize = pageSize,
            Busqueda = query.Busqueda,
            Estado = query.Estado,
            FechaDesde = query.FechaDesde,
            FechaHasta = query.FechaHasta
        };

        var (items, total) = await _repository.GetListAsync(filters, ct);

        var dtos = items.Select(OirsMappings.MapToResumen).ToList();
        return new PaginatedOirsResponse(dtos, total, page, pageSize);
    }
}
