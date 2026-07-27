namespace DocFlow.Application.Bandeja.DTOs;

public record DocumentoDetalleDto(
    Guid Id,
    int Correlativo,
    string Numero,
    string FechaDocumento,
    string Formato,
    string Remitente,
    string Materia,
    string Prioridad,
    string Estado,
    bool Destacado,
    bool EsExterno,
    string CreadoEn,
    string ActualizadoEn,
    Guid CreadoPor,
    string? NombreCreador,
    Guid? DestinatarioId,
    string? NombreDestinatario,
    Guid? DepartamentoDestinoId,
    string? NombreDepartamentoDestino,
    IReadOnlyList<AdjuntoDetalleDto> Adjuntos,
    IReadOnlyList<TareaDetalleDto> Tareas,
    IReadOnlyList<MovimientoDetalleDto> Historial,
    IReadOnlyList<ObservacionDetalleDto> Observaciones,
    IReadOnlyList<ReferenciaDetalleDto> Referencias,
    bool TieneFirma = false,
    string? TipoDocumento = null,
    string? Categoria = null,
    string? SubCategoria = null,
    string? Clasificacion = null,
    string? DepartamentoOriginador = null,
    string? Responsable = null,
    string? FechaIngreso = null,
    string? FechaRecepcion = null,
    string? FechaEnvio = null,
    string? FechaExpiracion = null,
    string? MedioEnvio = null,
    string? NombreMedioEnvio = null,
    string? RutMedioEnvio = null,
    string? Tema = null,
    IReadOnlyList<string>? DestinosInternos = null,
    string? OrigenDestinos = null);

public record AdjuntoDetalleDto(
    Guid Id,
    string NombreArchivo,
    string Url,
    long Tamano,
    string CreadoEn);

public record TareaDetalleDto(
    Guid Id,
    string Descripcion,
    Guid? AsignadoAId,
    string? AsignadoANombre,
    Guid MandanteId,
    string? MandanteNombre,
    string? Observacion,
    string? Respuesta,
    string? FechaRespuesta,
    string? FechaCumplimiento,
    bool Completada,
    bool Anulada,
    string CreadoEn,
    IReadOnlyList<TareaRespuestaDetalleDto> Respuestas);

public record TareaRespuestaDetalleDto(
    Guid Id,
    Guid UsuarioId,
    string UsuarioNombre,
    string Texto,
    bool Completa,
    string CreadoEn);

public record MovimientoDetalleDto(
    Guid Id,
    Guid UsuarioId,
    string NombreUsuario,
    string Accion,
    string? Observacion,
    Guid? DestinatarioId,
    string? NombreDestinatario,
    string FechaMovimiento);

public record ObservacionDetalleDto(
    Guid Id,
    Guid UsuarioId,
    string NombreUsuario,
    string Texto,
    string CreadoEn);

public record ReferenciaDetalleDto(
    Guid Id,
    Guid DocumentoReferenciadoId,
    string CreadoEn);
