using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CrearHorasExtra;

public record CrearHorasExtraCommand(
    Guid FuncionarioId,
    DateOnly Fecha,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    string Motivo,
    Guid CreadoPor,
    string? Descripcion = null) : IRequest<HorasExtraCreada>;

public class CrearHorasExtraValidator : AbstractValidator<CrearHorasExtraCommand>
{
    public CrearHorasExtraValidator()
    {
        RuleFor(x => x.FuncionarioId).NotEmpty().WithMessage("El funcionario es obligatorio.");
        RuleFor(x => x.Fecha).NotEmpty().WithMessage("La fecha es obligatoria.");
        RuleFor(x => x.HoraInicio).NotEmpty().WithMessage("La hora de inicio es obligatoria.");
        RuleFor(x => x.HoraFin)
            .NotEmpty()
            .GreaterThan(x => x.HoraInicio)
            .WithMessage("La hora de fin debe ser posterior a la hora de inicio.");
        RuleFor(x => x.Motivo).NotEmpty().MaximumLength(500).WithMessage("El motivo es obligatorio.");
        RuleFor(x => x.CreadoPor).NotEmpty().WithMessage("El usuario que crea el registro es obligatorio.");
    }
}

public class CrearHorasExtraHandler : IRequestHandler<CrearHorasExtraCommand, HorasExtraCreada>
{
    private readonly IHorasExtraRepository _repo;

    public CrearHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraCreada> Handle(CrearHorasExtraCommand cmd, CancellationToken ct)
    {
        var horasExtra = HorasExtra.Crear(
            Guid.NewGuid(),
            cmd.FuncionarioId,
            cmd.Fecha,
            cmd.HoraInicio,
            cmd.HoraFin,
            cmd.Motivo,
            cmd.CreadoPor,
            cmd.Descripcion);

        await _repo.AddAsync(horasExtra, ct);

        return new HorasExtraCreada(horasExtra.Id, horasExtra.Estado.ToString());
    }
}
