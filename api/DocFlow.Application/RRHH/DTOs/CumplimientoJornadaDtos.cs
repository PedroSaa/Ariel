namespace DocFlow.Application.RRHH.DTOs;

// ─── Estado ──────────────────────────────────────────────────────────────────

/// <summary>
/// Compliance state for a single employee-day.
/// </summary>
public enum EstadoCumplimiento
{
    /// <summary>No applicable jornada assignment or no bloque for that weekday.</summary>
    SinJornada,

    /// <summary>Assignment exists but the employee registered zero marks that day.</summary>
    SinMarcas,

    /// <summary>Marks are present but the last pair is incomplete (odd count / last is Entrada).</summary>
    Incompleta,

    /// <summary>At least one complete Entrada→Salida pair and the last mark is Salida.</summary>
    Completa,
}

// ─── ResumenJornadaDiaDto ─────────────────────────────────────────────────────

/// <summary>
/// Per-day compliance summary for a single employee.
/// </summary>
public record ResumenJornadaDiaDto(
    string Fecha,
    Guid EmpleadoId,
    bool TieneJornadaAsignada,
    string DiaSemana,
    string? HoraInicioEsperada,
    string? HoraFinEsperada,
    int MinutosEsperados,
    int MinutosTrabajados,
    int AtrasoMinutos,
    int SalidaAnticipadaMinutos,
    string Estado,
    bool ConAtraso);

// ─── ResumenEquipoJornadaItemDto ──────────────────────────────────────────────

/// <summary>
/// Per-employee line in a team compliance rollup (uses first/last mark only,
/// not the full multi-pair precision of <see cref="ResumenJornadaDiaDto"/>).
/// </summary>
public record ResumenEquipoJornadaItemDto(
    Guid EmpleadoId,
    string NombreEmpleado,
    Guid DepartamentoId,
    string Fecha,
    bool TieneJornadaAsignada,
    string? PrimerMarcaje,
    string? UltimoMarcaje,
    int MinutosEsperados,
    int AtrasoMinutos,
    string Estado);

/// <summary>
/// Paginated response for team compliance queries.
/// </summary>
public record PaginatedResumenEquipoResponse(
    IReadOnlyList<ResumenEquipoJornadaItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

// ─── Internal calculation result (not exposed via HTTP) ──────────────────────

/// <summary>
/// Raw calculation output from <see cref="DocFlow.Application.RRHH.Services.CalculadoraCumplimientoJornada"/>.
/// </summary>
public record CumplimientoCalcResult(
    int MinutosTrabajados,
    int MinutosEsperados,
    int AtrasoMinutos,
    int SalidaAnticipadaMinutos,
    bool ConAtraso,
    EstadoCumplimiento Estado);
