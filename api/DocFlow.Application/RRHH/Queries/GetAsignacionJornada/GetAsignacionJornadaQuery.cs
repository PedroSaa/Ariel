using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetAsignacionJornada;

public record GetAsignacionJornadaQuery(Guid Id) : IRequest<AsignacionJornadaDto>;

public class GetAsignacionJornadaHandler : IRequestHandler<GetAsignacionJornadaQuery, AsignacionJornadaDto>
{
    private readonly IAsignacionJornadaRepository _repo;
    private readonly IJornadaRepository _jornadas;

    public GetAsignacionJornadaHandler(
        IAsignacionJornadaRepository repo,
        IJornadaRepository jornadas)
    {
        _repo = repo;
        _jornadas = jornadas;
    }

    public async Task<AsignacionJornadaDto> Handle(
        GetAsignacionJornadaQuery q,
        CancellationToken ct)
    {
        var asignacion = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Asignación de jornada {q.Id} no encontrada.");

        var jornada = await _jornadas.GetByIdAsync(asignacion.JornadaId, ct);
        var jornadaNombre = jornada?.Nombre ?? string.Empty;

        return AsignacionJornadaDtoMapper.ToDto(asignacion, jornadaNombre);
    }
}
