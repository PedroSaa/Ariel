using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;

public record RegistrarMarcajeCommand(
    Guid EmpleadoId,
    Guid RegistradoPorId,
    TipoMarcaje Tipo,
    string? Ubicacion = null) : IRequest<MarcajeDto>;

public class RegistrarMarcajeCommandValidator : AbstractValidator<RegistrarMarcajeCommand>
{
    public RegistrarMarcajeCommandValidator()
    {
        RuleFor(x => x.EmpleadoId)
            .NotEmpty().WithMessage("El empleado es obligatorio.");

        RuleFor(x => x.RegistradoPorId)
            .NotEmpty().WithMessage("El usuario que registra el marcaje es obligatorio.");

        RuleFor(x => x.Tipo)
            .IsInEnum().WithMessage("El tipo de marcaje no es válido.");

        RuleFor(x => x.Ubicacion)
            .MaximumLength(250).WithMessage("La ubicación no puede superar los 250 caracteres.");
    }
}

public class RegistrarMarcajeCommandHandler : IRequestHandler<RegistrarMarcajeCommand, MarcajeDto>
{
    private readonly IMarcajeRepository _marcajes;
    private readonly ICatalogosRepository _catalogos;

    public RegistrarMarcajeCommandHandler(IMarcajeRepository marcajes, ICatalogosRepository catalogos)
    {
        _marcajes = marcajes;
        _catalogos = catalogos;
    }

    public async Task<MarcajeDto> Handle(RegistrarMarcajeCommand command, CancellationToken ct)
    {
        var empleado = await GetEmpleadoActivoAsync(command.EmpleadoId, ct);

        if (!empleado.DepartamentoId.HasValue || empleado.DepartamentoId == Guid.Empty)
            throw new ValidationException("El empleado activo debe pertenecer a un departamento.");

        var ultimoMarcaje = await _marcajes.GetUltimoPorEmpleadoAsync(command.EmpleadoId, ct);
        if (ultimoMarcaje?.Tipo == command.Tipo)
            throw new ValidationException("No se permite registrar dos marcajes consecutivos del mismo tipo.");

        var fechaHora = DateTime.UtcNow;
        var fechaLocal = DateOnly.FromDateTime(fechaHora);

        var marcaje = Marcaje.Registrar(
            Guid.NewGuid(),
            command.EmpleadoId,
            command.Tipo,
            fechaHora,
            fechaLocal,
            empleado.DepartamentoId.Value,
            command.RegistradoPorId,
            command.Ubicacion);

        await _marcajes.AddAsync(marcaje, ct);

        return Map(marcaje);
    }

    private async Task<SeUsuari> GetEmpleadoActivoAsync(Guid empleadoId, CancellationToken ct)
    {
        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        var empleado = usuarios.FirstOrDefault(u => u.Id == empleadoId);

        return empleado ?? throw new ValidationException("El empleado no existe o está inactivo.");
    }

    internal static MarcajeDto Map(Marcaje marcaje)
        => new(
            marcaje.Id,
            marcaje.EmpleadoId,
            marcaje.Tipo.ToString().ToLowerInvariant(),
            marcaje.FechaHora,
            marcaje.FechaLocal,
            marcaje.DepartamentoId,
            marcaje.Ubicacion,
            marcaje.RegistradoPor);
}
