using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetHorasExtra;

public record GetHorasExtraQuery(Guid Id) : IRequest<HorasExtraDetalleDto>;

public class GetHorasExtraHandler : IRequestHandler<GetHorasExtraQuery, HorasExtraDetalleDto>
{
    private readonly IHorasExtraRepository _repo;

    public GetHorasExtraHandler(IHorasExtraRepository repo) => _repo = repo;

    public async Task<HorasExtraDetalleDto> Handle(GetHorasExtraQuery q, CancellationToken ct)
    {
        var horasExtra = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Registro de horas extras {q.Id} no encontrado.");

        return HorasExtraDtoMapper.ToDetail(horasExtra);
    }
}
