using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.EliminarAsignacionJornada;

public record EliminarAsignacionJornadaCommand(Guid Id) : IRequest<Unit>;

public class EliminarAsignacionJornadaHandler : IRequestHandler<EliminarAsignacionJornadaCommand, Unit>
{
    private readonly IAsignacionJornadaRepository _repo;

    public EliminarAsignacionJornadaHandler(IAsignacionJornadaRepository repo) => _repo = repo;

    public async Task<Unit> Handle(EliminarAsignacionJornadaCommand cmd, CancellationToken ct)
    {
        var asignacion = await _repo.GetByIdAsync(cmd.Id, ct)
            ?? throw new KeyNotFoundException($"Asignación de jornada {cmd.Id} no encontrada.");

        await _repo.DeleteAsync(asignacion, ct);
        return Unit.Value;
    }
}
