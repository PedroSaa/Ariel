using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

/// <summary>
/// Tracking entity that links a Documento to its DocDigital (Gobierno Digital) metadata.
/// Manages the estado lifecycle: Pendiente → Entregado → Lectura → Archivado.
/// </summary>
public class DocDigitalDocumento
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string DocDigitalId { get; private set; } = string.Empty;
    public string Cite { get; private set; } = string.Empty;
    public EstadoSeguimiento Estado { get; private set; }
    public DateTime FechaUltimaActualizacion { get; private set; }

    // Navigation
    public Documento? Documento { get; private set; }

    private DocDigitalDocumento() { }

    /// <summary>
    /// Creates a new DocDigitalDocumento with Estado=Pendiente and FechaUltimaActualizacion=UtcNow.
    /// </summary>
    public static DocDigitalDocumento Crear(
        Guid id,
        Guid documentoId,
        string docDigitalId,
        string cite)
    {
        return new DocDigitalDocumento
        {
            Id = id,
            DocumentoId = documentoId,
            DocDigitalId = docDigitalId,
            Cite = cite,
            Estado = EstadoSeguimiento.Pendiente,
            FechaUltimaActualizacion = DateTime.UtcNow,
        };
    }

    /// <summary>
    /// Updates the tracking state following the ordered lifecycle:
    /// Pendiente → Entregado → Lectura → Archivado.
    /// Skipping states or backwards transitions are prohibited.
    /// FechaUltimaActualizacion is automatically set to UtcNow on each valid transition.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the transition is invalid (skip or backwards).
    /// </exception>
    public void ActualizarEstado(EstadoSeguimiento nuevoEstado)
    {
        if (Estado == nuevoEstado)
            return;

        if (!EsTransicionValida(nuevoEstado))
            throw new InvalidOperationException(
                $"Transición inválida de '{Estado}' a '{nuevoEstado}'. " +
                $"El ciclo de vida es: Pendiente → Entregado → Lectura → Archivado.");

        Estado = nuevoEstado;
        FechaUltimaActualizacion = DateTime.UtcNow;
    }

    private bool EsTransicionValida(EstadoSeguimiento nuevoEstado)
    {
        return Estado switch
        {
            EstadoSeguimiento.Pendiente => nuevoEstado == EstadoSeguimiento.Entregado,
            EstadoSeguimiento.Entregado => nuevoEstado == EstadoSeguimiento.Lectura,
            EstadoSeguimiento.Lectura => nuevoEstado == EstadoSeguimiento.Archivado,
            EstadoSeguimiento.Archivado => false, // Terminal state — no further transitions
            _ => false,
        };
    }
}
