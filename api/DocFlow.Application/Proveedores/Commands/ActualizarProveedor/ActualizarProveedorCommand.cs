using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Proveedores.Commands.ActualizarProveedor;

public record ActualizarProveedorCommand(
    Guid Id,
    string? Nombre = null,
    string? Giro = null,
    string? Direccion = null,
    string? Telefono = null,
    string? Email = null,
    string? Contacto = null,
    string? Rut = null // Rejected if provided — RUT is immutable per PRV-03
) : IRequest;

public class ActualizarProveedorValidator : AbstractValidator<ActualizarProveedorCommand>
{
    public ActualizarProveedorValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("El ID del proveedor es obligatorio.");

        // RUT immutability (PRV-03): reject changes to RUT
        RuleFor(x => x.Rut)
            .Null().WithMessage("El RUT no puede modificarse una vez creado el proveedor.");

        RuleFor(x => x.Nombre)
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.Giro)
            .MaximumLength(200).WithMessage("El giro no puede superar los 200 caracteres.");

        RuleFor(x => x.Direccion)
            .MaximumLength(300).WithMessage("La dirección no puede superar los 300 caracteres.");

        RuleFor(x => x.Telefono)
            .MaximumLength(30).WithMessage("El teléfono no puede superar los 30 caracteres.");

        RuleFor(x => x.Email)
            .MaximumLength(100).WithMessage("El email no puede superar los 100 caracteres.")
            .EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email))
            .WithMessage("El email no tiene un formato válido.");

        RuleFor(x => x.Contacto)
            .MaximumLength(150).WithMessage("El contacto no puede superar los 150 caracteres.");
    }
}

public class ActualizarProveedorHandler : IRequestHandler<ActualizarProveedorCommand>
{
    private readonly IProveedorRepository _repo;

    public ActualizarProveedorHandler(IProveedorRepository repo) => _repo = repo;

    public async Task Handle(ActualizarProveedorCommand cmd, CancellationToken ct)
    {
        var proveedor = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Proveedor {cmd.Id} no encontrado.");

        // Update mutable fields via reflection (matching Archivador pattern)
        if (cmd.Nombre != null && cmd.Nombre != proveedor.Nombre)
            SetProperty(proveedor, "Nombre", cmd.Nombre);

        if (cmd.Giro != null && cmd.Giro != proveedor.Giro)
            SetProperty(proveedor, "Giro", cmd.Giro);

        if (cmd.Direccion != null && cmd.Direccion != proveedor.Direccion)
            SetProperty(proveedor, "Direccion", cmd.Direccion);

        if (cmd.Telefono != null && cmd.Telefono != proveedor.Telefono)
            SetProperty(proveedor, "Telefono", cmd.Telefono);

        if (cmd.Email != null && cmd.Email != proveedor.Email)
            SetProperty(proveedor, "Email", cmd.Email);

        if (cmd.Contacto != null && cmd.Contacto != proveedor.Contacto)
            SetProperty(proveedor, "Contacto", cmd.Contacto);

        await _repo.UpdateAsync(proveedor, ct);
    }

    private static void SetProperty(object obj, string name, object value)
    {
        obj.GetType().GetProperty(name)?.SetValue(obj, value);
    }
}
