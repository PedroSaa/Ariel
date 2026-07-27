using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class FirmaTicket
{
    public Guid Id { get; private set; }
    public Guid DocumentoId { get; private set; }
    public string? ExternalTicketId { get; private set; }
    public EstadoFirma Estado { get; private set; }
    public Guid SolicitadoPor { get; private set; }
    public DateTime FechaSolicitud { get; private set; }
    public DateTime? FechaValidacion { get; private set; }
    public string? Observacion { get; private set; }

    // Auditoría
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    private static readonly EstadoFirma[] EstadosTerminales =
        [EstadoFirma.Firmado, EstadoFirma.Rechazado, EstadoFirma.Expirado];

    private FirmaTicket() { }

    public static FirmaTicket Crear(
        Guid documentoId,
        Guid solicitadoPor,
        string? externalTicketId = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new FirmaTicket
        {
            Id = Guid.NewGuid(),
            DocumentoId = documentoId,
            SolicitadoPor = solicitadoPor,
            ExternalTicketId = externalTicketId,
            Estado = EstadoFirma.Pendiente,
            FechaSolicitud = now,
            CreadoEn = now,
            ActualizadoEn = now,
        };
    }

    public void IniciarProceso()
    {
        EnsureNotTerminal();
        if (Estado != EstadoFirma.Pendiente)
            throw new InvalidOperationException("Solo se puede iniciar el proceso desde el estado Pendiente.");
        Estado = EstadoFirma.EnProceso;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Firmar(DateTime fechaValidacion)
    {
        EnsureNotTerminal();
        if (Estado != EstadoFirma.Pendiente && Estado != EstadoFirma.EnProceso)
            throw new InvalidOperationException("Solo se puede firmar desde Pendiente o EnProceso.");
        Estado = EstadoFirma.Firmado;
        FechaValidacion = fechaValidacion;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Rechazar(string observacion)
    {
        EnsureNotTerminal();
        if (Estado != EstadoFirma.Pendiente && Estado != EstadoFirma.EnProceso)
            throw new InvalidOperationException("Solo se puede rechazar desde Pendiente o EnProceso.");
        Estado = EstadoFirma.Rechazado;
        Observacion = observacion;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Expirar()
    {
        EnsureNotTerminal();
        if (Estado != EstadoFirma.Pendiente && Estado != EstadoFirma.EnProceso)
            throw new InvalidOperationException("Solo se puede expirar desde Pendiente o EnProceso.");
        Estado = EstadoFirma.Expirado;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void EnsureValidable()
    {
        if (EstadosTerminales.Contains(Estado))
            throw new InvalidOperationException("Ticket no puede ser validado en su estado actual.");
    }

    private void EnsureNotTerminal()
    {
        if (EstadosTerminales.Contains(Estado))
            throw new InvalidOperationException($"No se puede transicionar desde el estado terminal {Estado}.");
    }
}
