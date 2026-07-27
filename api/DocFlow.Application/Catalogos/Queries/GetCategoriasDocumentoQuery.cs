using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public record GetCategoriasDocumentoQuery : IRequest<IReadOnlyList<CategoriaDocumentoDto>>;

public class GetCategoriasDocumentoQueryHandler : IRequestHandler<GetCategoriasDocumentoQuery, IReadOnlyList<CategoriaDocumentoDto>>
{
    private readonly ICatalogosRepository _repo;

    public GetCategoriasDocumentoQueryHandler(ICatalogosRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<CategoriaDocumentoDto>> Handle(GetCategoriasDocumentoQuery q, CancellationToken ct)
    {
        var categorias = await _repo.GetCategoriasDocumentoAsync(ct);
        return categorias
            .Select(c => new CategoriaDocumentoDto(c.Id, c.Nombre, c.DepartamentoId))
            .ToList();
    }
}
