using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Catalogos.Queries;

public record GetFormatosDocumentoQuery : IRequest<IReadOnlyList<FormatoDocumentoDto>>;

public class GetFormatosDocumentoQueryHandler : IRequestHandler<GetFormatosDocumentoQuery, IReadOnlyList<FormatoDocumentoDto>>
{
    private readonly ICatalogosRepository _repo;

    public GetFormatosDocumentoQueryHandler(ICatalogosRepository repo) => _repo = repo;

    public async Task<IReadOnlyList<FormatoDocumentoDto>> Handle(GetFormatosDocumentoQuery q, CancellationToken ct)
    {
        var formatos = await _repo.GetFormatosDocumentoAsync(ct);
        return formatos
            .Select(f => new FormatoDocumentoDto(f.Id, f.Codigo, f.Nombre))
            .ToList();
    }
}
