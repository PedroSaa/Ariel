using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Facturas.Queries.ListFacturas;

public record ListFacturasQuery(
    string? SubBandeja = null,
    string? Formato = null,
    string? Proveedor = null,
    Guid? ProveedorId = null,
    DateTime? FechaDesde = null,
    DateTime? FechaHasta = null,
    EstadoFactura? Estado = null,
    int Page = 1,
    int PageSize = 20) : IRequest<PaginatedFacturasResponse>;

public class ListFacturasQueryHandler : IRequestHandler<ListFacturasQuery, PaginatedFacturasResponse>
{
    private readonly IFacturaRepository _repository;

    public ListFacturasQueryHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<PaginatedFacturasResponse> Handle(ListFacturasQuery query, CancellationToken ct)
    {
        var page = query.Page > 0 ? query.Page : 1;
        var pageSize = query.PageSize > 0 ? query.PageSize : 20;

        var filters = new FacturaFilters
        {
            Page = page,
            PageSize = pageSize,
            SubBandeja = query.SubBandeja,
            Formato = query.Formato,
            Proveedor = query.Proveedor,
            ProveedorId = query.ProveedorId,
            FechaDesde = query.FechaDesde,
            FechaHasta = query.FechaHasta,
            Estado = query.Estado
        };

        var (items, total) = await _repository.GetListAsync(filters, ct);

        var dtos = items.Select(FacturaMappings.MapToResumen).ToList();
        return new PaginatedFacturasResponse(dtos, total, page, pageSize);
    }
}
