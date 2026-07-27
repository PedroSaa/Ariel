using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Application.RRHH.DTOs;

// ─── AsignacionJornada ───────────────────────────────────────────────────────

public record AsignacionJornadaDto(
    Guid Id,
    Guid JornadaId,
    string JornadaNombre,
    string Nivel,
    Guid DestinoId,
    string FechaDesde,
    string? FechaHasta,
    Guid CreadoPor,
    string CreadoEn,
    string ActualizadoEn);

public record PaginatedAsignacionesJornadaResponse(
    IReadOnlyList<AsignacionJornadaDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

// ─── Mapper ──────────────────────────────────────────────────────────────────

internal static class AsignacionJornadaDtoMapper
{
    public static AsignacionJornadaDto ToDto(AsignacionJornada a, string jornadaNombre) => new(
        a.Id,
        a.JornadaId,
        jornadaNombre,
        a.Nivel.ToString(),
        a.DestinoId,
        a.FechaDesde.ToString("yyyy-MM-dd"),
        a.FechaHasta?.ToString("yyyy-MM-dd"),
        a.CreadoPor,
        a.CreadoEn.ToString("o"),
        a.ActualizadoEn.ToString("o"));
}
