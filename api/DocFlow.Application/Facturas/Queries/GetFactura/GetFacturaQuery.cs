using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Facturas.Queries.GetFactura;

public record GetFacturaQuery(Guid Id) : IRequest<FacturaDetalleDto>;

public class GetFacturaQueryHandler : IRequestHandler<GetFacturaQuery, FacturaDetalleDto>
{
    private readonly IFacturaRepository _repository;

    public GetFacturaQueryHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<FacturaDetalleDto> Handle(GetFacturaQuery query, CancellationToken ct)
    {
        var factura = await _repository.GetByIdAsync(query.Id, ct)
            ?? throw new KeyNotFoundException($"Factura {query.Id} no encontrada.");

        return FacturaMappings.MapToDetalle(factura);
    }
}
