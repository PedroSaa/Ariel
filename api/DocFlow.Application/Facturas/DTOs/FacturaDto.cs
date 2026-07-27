using DocFlow.Domain.Entities;

namespace DocFlow.Application.Facturas.DTOs;

public record FacturaResumenDto(
    Guid Id,
    Guid? ProveedorId,
    string ProveedorNombre,
    int Folio,
    string TipoDte,
    decimal MontoTotal,
    DateTime FechaEmision,
    DateTime FechaRecepcion,
    string Estado,
    DateTime? ValidadoEn,
    DateTime? AprobadoEn,
    DateTime? RechazadoEn,
    DateTime? PagadoEn);

public record FacturaDetalleDto(
    Guid Id,
    Guid? ProveedorId,
    string ProveedorNombre,
    int Folio,
    string TipoDte,
    decimal MontoTotal,
    DateTime FechaEmision,
    DateTime FechaRecepcion,
    string Estado,
    string? ValidacionResultado,
    DateTime? ValidadoEn,
    Guid? ValidadoPor,
    DateTime? AprobadoEn,
    Guid? AprobadoPor,
    DateTime? RechazadoEn,
    Guid? RechazadoPor,
    string? MotivoRechazo,
    DateTime? FechaPago,
    DateTime? PagadoEn,
    Guid? PagadoPor,
    Guid? ExpedienteId,
    string? ContratoReferencia,
    IReadOnlyList<FacturaHistorialEntryDto> Historial);

public record FacturaHistorialEntryDto(
    Guid Id,
    string Accion,
    string? EstadoAnterior,
    string EstadoNuevo,
    Guid? UsuarioId,
    DateTime OcurridoEn,
    string? Detalle);

public record PaginatedFacturasResponse(
    IReadOnlyList<FacturaResumenDto> Items,
    int TotalCount,
    int Page,
    int PageSize);
