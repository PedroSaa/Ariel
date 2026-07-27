using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using MediatR;

namespace DocFlow.Application.RRHH.Queries.GetPermiso;

public record GetPermisoQuery(Guid Id) : IRequest<PermisoDetalleDto>;

public class GetPermisoHandler : IRequestHandler<GetPermisoQuery, PermisoDetalleDto>
{
    private readonly IPermisoRepository _repo;

    public GetPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoDetalleDto> Handle(GetPermisoQuery q, CancellationToken ct)
    {
        var permiso = await _repo.GetByIdAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Permiso {q.Id} no encontrado.");

        return PermisoDtoMapper.ToDetail(permiso);
    }
}
