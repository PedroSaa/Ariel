using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public class GetDepartamentosQueryHandler : IRequestHandler<GetDepartamentosQuery, IReadOnlyList<DepartamentoResumenDto>>
{
    private readonly ICatalogosRepository _repo;

    public GetDepartamentosQueryHandler(ICatalogosRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<DepartamentoResumenDto>> Handle(GetDepartamentosQuery q, CancellationToken ct)
    {
        var departamentos = await _repo.GetDepartamentosActivosAsync(ct);
        return departamentos
            .Select(d => new DepartamentoResumenDto(d.Id, d.Nombre, d.Codigo))
            .ToList();
    }
}
