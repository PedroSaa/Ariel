using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Facturas.Commands.AprobarFactura;

public record AprobarFacturaCommand(Guid FacturaId, Guid UsuarioId)
    : IRequest<FacturaDetalleDto>;

public class AprobarFacturaCommandValidator : AbstractValidator<AprobarFacturaCommand>
{
    public AprobarFacturaCommandValidator()
    {
        RuleFor(x => x.FacturaId).NotEmpty().WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class AprobarFacturaCommandHandler : IRequestHandler<AprobarFacturaCommand, FacturaDetalleDto>
{
    private readonly IFacturaRepository _repository;

    public AprobarFacturaCommandHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<FacturaDetalleDto> Handle(AprobarFacturaCommand cmd, CancellationToken ct)
    {
        var factura = await _repository.GetByIdAsync(cmd.FacturaId, ct)
            ?? throw new KeyNotFoundException($"Factura {cmd.FacturaId} no encontrada.");

        var estadoAnterior = factura.Estado.ToString();
        var facturaType = factura.GetType();
        facturaType.GetProperty("Estado")?.SetValue(factura, EstadoFactura.Aprobada);
        facturaType.GetProperty("AprobadoPor")?.SetValue(factura, cmd.UsuarioId);
        facturaType.GetProperty("AprobadoEn")?.SetValue(factura, DateTime.UtcNow);

        FacturaMappings.AddHistorialEntry(
            factura, "Aprobar", estadoAnterior,
            EstadoFactura.Aprobada.ToString(), cmd.UsuarioId);

        await _repository.SaveAsync(factura, ct);
        return FacturaMappings.MapToDetalle(factura);
    }
}
