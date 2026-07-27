using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetJornada;

public record GetJornadaQuery(Guid Id) : IRequest<JornadaDto>;

public class GetJornadaHandler : IRequestHandler<GetJornadaQuery, JornadaDto>
{
    private readonly IJornadaRepository _repo;

    public GetJornadaHandler(IJornadaRepository repo) => _repo = repo;

    public async Task<JornadaDto> Handle(GetJornadaQuery q, CancellationToken ct)
    {
        var jornada = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Jornada {q.Id} no encontrada.");

        return JornadaDtoMapper.ToDetail(jornada);
    }
}
