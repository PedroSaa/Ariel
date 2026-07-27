using System.Reflection;
using DocFlow.Application.Facturas.DTOs;
using DocFlow.Domain.Entities;

namespace DocFlow.Application.Facturas.Mappings;

internal static class FacturaMappings
{
    public static FacturaResumenDto MapToResumen(Factura factura)
    {
        return new FacturaResumenDto(
            factura.Id,
            factura.ProveedorId,
            factura.ProveedorNombre,
            factura.Folio,
            factura.TipoDte.ToString(),
            factura.MontoTotal,
            factura.FechaEmision,
            factura.FechaRecepcion,
            factura.Estado.ToString(),
            factura.ValidadoEn,
            factura.AprobadoEn,
            factura.RechazadoEn,
            factura.PagadoEn);
    }

    public static FacturaDetalleDto MapToDetalle(Factura factura)
    {
        return new FacturaDetalleDto(
            factura.Id,
            factura.ProveedorId,
            factura.ProveedorNombre,
            factura.Folio,
            factura.TipoDte.ToString(),
            factura.MontoTotal,
            factura.FechaEmision,
            factura.FechaRecepcion,
            factura.Estado.ToString(),
            factura.ValidacionResultado,
            factura.ValidadoEn,
            factura.ValidadoPor,
            factura.AprobadoEn,
            factura.AprobadoPor,
            factura.RechazadoEn,
            factura.RechazadoPor,
            factura.MotivoRechazo,
            factura.FechaPago,
            factura.PagadoEn,
            factura.PagadoPor,
            factura.ExpedienteId,
            factura.ContratoReferencia,
            factura.Historial
                .Select(h => new FacturaHistorialEntryDto(
                    h.Id,
                    h.Accion,
                    h.EstadoAnterior,
                    h.EstadoNuevo,
                    h.UsuarioId,
                    h.OcurridoEn,
                    h.Detalle))
                .ToList());
    }

    public static void AddHistorialEntry(
        Factura factura,
        string accion,
        string? estadoAnterior,
        string estadoNuevo,
        Guid usuarioId,
        string? detalle = null)
    {
        var entryType = typeof(FacturaHistorialEntry);
        var entry = (FacturaHistorialEntry)Activator.CreateInstance(entryType, nonPublic: true)!;

        entryType.GetProperty("Id")!.SetValue(entry, Guid.NewGuid());
        entryType.GetProperty("Accion")!.SetValue(entry, accion);
        entryType.GetProperty("EstadoAnterior")!.SetValue(entry, estadoAnterior);
        entryType.GetProperty("EstadoNuevo")!.SetValue(entry, estadoNuevo);
        entryType.GetProperty("UsuarioId")!.SetValue(entry, usuarioId);
        entryType.GetProperty("OcurridoEn")!.SetValue(entry, DateTime.UtcNow);
        entryType.GetProperty("Detalle")!.SetValue(entry, detalle);

        var field = typeof(Factura).GetField("_historial", BindingFlags.Instance | BindingFlags.NonPublic);
        var list = (List<FacturaHistorialEntry>)field!.GetValue(factura)!;
        list.Add(entry);
    }
}
