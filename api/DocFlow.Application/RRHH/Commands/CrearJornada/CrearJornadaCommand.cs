using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CrearJornada;

public record CrearJornadaCommand(
    string Nombre,
    string? Descripcion,
    int ToleranciaAtrasoMinutos,
    Guid CreadoPor) : IRequest<JornadaDto>;

public class CrearJornadaValidator : AbstractValidator<CrearJornadaCommand>
{
    public CrearJornadaValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre de la jornada es obligatorio.")
            .MaximumLength(Jornada.NombreMaxLength).WithMessage($"El nombre no puede superar {Jornada.NombreMaxLength} caracteres.");

        RuleFor(x => x.Descripcion)
            .MaximumLength(Jornada.DescripcionMaxLength)
            .When(x => x.Descripcion is not null)
            .WithMessage($"La descripción no puede superar {Jornada.DescripcionMaxLength} caracteres.");

        RuleFor(x => x.ToleranciaAtrasoMinutos)
            .GreaterThanOrEqualTo(0).WithMessage("La tolerancia de atraso no puede ser negativa.");

        RuleFor(x => x.CreadoPor).NotEmpty().WithMessage("El usuario que crea la jornada es obligatorio.");
    }
}

public class CrearJornadaHandler : IRequestHandler<CrearJornadaCommand, JornadaDto>
{
    private readonly IJornadaRepository _repo;

    public CrearJornadaHandler(IJornadaRepository repo) => _repo = repo;

    public async Task<JornadaDto> Handle(CrearJornadaCommand cmd, CancellationToken ct)
    {
        var jornada = Jornada.Crear(
            Guid.NewGuid(),
            cmd.Nombre,
            cmd.CreadoPor,
            cmd.Descripcion,
            cmd.ToleranciaAtrasoMinutos);

        await _repo.AddAsync(jornada, ct);
        return JornadaDtoMapper.ToDetail(jornada);
    }
}
