using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Oirs.Queries.GetOirsOficinaBandeja;

public record GetOirsOficinaBandejaQuery(
    string? Busqueda = null,
    EstadoOIRS? Estado = null,
    Guid? UnidadDestinoId = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedOirsResponse>;

public class GetOirsOficinaBandejaQueryHandler
    : IRequestHandler<GetOirsOficinaBandejaQuery, PaginatedOirsResponse>
{
    private readonly IOirsRepository _repository;

    public GetOirsOficinaBandejaQueryHandler(IOirsRepository repository) => _repository = repository;

    public async Task<PaginatedOirsResponse> Handle(GetOirsOficinaBandejaQuery query, CancellationToken ct)
    {
        var page = query.Page > 0 ? query.Page : 1;
        var pageSize = query.PageSize > 0 ? query.PageSize : 20;

        var filters = new OirsOficinaFilters
        {
            Page = page,
            PageSize = pageSize,
            Busqueda = query.Busqueda,
            Estado = query.Estado,
            UnidadDestinoId = query.UnidadDestinoId
        };

        var (items, total) = await _repository.GetOficinaBandejaAsync(filters, ct);

        var dtos = items.Select(OirsMappings.MapToResumen).ToList();
        return new PaginatedOirsResponse(dtos, total, page, pageSize);
    }
}
