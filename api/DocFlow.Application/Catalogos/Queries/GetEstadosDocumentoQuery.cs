using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public record GetEstadosDocumentoQuery : IRequest<IReadOnlyList<EstadoDocumentoDto>>;

public class GetEstadosDocumentoQueryHandler : IRequestHandler<GetEstadosDocumentoQuery, IReadOnlyList<EstadoDocumentoDto>>
{
    private readonly ICatalogosRepository _repo;

    public GetEstadosDocumentoQueryHandler(ICatalogosRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<EstadoDocumentoDto>> Handle(GetEstadosDocumentoQuery q, CancellationToken ct)
    {
        var estados = await _repo.GetEstadosDocumentoAsync(ct);
        return estados
            .Select(e => new EstadoDocumentoDto(e.Id, e.Nombre))
            .ToList();
    }
}
