using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.AsignarJornada;

public record AsignarJornadaCommand(
    Guid JornadaId,
    NivelAsignacionJornada Nivel,
    Guid DestinoId,
    DateOnly FechaDesde,
    DateOnly? FechaHasta,
    Guid CreadoPor) : IRequest<AsignacionJornadaDto>;

public class AsignarJornadaValidator : AbstractValidator<AsignarJornadaCommand>
{
    public AsignarJornadaValidator()
    {
        RuleFor(x => x.JornadaId).NotEmpty().WithMessage("La jornada es obligatoria.");
        RuleFor(x => x.DestinoId).NotEmpty().WithMessage("El destino de la asignación es obligatorio.");
        RuleFor(x => x.CreadoPor).NotEmpty().WithMessage("El usuario es obligatorio.");
        RuleFor(x => x.FechaHasta)
            .GreaterThanOrEqualTo(x => x.FechaDesde)
            .When(x => x.FechaHasta.HasValue)
            .WithMessage("La fecha de término no puede ser anterior a la fecha de inicio.");
    }
}

public class AsignarJornadaHandler : IRequestHandler<AsignarJornadaCommand, AsignacionJornadaDto>
{
    private readonly IAsignacionJornadaRepository _repo;

    public AsignarJornadaHandler(IAsignacionJornadaRepository repo) => _repo = repo;

    public async Task<AsignacionJornadaDto> Handle(AsignarJornadaCommand cmd, CancellationToken ct)
    {
        var solapadas = await _repo.GetSolapadasAsync(
            cmd.Nivel, cmd.DestinoId, cmd.FechaDesde, cmd.FechaHasta, exceptId: null, ct);

        if (solapadas.Count > 0)
            throw new ValidationException(
                "Ya existe una asignación activa con solapamiento de fechas para este destino.");

        var asignacion = AsignacionJornada.Crear(
            Guid.NewGuid(),
            cmd.JornadaId,
            cmd.Nivel,
            cmd.DestinoId,
            cmd.FechaDesde,
            cmd.FechaHasta,
            cmd.CreadoPor);

        await _repo.AddAsync(asignacion, ct);

        // JornadaNombre is resolved lazily by the query handler; here we return empty string
        // as the create response focuses on confirming the entity was saved.
        return AsignacionJornadaDtoMapper.ToDto(asignacion, string.Empty);
    }
}
