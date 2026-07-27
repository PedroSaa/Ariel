using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class Documento
{
    public Guid Id { get; private set; }
    public int Correlativo { get; private set; }
    public string Numero { get; private set; } = string.Empty;
    public DateOnly FechaDocumento { get; private set; }
    public TipoFormato Formato { get; private set; }
    public string Remitente { get; private set; } = string.Empty;
    public string Materia { get; private set; } = string.Empty;
    public string Prioridad { get; private set; } = "Baja";
    public EstadoDocumento Estado { get; private set; }
    public bool Destacado { get; private set; }
    public bool EstaEliminado { get; private set; }

    // Metadata heredada / detalle extendido
    public DateTime? FechaIngreso { get; private set; }
    public DateTime? FechaRecepcion { get; private set; }
    public DateTime? FechaEnvio { get; private set; }
    public DateTime? FechaExpiracion { get; private set; }
    public string? Tema { get; private set; }
    public string? Categoria { get; private set; }
    public string? SubCategoria { get; private set; }
    public string? Clasificacion { get; private set; }
    public string? FormaEnvio { get; private set; }

    // Auditoría
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }
    public Guid CreadoPor { get; private set; }

    // Origen del documento
    public bool EsExterno { get; private set; }

    // Relaciones
    public Guid? DestinatarioId { get; private set; }
    public Guid? DepartamentoDestinoId { get; private set; }
    public Guid? DepartamentoOriginadorId { get; private set; }
    public Guid? ResponsableId { get; private set; }
    public Usuario? Destinatario { get; private set; }
    public Usuario? Creador { get; private set; }
    public Usuario? Responsable { get; private set; }
    public Departamento? DepartamentoOriginador { get; private set; }
    public Departamento? DepartamentoDestino { get; private set; }
    public ICollection<Movimiento> Movimientos { get; private set; } = [];
    public ICollection<Tarea> Tareas { get; private set; } = [];
    public ICollection<Adjunto> Adjuntos { get; private set; } = [];
    public ICollection<Referencia> Referencias { get; private set; } = [];
    public ICollection<Observacion> Observaciones { get; private set; } = [];

    // Documento Online
    public Guid? DocumentoOnlineId { get; private set; }
    public DocumentoOnline? DocumentoOnline { get; private set; }

    // Indicadores calculados (no persistidos — los resuelve el repositorio)
    public bool TieneTareas { get; set; }
    public bool TieneImagen { get; set; }
    public bool TieneAdjuntos { get; set; }
    public bool TieneReferencias { get; set; }
    public bool TieneObservaciones { get; set; }
    public bool TieneFirma { get; set; }
    public bool TieneDocumentoOnline { get; set; }

    private Documento() { }

    public static Documento Crear(
        Guid id,
        int correlativo,
        string numero,
        DateOnly fechaDocumento,
        TipoFormato formato,
        string remitente,
        string materia,
        Guid creadoPor,
        Guid? destinatarioId = null,
        Guid? departamentoDestinoId = null,
        bool esExterno = true)
    {
        return new Documento
        {
            Id = id,
            Correlativo = correlativo,
            Numero = numero,
            FechaDocumento = fechaDocumento,
            Formato = formato,
            Remitente = remitente,
            Materia = materia,
            Estado = EstadoDocumento.Pendiente,
            EsExterno = esExterno,
            CreadoPor = creadoPor,
            DestinatarioId = destinatarioId,
            DepartamentoDestinoId = departamentoDestinoId,
            FechaIngreso = DateTime.UtcNow,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };
    }

    public void RegistrarRecepcion() => FechaRecepcion = DateTime.UtcNow;
    public void RegistrarEnvio() => FechaEnvio = DateTime.UtcNow;
    public void Expirar() => FechaExpiracion = DateTime.UtcNow;
    public void SetTema(string? tema) => Tema = tema;
    public void SetClasificacion(string? categoria, string? subCategoria, string? clasificacion)
    {
        Categoria = categoria;
        SubCategoria = subCategoria;
        Clasificacion = clasificacion;
    }

    public void SetOrigen(Guid? departamentoOriginadorId, Guid? responsableId, string? formaEnvio)
    {
        DepartamentoOriginadorId = departamentoOriginadorId;
        ResponsableId = responsableId;
        FormaEnvio = formaEnvio;
    }

    public void Recibir()
    {
        if (Estado != EstadoDocumento.Pendiente)
            throw new InvalidOperationException("Solo se pueden recibir documentos en estado Pendiente.");
        Estado = EstadoDocumento.Recibido;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void IniciarProceso()
    {
        if (Estado != EstadoDocumento.Recibido)
            throw new InvalidOperationException("Solo se puede iniciar proceso en documentos Recibidos.");
        Estado = EstadoDocumento.EnProceso;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Derivar(Guid destinatarioId, Guid? departamentoId = null)
    {
        if (Estado != EstadoDocumento.Pendiente && Estado != EstadoDocumento.Recibido)
            throw new InvalidOperationException("No se puede derivar un documento en este estado.");
        DestinatarioId = destinatarioId;
        DepartamentoDestinoId = departamentoId;
        Estado = EstadoDocumento.Pendiente;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Firmar()
    {
        if (Estado != EstadoDocumento.Recibido && Estado != EstadoDocumento.EnProceso)
            throw new InvalidOperationException("Solo se pueden firmar documentos en estado Recibido o EnProceso.");
        Estado = EstadoDocumento.Firmado;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Despachar()
    {
        if (Estado != EstadoDocumento.Firmado)
            throw new InvalidOperationException("Solo se pueden despachar documentos en estado Firmado.");
        Estado = EstadoDocumento.Despachado;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Reenviar(Guid destinatarioId, Guid? departamentoId = null)
    {
        if (Estado != EstadoDocumento.Recibido && Estado != EstadoDocumento.EnProceso)
            throw new InvalidOperationException("Solo se pueden reenviar documentos en estado Recibido o EnProceso.");
        DestinatarioId = destinatarioId;
        DepartamentoDestinoId = departamentoId;
        Estado = EstadoDocumento.Pendiente;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Archivar()
    {
        Estado = EstadoDocumento.Archivado;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Anular()
    {
        if (Estado == EstadoDocumento.Firmado || Estado == EstadoDocumento.Despachado ||
            Estado == EstadoDocumento.Cerrado || Estado == EstadoDocumento.Archivado)
            throw new InvalidOperationException("No se puede anular un documento en estado Firmado, Despachado, Cerrado o Archivado.");
        Estado = EstadoDocumento.Anulado;
        ActualizadoEn = DateTime.UtcNow;
    }

    public void ToggleDestacado()
    {
        Destacado = !Destacado;
        ActualizadoEn = DateTime.UtcNow;
    }
}
