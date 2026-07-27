using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Oirs.Queries.GetOirsTrazabilidad;

public record GetOirsTrazabilidadQuery(Guid Id) : IRequest<IReadOnlyList<OirsHistorialEntryDto>>;

public class GetOirsTrazabilidadQueryHandler
    : IRequestHandler<GetOirsTrazabilidadQuery, IReadOnlyList<OirsHistorialEntryDto>>
{
    private readonly IOirsRepository _repository;

    public GetOirsTrazabilidadQueryHandler(IOirsRepository repository) => _repository = repository;

    public async Task<IReadOnlyList<OirsHistorialEntryDto>> Handle(GetOirsTrazabilidadQuery query, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(query.Id, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {query.Id} no encontrada.");

        return solicitud.Historial
            .OrderBy(h => h.OcurridoEn)
            .Select(OirsMappings.MapToHistorialEntry)
            .ToList();
    }
}
