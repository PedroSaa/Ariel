using DocFlow.Domain.Enums;
using DocFlow.Domain.ValueObjects;

namespace DocFlow.Domain.Entities;

public class SolicitudOirs
{
    public Guid Id { get; private set; }
    public string Materia { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public EstadoOIRS Estado { get; private set; }
    public CodigoSeguimientoOirs? CodigoSeguimiento { get; private set; }
    public SolicitanteInfo? Solicitante { get; private set; }
    public string? UnidadDestino { get; private set; }
    public string? ObservacionDerivacion { get; private set; }
    public string? RespuestaOficial { get; private set; }
    public string? ReferenciaDocumentoRespuesta { get; private set; }
    public Guid CreadoPor { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }
    public Guid? DerivadoPor { get; private set; }
    public DateTime? DerivadoEn { get; private set; }
    public Guid? RespondidoPor { get; private set; }
    public DateTime? RespondidoEn { get; private set; }
    public Guid? CerradoPor { get; private set; }
    public DateTime? CerradoEn { get; private set; }

    // Owned collections
    private readonly List<SolicitudOirsHistorialEntry> _historial = new();
    public IReadOnlyCollection<SolicitudOirsHistorialEntry> Historial => _historial.AsReadOnly();

    private readonly List<SolicitudOirsRespuestaEntry> _respuestas = new();
    public IReadOnlyCollection<SolicitudOirsRespuestaEntry> Respuestas => _respuestas.AsReadOnly();

    private SolicitudOirs() { }

    /// <summary>
    /// Creates a new OIRS solicitude in the "Recibido" state and records the initial history entry.
    /// </summary>
    public static SolicitudOirs Crear(
        string materia,
        string? descripcion,
        SolicitanteInfo solicitante,
        CodigoSeguimientoOirs codigoSeguimiento,
        Guid creadoPor,
        DateTime ahora,
        string? detalleIngreso = null)
    {
        if (string.IsNullOrWhiteSpace(materia))
            throw new ArgumentException("La materia es obligatoria.", nameof(materia));
        ArgumentNullException.ThrowIfNull(solicitante);
        ArgumentNullException.ThrowIfNull(codigoSeguimiento);

        var solicitud = new SolicitudOirs
        {
            Id = Guid.NewGuid(),
            Materia = materia,
            Descripcion = descripcion,
            Estado = EstadoOIRS.Recibido,
            CodigoSeguimiento = codigoSeguimiento,
            Solicitante = solicitante,
            CreadoPor = creadoPor,
            CreadoEn = ahora,
            ActualizadoEn = ahora,
        };

        solicitud._historial.Add(SolicitudOirsHistorialEntry.Crear(
            "Recibir", null, EstadoOIRS.Recibido.ToString(), creadoPor, ahora, detalleIngreso));

        return solicitud;
    }

    /// <summary>Derives the solicitude to a unit (external routing).</summary>
    public void Derivar(string unidadDestino, string? observacion, Guid usuarioId, DateTime ahora)
        => AplicarDerivacion("Derivar", unidadDestino, observacion, usuarioId, ahora);

    /// <summary>Re-derives the solicitude internally within the virtual office.</summary>
    public void DerivarInterno(string unidadDestino, string? observacion, Guid usuarioId, DateTime ahora)
        => AplicarDerivacion("DerivarInterno", unidadDestino, observacion, usuarioId, ahora);

    /// <summary>Registers the official response and moves the solicitude to "Respondido".</summary>
    public void Responder(string textoRespuesta, string? referenciaDocumento, Guid usuarioId, DateTime ahora)
    {
        EnsureNoCerrada();
        if (string.IsNullOrWhiteSpace(textoRespuesta))
            throw new ArgumentException("El texto de respuesta es obligatorio.", nameof(textoRespuesta));

        var estadoAnterior = Estado.ToString();
        RespuestaOficial = textoRespuesta;
        ReferenciaDocumentoRespuesta = referenciaDocumento;
        Estado = EstadoOIRS.Respondido;
        RespondidoPor = usuarioId;
        RespondidoEn = ahora;
        ActualizadoEn = ahora;

        _historial.Add(SolicitudOirsHistorialEntry.Crear(
            "Responder", estadoAnterior, EstadoOIRS.Respondido.ToString(), usuarioId, ahora));
        _respuestas.Add(SolicitudOirsRespuestaEntry.Crear(
            textoRespuesta, referenciaDocumento, usuarioId, ahora));
    }

    /// <summary>Closes the solicitude.</summary>
    public void Cerrar(Guid usuarioId, DateTime ahora, string? observacion = null)
    {
        EnsureNoCerrada();

        var estadoAnterior = Estado.ToString();
        Estado = EstadoOIRS.Cerrado;
        CerradoPor = usuarioId;
        CerradoEn = ahora;
        ActualizadoEn = ahora;

        _historial.Add(SolicitudOirsHistorialEntry.Crear(
            "Cerrar", estadoAnterior, EstadoOIRS.Cerrado.ToString(), usuarioId, ahora, observacion));
    }

    private void AplicarDerivacion(string accion, string unidadDestino, string? observacion, Guid usuarioId, DateTime ahora)
    {
        EnsureNoCerrada();
        if (string.IsNullOrWhiteSpace(unidadDestino))
            throw new ArgumentException("La unidad de destino es obligatoria.", nameof(unidadDestino));

        var estadoAnterior = Estado.ToString();
        UnidadDestino = unidadDestino;
        ObservacionDerivacion = observacion;
        Estado = EstadoOIRS.Derivado;
        DerivadoPor = usuarioId;
        DerivadoEn = ahora;
        ActualizadoEn = ahora;

        _historial.Add(SolicitudOirsHistorialEntry.Crear(
            accion, estadoAnterior, EstadoOIRS.Derivado.ToString(), usuarioId, ahora, observacion));
    }

    private void EnsureNoCerrada()
    {
        if (Estado == EstadoOIRS.Cerrado)
            throw new InvalidOperationException("La solicitud OIRS ya está cerrada.");
    }
}
