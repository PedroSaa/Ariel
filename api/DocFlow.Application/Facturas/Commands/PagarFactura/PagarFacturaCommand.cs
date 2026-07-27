using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Facturas.Commands.PagarFactura;

public record PagarFacturaCommand(Guid FacturaId, Guid UsuarioId)
    : IRequest<FacturaDetalleDto>;

public class PagarFacturaCommandValidator : AbstractValidator<PagarFacturaCommand>
{
    public PagarFacturaCommandValidator()
    {
        RuleFor(x => x.FacturaId).NotEmpty().WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class PagarFacturaCommandHandler : IRequestHandler<PagarFacturaCommand, FacturaDetalleDto>
{
    private readonly IFacturaRepository _repository;

    public PagarFacturaCommandHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<FacturaDetalleDto> Handle(PagarFacturaCommand cmd, CancellationToken ct)
    {
        var factura = await _repository.GetByIdAsync(cmd.FacturaId, ct)
            ?? throw new KeyNotFoundException($"Factura {cmd.FacturaId} no encontrada.");

        var estadoAnterior = factura.Estado.ToString();
        var facturaType = factura.GetType();
        facturaType.GetProperty("Estado")?.SetValue(factura, EstadoFactura.Pagada);
        facturaType.GetProperty("PagadoPor")?.SetValue(factura, cmd.UsuarioId);
        facturaType.GetProperty("PagadoEn")?.SetValue(factura, DateTime.UtcNow);
        facturaType.GetProperty("FechaPago")?.SetValue(factura, DateTime.UtcNow);

        FacturaMappings.AddHistorialEntry(
            factura, "Pagar", estadoAnterior,
            EstadoFactura.Pagada.ToString(), cmd.UsuarioId);

        await _repository.SaveAsync(factura, ct);
        return FacturaMappings.MapToDetalle(factura);
    }
}
