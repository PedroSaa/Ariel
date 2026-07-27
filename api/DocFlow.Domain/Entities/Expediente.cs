using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Expediente
{
    public Guid Id { get; private set; }
    public string NumeroExpediente { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string? TipoExpediente { get; private set; }
    public EstadoExpediente Estado { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaCierre { get; private set; }
    public Guid? DepartamentoId { get; private set; }
    public Guid? ResponsableId { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }
    public Guid CreadoPor { get; private set; }

    // Navigation properties
    public Departamento? Departamento { get; private set; }
    public Usuario? Responsable { get; private set; }
    public ICollection<ExpedienteDocumento> Documentos { get; private set; } = new List<ExpedienteDocumento>();
    public ICollection<Hito> Hitos { get; private set; } = new List<Hito>();
    public ICollection<BitacoraExpediente> Bitacora { get; private set; } = new List<BitacoraExpediente>();
    public ICollection<TareaExpediente> Tareas { get; private set; } = new List<TareaExpediente>();

    private Expediente() { }

    public static Expediente Crear(
        Guid id,
        string numeroExpediente,
        string titulo,
        Guid creadoPor,
        string? descripcion = null,
        string? tipoExpediente = null,
        Guid? departamentoId = null,
        Guid? responsableId = null,
        DateTime? refTime = null)
    {
        var now = refTime ?? DateTime.UtcNow;
        return new Expediente
        {
            Id = id,
            NumeroExpediente = numeroExpediente,
            Titulo = titulo,
            Descripcion = descripcion,
            TipoExpediente = tipoExpediente,
            Estado = EstadoExpediente.Activo,
            FechaCreacion = now,
            DepartamentoId = departamentoId,
            ResponsableId = responsableId,
            CreadoEn = now,
            ActualizadoEn = now,
            CreadoPor = creadoPor,
        };
    }

    public void Cerrar()
    {
        if (Estado == EstadoExpediente.Cerrado)
            return;

        Estado = EstadoExpediente.Cerrado;
        FechaCierre = DateTime.UtcNow;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Suspender()
    {
        if (Estado != EstadoExpediente.Activo)
            throw new InvalidOperationException("Solo se puede suspender un expediente activo.");

        Estado = EstadoExpediente.Suspendido;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Reanudar()
    {
        if (Estado != EstadoExpediente.Suspendido)
            throw new InvalidOperationException("Solo se puede reanudar un expediente suspendido.");

        Estado = EstadoExpediente.Activo;
        ActualizadoEn = DateTime.UtcNow;
    }
}
