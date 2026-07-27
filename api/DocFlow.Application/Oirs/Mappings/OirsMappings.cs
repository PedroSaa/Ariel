using DocFlow.Application.Oirs.DTOs;
using DocFlow.Domain.Entities;

namespace DocFlow.Application.Oirs.Mappings;

internal static class OirsMappings
{
    public static OirsResumenDto MapToResumen(SolicitudOirs solicitud)
    {
        return new OirsResumenDto(
            solicitud.Id,
            solicitud.Materia,
            solicitud.Descripcion,
            solicitud.Estado.ToString(),
            solicitud.CodigoSeguimiento?.Formatear(),
            solicitud.Solicitante?.Nombre ?? string.Empty,
            solicitud.Solicitante?.Email,
            solicitud.Solicitante?.Telefono,
            solicitud.UnidadDestino,
            solicitud.CreadoEn,
            solicitud.DerivadoEn,
            solicitud.RespondidoEn,
            solicitud.CerradoEn);
    }

    public static OirsDetalleDto MapToDetalle(SolicitudOirs solicitud)
    {
        return new OirsDetalleDto(
            solicitud.Id,
            solicitud.Materia,
            solicitud.Descripcion,
            solicitud.Estado.ToString(),
            solicitud.CodigoSeguimiento?.Formatear(),
            solicitud.Solicitante?.Nombre ?? string.Empty,
            solicitud.Solicitante?.Email,
            solicitud.Solicitante?.Telefono,
            solicitud.UnidadDestino,
            solicitud.ObservacionDerivacion,
            solicitud.RespuestaOficial,
            solicitud.ReferenciaDocumentoRespuesta,
            solicitud.CreadoPor,
            solicitud.CreadoEn,
            solicitud.ActualizadoEn,
            solicitud.DerivadoPor,
            solicitud.DerivadoEn,
            solicitud.RespondidoPor,
            solicitud.RespondidoEn,
            solicitud.CerradoPor,
            solicitud.CerradoEn,
            solicitud.Historial
                .OrderBy(h => h.OcurridoEn)
                .Select(MapToHistorialEntry)
                .ToList(),
            solicitud.Respuestas
                .OrderBy(r => r.RegistradaEn)
                .Select(r => new OirsRespuestaEntryDto(
                    r.Id, r.TextoRespuesta, r.ReferenciaDocumento,
                    r.UsuarioId, r.RegistradaEn))
                .ToList());
    }

    public static OirsHistorialEntryDto MapToHistorialEntry(Domain.ValueObjects.SolicitudOirsHistorialEntry h)
        => new(h.Id, h.Accion, h.EstadoAnterior, h.EstadoNuevo, h.UsuarioId, h.OcurridoEn, h.Detalle);
}
