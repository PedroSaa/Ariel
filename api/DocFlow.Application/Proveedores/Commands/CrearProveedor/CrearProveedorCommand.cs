using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Proveedores.Commands.CrearProveedor;

public record CrearProveedorCommand(
    string Rut,
    string Nombre,
    string Giro,
    string? Direccion = null,
    string? Telefono = null,
    string? Email = null,
    string? Contacto = null,
    bool VerificarChileProveedor = false
) : IRequest<ProveedorDto>;

public class CrearProveedorValidator : AbstractValidator<CrearProveedorCommand>
{
    public CrearProveedorValidator()
    {
        RuleFor(x => x.Rut)
            .NotEmpty().WithMessage("El RUT es obligatorio.")
            .Must(raw =>
            {
                try { Rut.Create(raw); return true; }
                catch { return false; }
            })
            .WithMessage("El RUT ingresado no es válido.");

        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es obligatorio.")
            .MaximumLength(200).WithMessage("El nombre no puede superar los 200 caracteres.");

        RuleFor(x => x.Giro)
            .NotEmpty().WithMessage("El giro es obligatorio.")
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

public class CrearProveedorHandler : IRequestHandler<CrearProveedorCommand, ProveedorDto>
{
    private readonly IProveedorRepository _repo;
    private readonly IChileProveedorService _chileProveedor;

    public CrearProveedorHandler(IProveedorRepository repo, IChileProveedorService chileProveedor)
    {
        _repo = repo;
        _chileProveedor = chileProveedor;
    }

    public async Task<ProveedorDto> Handle(CrearProveedorCommand cmd, CancellationToken ct)
    {
        var rut = Rut.Create(cmd.Rut);

        // Duplicate RUT check — InvalidOperationException is mapped to 409 Conflict by the controller
        if (await _repo.ExistsByRutAsync(rut.Numero, ct))
            throw new InvalidOperationException($"Ya existe un proveedor con el RUT {rut.Formatted}.");

        // Determine final values — may be overridden by ChileProveedor
        var nombre = cmd.Nombre;
        var giro = cmd.Giro;
        var direccion = cmd.Direccion ?? string.Empty;

        // Optional ChileProveedor verification
        if (cmd.VerificarChileProveedor)
        {
            var cpResult = await _chileProveedor.ConsultarPorRutAsync(cmd.Rut, ct);
            if (cpResult != null)
            {
                if (!string.IsNullOrWhiteSpace(cpResult.RazonSocial))
                    nombre = cpResult.RazonSocial;
                if (!string.IsNullOrWhiteSpace(cpResult.Giro))
                    giro = cpResult.Giro;
                if (!string.IsNullOrWhiteSpace(cpResult.Direccion))
                    direccion = cpResult.Direccion;
            }
        }

        var proveedor = Proveedor.Crear(
            Guid.NewGuid(),
            rut,
            nombre,
            giro,
            direccion,
            cmd.Telefono,
            cmd.Email,
            cmd.Contacto);

        await _repo.AddAsync(proveedor, ct);

        return MapToDto(proveedor);
    }

    private static ProveedorDto MapToDto(Proveedor p) => new(
        p.Id,
        p.Rut.Formatted,
        p.Nombre,
        p.Giro,
        p.Direccion,
        p.Telefono,
        p.Email,
        p.Contacto,
        p.Estado.ToString(),
        p.CreadoEn.ToString("o"));
}
