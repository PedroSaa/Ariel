using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;
using DocFlow.Domain.ValueObjects.RRHH;

namespace DocFlow.Application.RRHH.DTOs;

// ─── Jornada ─────────────────────────────────────────────────────────────────

public record JornadaBloqueDto(
    string DiaSemana,
    string HoraInicio,
    string HoraFin,
    int MinutosColacion,
    int MinutosLaborales);

public record JornadaDto(
    Guid Id,
    string Nombre,
    string? Descripcion,
    bool Activa,
    int ToleranciaAtrasoMinutos,
    double HorasSemanalesTeoricas,
    Guid CreadoPor,
    string CreadoEn,
    string ActualizadoEn,
    IReadOnlyList<JornadaBloqueDto> Bloques);

public record JornadaResumenDto(
    Guid Id,
    string Nombre,
    bool Activa,
    int ToleranciaAtrasoMinutos,
    double HorasSemanalesTeoricas,
    int CantidadBloques);

public record PaginatedJornadasResponse(
    IReadOnlyList<JornadaResumenDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

// ─── Mappers ─────────────────────────────────────────────────────────────────

internal static class JornadaDtoMapper
{
    public static JornadaBloqueDto ToBloque(JornadaBloque b) => new(
        b.DiaSemana.ToString(),
        b.HoraInicio.ToString("HH:mm"),
        b.HoraFin.ToString("HH:mm"),
        b.MinutosColacion,
        b.MinutosLaborales);

    public static JornadaDto ToDetail(Jornada j) => new(
        j.Id,
        j.Nombre,
        j.Descripcion,
        j.Activa,
        j.ToleranciaAtrasoMinutos,
        j.HorasSemanalesTeoricas(),
        j.CreadoPor,
        j.CreadoEn.ToString("o"),
        j.ActualizadoEn.ToString("o"),
        j.Bloques.Select(ToBloque).ToList());

    public static JornadaResumenDto ToResumen(Jornada j) => new(
        j.Id,
        j.Nombre,
        j.Activa,
        j.ToleranciaAtrasoMinutos,
        j.HorasSemanalesTeoricas(),
        j.Bloques.Count);
}
