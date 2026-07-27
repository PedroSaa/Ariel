using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Entities;

public class Factura
{
    public Guid Id { get; private set; }
    public Guid? ProveedorId { get; private set; }
    public string ProveedorNombre { get; private set; } = string.Empty;
    public Rut? ProveedorRut { get; private set; }
    public int Folio { get; private set; }
    public TipoDTE TipoDte { get; private set; }
    public decimal MontoTotal { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public DateTime FechaRecepcion { get; private set; }
    public EstadoFactura Estado { get; private set; }
    public string? ValidacionResultado { get; private set; }
    public DateTime? ValidadoEn { get; private set; }
    public Guid? ValidadoPor { get; private set; }
    public DateTime? AprobadoEn { get; private set; }
    public Guid? AprobadoPor { get; private set; }
    public DateTime? RechazadoEn { get; private set; }
    public Guid? RechazadoPor { get; private set; }
    public string? MotivoRechazo { get; private set; }
    public DateTime? FechaPago { get; private set; }
    public DateTime? PagadoEn { get; private set; }
    public Guid? PagadoPor { get; private set; }
    public Guid? ExpedienteId { get; private set; }
    public string? ContratoReferencia { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }
    public Guid CreadoPor { get; private set; }

    // Navigation
    private readonly List<FacturaHistorialEntry> _historial = new();
    public IReadOnlyCollection<FacturaHistorialEntry> Historial => _historial.AsReadOnly();

    private Factura() { }
}

public class FacturaHistorialEntry
{
    public Guid Id { get; private set; }
    public string Accion { get; private set; } = string.Empty;
    public string? EstadoAnterior { get; private set; }
    public string EstadoNuevo { get; private set; } = string.Empty;
    public Guid? UsuarioId { get; private set; }
    public DateTime OcurridoEn { get; private set; }
    public string? Detalle { get; private set; }

    private FacturaHistorialEntry() { }
}
