using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Facturas.Commands.RechazarFactura;

public record RechazarFacturaCommand(Guid FacturaId, Guid UsuarioId, string Motivo)
    : IRequest<FacturaDetalleDto>;

public class RechazarFacturaCommandValidator : AbstractValidator<RechazarFacturaCommand>
{
    public RechazarFacturaCommandValidator()
    {
        RuleFor(x => x.FacturaId).NotEmpty().WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.Motivo).NotEmpty().WithMessage("El motivo de rechazo es obligatorio.");
    }
}

public class RechazarFacturaCommandHandler : IRequestHandler<RechazarFacturaCommand, FacturaDetalleDto>
{
    private readonly IFacturaRepository _repository;

    public RechazarFacturaCommandHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<FacturaDetalleDto> Handle(RechazarFacturaCommand cmd, CancellationToken ct)
    {
        var factura = await _repository.GetByIdAsync(cmd.FacturaId, ct)
            ?? throw new KeyNotFoundException($"Factura {cmd.FacturaId} no encontrada.");

        var estadoAnterior = factura.Estado.ToString();
        var facturaType = factura.GetType();
        facturaType.GetProperty("Estado")?.SetValue(factura, EstadoFactura.Rechazada);
        facturaType.GetProperty("RechazadoPor")?.SetValue(factura, cmd.UsuarioId);
        facturaType.GetProperty("RechazadoEn")?.SetValue(factura, DateTime.UtcNow);
        facturaType.GetProperty("MotivoRechazo")?.SetValue(factura, cmd.Motivo);

        FacturaMappings.AddHistorialEntry(
            factura, "Rechazar", estadoAnterior,
            EstadoFactura.Rechazada.ToString(), cmd.UsuarioId, cmd.Motivo);

        await _repository.SaveAsync(factura, ct);
        return FacturaMappings.MapToDetalle(factura);
    }
}
