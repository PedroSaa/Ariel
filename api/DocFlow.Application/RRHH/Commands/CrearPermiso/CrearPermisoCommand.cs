using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CrearPermiso;

public record CrearPermisoCommand(
    Guid SolicitanteId,
    TipoPermiso Tipo,
    string Motivo,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    Guid CreadoPor,
    bool EsJornadaCompleta = true,
    TimeOnly? HoraInicio = null,
    TimeOnly? HoraFin = null,
    string? Descripcion = null) : IRequest<PermisoCreado>;

public class CrearPermisoValidator : AbstractValidator<CrearPermisoCommand>
{
    public CrearPermisoValidator()
    {
        RuleFor(x => x.SolicitanteId).NotEmpty().WithMessage("El solicitante es obligatorio.");
        RuleFor(x => x.Tipo).IsInEnum().WithMessage("El tipo de permiso no es válido.");
        RuleFor(x => x.Motivo).NotEmpty().MaximumLength(500).WithMessage("El motivo es obligatorio.");
        RuleFor(x => x.FechaInicio).NotEmpty().WithMessage("La fecha de inicio es obligatoria.");
        RuleFor(x => x.FechaFin)
            .NotEmpty()
            .GreaterThanOrEqualTo(x => x.FechaInicio)
            .WithMessage("La fecha de fin debe ser igual o posterior a la fecha de inicio.");
        RuleFor(x => x.CreadoPor).NotEmpty().WithMessage("El usuario que crea el permiso es obligatorio.");
        When(x => !x.EsJornadaCompleta, () =>
        {
            RuleFor(x => x.HoraInicio).NotNull().WithMessage("Los permisos parciales requieren hora de inicio.");
            RuleFor(x => x.HoraFin).NotNull().WithMessage("Los permisos parciales requieren hora de fin.");
        });
    }
}

public class CrearPermisoHandler : IRequestHandler<CrearPermisoCommand, PermisoCreado>
{
    private readonly IPermisoRepository _repo;

    public CrearPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoCreado> Handle(CrearPermisoCommand cmd, CancellationToken ct)
    {
        var permiso = Permiso.Crear(
            Guid.NewGuid(),
            cmd.SolicitanteId,
            cmd.Tipo,
            cmd.Motivo,
            cmd.FechaInicio,
            cmd.FechaFin,
            cmd.CreadoPor,
            cmd.EsJornadaCompleta,
            cmd.HoraInicio,
            cmd.HoraFin,
            cmd.Descripcion);

        await _repo.AddAsync(permiso, ct);

        return new PermisoCreado(permiso.Id, permiso.Estado.ToString());
    }
}
