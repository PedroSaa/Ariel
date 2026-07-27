using DocFlow.Application.Facturas.DTOs;
using DocFlow.Application.Facturas.Mappings;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Facturas.Commands.ValidarFactura;

public record ValidarFacturaCommand(Guid FacturaId, Guid UsuarioId)
    : IRequest<FacturaDetalleDto>;

public class ValidarFacturaCommandValidator : AbstractValidator<ValidarFacturaCommand>
{
    public ValidarFacturaCommandValidator()
    {
        RuleFor(x => x.FacturaId).NotEmpty().WithMessage("El ID de la factura es obligatorio.");
        RuleFor(x => x.UsuarioId).NotEmpty().WithMessage("El usuario es obligatorio.");
    }
}

public class ValidarFacturaCommandHandler : IRequestHandler<ValidarFacturaCommand, FacturaDetalleDto>
{
    private readonly IFacturaRepository _repository;

    public ValidarFacturaCommandHandler(IFacturaRepository repository) => _repository = repository;

    public async Task<FacturaDetalleDto> Handle(ValidarFacturaCommand cmd, CancellationToken ct)
    {
        var factura = await _repository.GetByIdAsync(cmd.FacturaId, ct)
            ?? throw new KeyNotFoundException($"Factura {cmd.FacturaId} no encontrada.");

        var facturaType = factura.GetType();
        facturaType.GetProperty("Estado")?.SetValue(factura, EstadoFactura.Validada);
        facturaType.GetProperty("ValidadoPor")?.SetValue(factura, cmd.UsuarioId);
        facturaType.GetProperty("ValidadoEn")?.SetValue(factura, DateTime.UtcNow);

        FacturaMappings.AddHistorialEntry(
            factura, "Validar", factura.Estado.ToString(),
            EstadoFactura.Validada.ToString(), cmd.UsuarioId);

        await _repository.SaveAsync(factura, ct);
        return FacturaMappings.MapToDetalle(factura);
    }
}
