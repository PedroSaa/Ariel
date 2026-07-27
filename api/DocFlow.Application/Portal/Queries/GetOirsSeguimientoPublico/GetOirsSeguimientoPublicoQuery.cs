using DocFlow.Domain.Interfaces;
using DocFlow.Domain.ValueObjects;
using MediatR;

namespace DocFlow.Application.Portal.Queries.GetOirsSeguimientoPublico;

/// <summary>
/// Public, non-authenticated view of an OIRS solicitude looked up by its tracking code.
/// Deliberately excludes internal data (assigned unit, staff ids, derivation notes).
/// </summary>
public record OirsSeguimientoPublicoDto(
    string CodigoSeguimiento,
    string Materia,
    string Estado,
    DateTime CreadoEn,
    DateTime ActualizadoEn,
    DateTime? RespondidoEn,
    DateTime? CerradoEn,
    string? RespuestaOficial);

public record GetOirsSeguimientoPublicoQuery(string Codigo) : IRequest<OirsSeguimientoPublicoDto>;

public class GetOirsSeguimientoPublicoQueryHandler
    : IRequestHandler<GetOirsSeguimientoPublicoQuery, OirsSeguimientoPublicoDto>
{
    private readonly IOirsRepository _repository;

    public GetOirsSeguimientoPublicoQueryHandler(IOirsRepository repository) => _repository = repository;

    public async Task<OirsSeguimientoPublicoDto> Handle(GetOirsSeguimientoPublicoQuery query, CancellationToken ct)
    {
        if (!CodigoSeguimientoOirs.TryParse(query.Codigo, out var codigo) || codigo is null)
            throw new KeyNotFoundException("El código de seguimiento no es válido.");

        var solicitud = await _repository.GetByCodigoSeguimientoAsync(codigo, ct)
            ?? throw new KeyNotFoundException("No existe una solicitud con ese código de seguimiento.");

        return new OirsSeguimientoPublicoDto(
            solicitud.CodigoSeguimiento!.Formatear(),
            solicitud.Materia,
            solicitud.Estado.ToString(),
            solicitud.CreadoEn,
            solicitud.ActualizadoEn,
            solicitud.RespondidoEn,
            solicitud.CerradoEn,
            solicitud.RespuestaOficial);
    }
}
