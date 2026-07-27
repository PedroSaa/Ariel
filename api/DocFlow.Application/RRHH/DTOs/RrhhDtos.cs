using DocFlow.Domain.Entities.RRHH;
using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Application.RRHH.DTOs;

// ─── Permiso ────────────────────────────────────────────────────────────────

public record PermisoListItemDto(
    Guid Id,
    Guid SolicitanteId,
    string Tipo,
    string Motivo,
    string FechaInicio,
    string FechaFin,
    bool EsJornadaCompleta,
    string Estado);

public record PermisoDetalleDto(
    Guid Id,
    Guid SolicitanteId,
    string Tipo,
    string Motivo,
    string? Descripcion,
    string FechaInicio,
    string FechaFin,
    bool EsJornadaCompleta,
    string? HoraInicio,
    string? HoraFin,
    string Estado,
    string? MotivoRechazo,
    Guid? AprobadoPor,
    string? AprobadoEn,
    Guid? RechazadoPor,
    string? RechazadoEn,
    Guid CreadoPor,
    string CreadoEn,
    string ActualizadoEn,
    IReadOnlyList<RrhhHistorialDto> Historial);

public record PermisoCreado(Guid Id, string Estado);

// ─── HorasExtra ─────────────────────────────────────────────────────────────

public record HorasExtraListItemDto(
    Guid Id,
    Guid FuncionarioId,
    string Fecha,
    string HoraInicio,
    string HoraFin,
    decimal CantidadHoras,
    string Motivo,
    string Estado);

public record HorasExtraDetalleDto(
    Guid Id,
    Guid FuncionarioId,
    string Fecha,
    string HoraInicio,
    string HoraFin,
    decimal CantidadHoras,
    string Motivo,
    string? Descripcion,
    string Estado,
    string? MotivoRechazo,
    Guid? AprobadoPor,
    string? AprobadoEn,
    Guid? RechazadoPor,
    string? RechazadoEn,
    Guid CreadoPor,
    string CreadoEn,
    string ActualizadoEn,
    IReadOnlyList<RrhhHistorialDto> Historial);

public record HorasExtraCreada(Guid Id, string Estado);

// ─── Shared ──────────────────────────────────────────────────────────────────

public record RrhhHistorialDto(
    Guid Id,
    string Accion,
    string? EstadoAnterior,
    string EstadoNuevo,
    Guid UsuarioId,
    string OcurridoEn,
    string? Detalle);

public record PaginatedRrhhResponse<T>(
    IReadOnlyList<T> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

// ─── Mappers ─────────────────────────────────────────────────────────────────

internal static class PermisoDtoMapper
{
    public static PermisoListItemDto ToListItem(Permiso p) => new(
        p.Id,
        p.SolicitanteId,
        p.Tipo.ToString(),
        p.Motivo,
        p.FechaInicio.ToString("yyyy-MM-dd"),
        p.FechaFin.ToString("yyyy-MM-dd"),
        p.EsJornadaCompleta,
        p.Estado.ToString());

    public static PermisoDetalleDto ToDetail(Permiso p) => new(
        p.Id,
        p.SolicitanteId,
        p.Tipo.ToString(),
        p.Motivo,
        p.Descripcion,
        p.FechaInicio.ToString("yyyy-MM-dd"),
        p.FechaFin.ToString("yyyy-MM-dd"),
        p.EsJornadaCompleta,
        p.HoraInicio?.ToString("HH:mm"),
        p.HoraFin?.ToString("HH:mm"),
        p.Estado.ToString(),
        p.MotivoRechazo,
        p.AprobadoPor,
        p.AprobadoEn?.ToString("o"),
        p.RechazadoPor,
        p.RechazadoEn?.ToString("o"),
        p.CreadoPor,
        p.CreadoEn.ToString("o"),
        p.ActualizadoEn.ToString("o"),
        p.Historial
            .OrderByDescending(x => x.OcurridoEn)
            .Select(h => new RrhhHistorialDto(h.Id, h.Accion, h.EstadoAnterior?.ToString(), h.EstadoNuevo.ToString(), h.UsuarioId, h.OcurridoEn.ToString("o"), h.Detalle))
            .ToList());
}

internal static class HorasExtraDtoMapper
{
    public static HorasExtraListItemDto ToListItem(HorasExtra h) => new(
        h.Id,
        h.FuncionarioId,
        h.Fecha.ToString("yyyy-MM-dd"),
        h.HoraInicio.ToString("HH:mm"),
        h.HoraFin.ToString("HH:mm"),
        h.CantidadHoras,
        h.Motivo,
        h.Estado.ToString());

    public static HorasExtraDetalleDto ToDetail(HorasExtra h) => new(
        h.Id,
        h.FuncionarioId,
        h.Fecha.ToString("yyyy-MM-dd"),
        h.HoraInicio.ToString("HH:mm"),
        h.HoraFin.ToString("HH:mm"),
        h.CantidadHoras,
        h.Motivo,
        h.Descripcion,
        h.Estado.ToString(),
        h.MotivoRechazo,
        h.AprobadoPor,
        h.AprobadoEn?.ToString("o"),
        h.RechazadoPor,
        h.RechazadoEn?.ToString("o"),
        h.CreadoPor,
        h.CreadoEn.ToString("o"),
        h.ActualizadoEn.ToString("o"),
        h.Historial
            .OrderByDescending(x => x.OcurridoEn)
            .Select(e => new RrhhHistorialDto(e.Id, e.Accion, e.EstadoAnterior?.ToString(), e.EstadoNuevo.ToString(), e.UsuarioId, e.OcurridoEn.ToString("o"), e.Detalle))
            .ToList());
}
