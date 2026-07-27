using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;
using DocFlow.Domain.Enums.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.ActualizarJornada;

public record BloqueRequest(
    DiaSemana DiaSemana,
    TimeOnly HoraInicio,
    TimeOnly HoraFin,
    int MinutosColacion);

public record ActualizarJornadaCommand(
    Guid Id,
    string Nombre,
    string? Descripcion,
    int ToleranciaAtrasoMinutos,
    IReadOnlyList<BloqueRequest> Bloques) : IRequest<JornadaDto>;

public class ActualizarJornadaValidator : AbstractValidator<ActualizarJornadaCommand>
{
    public ActualizarJornadaValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El ID de la jornada es obligatorio.");
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la jornada es obligatorio.")
            .MaximumLength(Jornada.NombreMaxLength);
        RuleFor(x => x.ToleranciaAtrasoMinutos)
            .GreaterThanOrEqualTo(0).WithMessage("La tolerancia de atraso no puede ser negativa.");
        RuleFor(x => x.Descripcion)
            .MaximumLength(Jornada.DescripcionMaxLength)
            .When(x => x.Descripcion is not null);

        RuleForEach(x => x.Bloques).ChildRules(b =>
        {
            b.RuleFor(x => x.HoraFin)
                .GreaterThan(x => x.HoraInicio)
                .WithMessage("La hora de fin debe ser posterior a la hora de inicio.");
            b.RuleFor(x => x.MinutosColacion)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Los minutos de colación no pueden ser negativos.");
            b.RuleFor(x => x)
                .Must(blq => blq.MinutosColacion < (int)(blq.HoraFin - blq.HoraInicio).TotalMinutes)
                .WithMessage("Los minutos de colación deben ser menores a la duración del bloque.")
                .When(blq => blq.HoraFin > blq.HoraInicio);
        });

        RuleFor(x => x.Bloques)
            .Must(bloques => bloques.GroupBy(b => b.DiaSemana).All(g => g.Count() == 1))
            .WithMessage("No puede haber más de un bloque para el mismo día.");
    }
}

public class ActualizarJornadaHandler : IRequestHandler<ActualizarJornadaCommand, JornadaDto>
{
    private readonly IJornadaRepository _repo;

    public ActualizarJornadaHandler(IJornadaRepository repo) => _repo = repo;

    public async Task<JornadaDto> Handle(ActualizarJornadaCommand cmd, CancellationToken ct)
    {
        var jornada = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Jornada {cmd.Id} no encontrada.");

        jornada.Actualizar(cmd.Nombre, cmd.Descripcion, cmd.ToleranciaAtrasoMinutos);

        if (cmd.Bloques.Count > 0 || jornada.Bloques.Count > 0)
        {
            var bloques = cmd.Bloques
                .Select(b => new JornadaBloque(b.DiaSemana, b.HoraInicio, b.HoraFin, b.MinutosColacion))
                .ToList();
            jornada.ReemplazarBloques(bloques);
        }

        await _repo.SaveAsync(jornada, ct);
        return JornadaDtoMapper.ToDetail(jornada);
    }
}
