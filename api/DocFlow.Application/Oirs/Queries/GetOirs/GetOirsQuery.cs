using DocFlow.Application.Oirs.DTOs;
using DocFlow.Application.Oirs.Mappings;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Oirs.Queries.GetOirs;

public record GetOirsQuery(Guid Id) : IRequest<OirsDetalleDto>;

public class GetOirsQueryHandler : IRequestHandler<GetOirsQuery, OirsDetalleDto>
{
    private readonly IOirsRepository _repository;

    public GetOirsQueryHandler(IOirsRepository repository) => _repository = repository;

    public async Task<OirsDetalleDto> Handle(GetOirsQuery query, CancellationToken ct)
    {
        var solicitud = await _repository.GetByIdAsync(query.Id, ct)
            ?? throw new KeyNotFoundException($"Solicitud OIRS {query.Id} no encontrada.");

        return OirsMappings.MapToDetalle(solicitud);
    }
}
