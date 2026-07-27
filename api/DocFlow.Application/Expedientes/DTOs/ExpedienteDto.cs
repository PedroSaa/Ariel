namespace DocFlow.Application.Expedientes.DTOs;

// ── List item ──
public record ExpedienteItemDto(
    Guid Id,
    string NumeroExpediente,
    string Titulo,
    string? Descripcion,
    string? TipoExpediente,
    string Estado,
    string FechaCreacion,
    DateTime? FechaCierre,
    Guid? DepartamentoId,
    string? DepartamentoNombre,
    Guid? ResponsableId,
    string? ResponsableNombre,
    int TotalDocumentos,
    int TotalTareas);

// ── Detail ──
public record ExpedienteDetalleDto(
    Guid Id,
    string NumeroExpediente,
    string Titulo,
    string? Descripcion,
    string? TipoExpediente,
    string Estado,
    string FechaCreacion,
    DateTime? FechaCierre,
    Guid? DepartamentoId,
    string? DepartamentoNombre,
    Guid? ResponsableId,
    string? ResponsableNombre,
    string CreadoEn,
    string ActualizadoEn,
    Guid CreadoPor,
    IReadOnlyList<DocumentoEnExpedienteDto> Documentos,
    IReadOnlyList<HitoDto> Hitos,
    IReadOnlyList<TareaExpedienteDto> Tareas);

// ── Nested detail DTOs ──
public record DocumentoEnExpedienteDto(
    Guid Id,
    int Correlativo,
    string Numero,
    string FechaDocumento,
    string Formato,
    string Materia,
    string Estado,
    string Remitente,
    string FechaAgregado);

public record HitoDto(
    Guid Id,
    string Titulo,
    string? Descripcion,
    string Fecha,
    string Tipo,
    int Orden,
    bool Completado,
    Guid? ParentHitoId);

public record TareaExpedienteDto(
    Guid Id,
    string Descripcion,
    Guid? AsignadoAId,
    string? AsignadoANombre,
    DateTime? FechaVencimiento,
    bool Completada,
    DateTime? FechaCompletado,
    string CreadoEn);

// ── Bitácora ──
public record BitacoraItemDto(
    Guid Id,
    string Fecha,
    Guid UsuarioId,
    string? UsuarioNombre,
    string Accion,
    string? Detalle,
    string? EntidadAfectada);

// ── Historial (field-level diff) ──
public record CambioCampoDto(
    string Campo,
    string? ValorAnterior,
    string? ValorNuevo,
    string Fecha,
    Guid UsuarioId,
    string? UsuarioNombre);

// ── Tree view ──
public record TreeNodeDto(
    Guid Id,
    string Tipo,   // "Hito" | "Documento"
    string Titulo,
    int? Orden,
    bool? Completado,
    Guid? ParentId,
    IReadOnlyList<TreeNodeDto> Hijos);

// ── Paginated response ──
public record PaginatedExpedientesResponse(
    IReadOnlyList<ExpedienteItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);

public record PaginatedBitacoraResponse(
    IReadOnlyList<BitacoraItemDto> Items,
    int TotalItems,
    int Pagina,
    int TotalPaginas);
