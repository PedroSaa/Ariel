namespace DocFlow.Application.Oirs.DTOs;

public record OirsResumenDto(
    Guid Id,
    string Materia,
    string? Descripcion,
    string Estado,
    string? CodigoSeguimiento,
    string SolicitanteNombre,
    string? SolicitanteEmail,
    string? SolicitanteTelefono,
    string? UnidadDestino,
    DateTime CreadoEn,
    DateTime? DerivadoEn,
    DateTime? RespondidoEn,
    DateTime? CerradoEn);

public record OirsDetalleDto(
    Guid Id,
    string Materia,
    string? Descripcion,
    string Estado,
    string? CodigoSeguimiento,
    string SolicitanteNombre,
    string? SolicitanteEmail,
    string? SolicitanteTelefono,
    string? UnidadDestino,
    string? ObservacionDerivacion,
    string? RespuestaOficial,
    string? ReferenciaDocumentoRespuesta,
    Guid CreadoPor,
    DateTime CreadoEn,
    DateTime ActualizadoEn,
    Guid? DerivadoPor,
    DateTime? DerivadoEn,
    Guid? RespondidoPor,
    DateTime? RespondidoEn,
    Guid? CerradoPor,
    DateTime? CerradoEn,
    IReadOnlyList<OirsHistorialEntryDto> Historial,
    IReadOnlyList<OirsRespuestaEntryDto> Respuestas);

public record OirsHistorialEntryDto(
    Guid Id,
    string Accion,
    string? EstadoAnterior,
    string EstadoNuevo,
    Guid UsuarioId,
    DateTime OcurridoEn,
    string? Detalle);

public record OirsRespuestaEntryDto(
    Guid Id,
    string TextoRespuesta,
    string? ReferenciaDocumento,
    Guid UsuarioId,
    DateTime RegistradaEn);

public record PaginatedOirsResponse(
    IReadOnlyList<OirsResumenDto> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => PageSize > 0
        ? (int)Math.Ceiling(TotalCount / (double)PageSize)
        : 0;
}
