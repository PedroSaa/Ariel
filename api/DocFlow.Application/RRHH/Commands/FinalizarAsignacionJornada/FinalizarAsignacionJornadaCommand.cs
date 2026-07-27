using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.FinalizarAsignacionJornada;

public record FinalizarAsignacionJornadaCommand(
    Guid Id,
    DateOnly FechaHasta) : IRequest<AsignacionJornadaDto>;

public class FinalizarAsignacionJornadaHandler : IRequestHandler<FinalizarAsignacionJornadaCommand, AsignacionJornadaDto>
{
    private readonly IAsignacionJornadaRepository _repo;

    public FinalizarAsignacionJornadaHandler(IAsignacionJornadaRepository repo) => _repo = repo;

    public async Task<AsignacionJornadaDto> Handle(FinalizarAsignacionJornadaCommand cmd, CancellationToken ct)
    {
        var asignacion = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Asignación de jornada {cmd.Id} no encontrada.");

        asignacion.Finalizar(cmd.FechaHasta);
        await _repo.SaveAsync(asignacion, ct);

        return AsignacionJornadaDtoMapper.ToDto(asignacion, string.Empty);
    }
}
