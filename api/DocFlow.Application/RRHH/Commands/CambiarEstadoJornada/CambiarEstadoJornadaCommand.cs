using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CambiarEstadoJornada;

public record CambiarEstadoJornadaCommand(Guid Id, bool Activa) : IRequest<JornadaDto>;

public class CambiarEstadoJornadaValidator : AbstractValidator<CambiarEstadoJornadaCommand>
{
    public CambiarEstadoJornadaValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("El ID de la jornada es obligatorio.");
    }
}

public class CambiarEstadoJornadaHandler : IRequestHandler<CambiarEstadoJornadaCommand, JornadaDto>
{
    private readonly IJornadaRepository _repo;

    public CambiarEstadoJornadaHandler(IJornadaRepository repo) => _repo = repo;

    public async Task<JornadaDto> Handle(CambiarEstadoJornadaCommand cmd, CancellationToken ct)
    {
        var jornada = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Jornada {cmd.Id} no encontrada.");

        if (cmd.Activa)
            jornada.Activar();
        else
            jornada.Desactivar();

        await _repo.SaveAsync(jornada, ct);
        return JornadaDtoMapper.ToDetail(jornada);
    }
}
