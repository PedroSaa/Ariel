namespace DocFlow.Application.Archivadores.DTOs;

// ── List item ──
public record ArchiverItemDto(
    Guid Id,
    int Anio,
    int Mes,
    string Caja,
    string? Descripcion,
    string Estado,
    bool TienePrestamoActivo,
    string CreadoEn);

// ── Detail ──
public record ArchiverDetalleDto(
    Guid Id,
    int Anio,
    int Mes,
    string Caja,
    string? Descripcion,
    string Estado,
    string CreadoEn,
    string ActualizadoEn,
    IReadOnlyList<PrestamoDto> Prestamos);

// ── Préstamo in detail ──
public record PrestamoDto(
    Guid Id,
    Guid UsuarioId,
    string? UsuarioNombre,
    DateTime FechaPrestamo,
    DateTime? FechaDevolucion,
    string? Observacion,
    string Estado,
    bool Vencido);

// ── Paginated response ──
public record PaginatedArchivadoresResponse(
    IReadOnlyList<ArchiverItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
