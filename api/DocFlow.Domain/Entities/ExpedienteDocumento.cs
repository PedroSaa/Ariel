namespace DocFlow.Domain.Entities;

public class ExpedienteDocumento
{
    public Guid ExpedienteId { get; private set; }
    public Guid DocumentoId { get; private set; }
    public DateTime FechaAgregado { get; private set; }
    public Guid? AgregadoPorId { get; private set; }

    // Navigation
    public Expediente? Expediente { get; private set; }
    public Documento? Documento { get; private set; }
    public Usuario? AgregadoPor { get; private set; }

    private ExpedienteDocumento() { }

    public static ExpedienteDocumento Crear(
        Guid expedienteId,
        Guid documentoId,
        Guid? agregadoPorId = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new ExpedienteDocumento
        {
            ExpedienteId = expedienteId,
            DocumentoId = documentoId,
            FechaAgregado = now,
            AgregadoPorId = agregadoPorId,
        };
    }
}
