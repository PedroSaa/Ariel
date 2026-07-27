using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Application.Common.Mappings;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public class GetUsuariosQueryHandler : IRequestHandler<GetUsuariosQuery, IReadOnlyList<UsuarioResumenDto>>
{
    private readonly ICatalogosRepository _repo;

    public GetUsuariosQueryHandler(ICatalogosRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<UsuarioResumenDto>> Handle(GetUsuariosQuery q, CancellationToken ct)
    {
        var usuarios = await _repo.GetUsuariosActivosAsync(ct);
        return usuarios
            .Select(u => u.ToResumenDto())
            .ToList();
    }
}
