using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Entities.RRHH;

public class Permiso
{
    private readonly List<PermisoHistorialEntry> _historial = [];

    public Guid Id { get; private set; }
    public Guid SolicitanteId { get; private set; }
    public TipoPermiso Tipo { get; private set; }
    public string Motivo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public DateOnly FechaInicio { get; private set; }
    public DateOnly FechaFin { get; private set; }
    public bool EsJornadaCompleta { get; private set; }
    public TimeOnly? HoraInicio { get; private set; }
    public TimeOnly? HoraFin { get; private set; }
    public EstadoSolicitudRrhh Estado { get; private set; }
    public string? MotivoRechazo { get; private set; }
    public Guid? AprobadoPor { get; private set; }
    public DateTime? AprobadoEn { get; private set; }
    public Guid? RechazadoPor { get; private set; }
    public DateTime? RechazadoEn { get; private set; }
    public Guid CreadoPor { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public IReadOnlyCollection<PermisoHistorialEntry> Historial => _historial.AsReadOnly();

    private Permiso() { }

    public static Permiso Crear(
        Guid id,
        Guid solicitanteId,
        TipoPermiso tipo,
        string motivo,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid creadoPor,
        bool esJornadaCompleta = true,
        TimeOnly? horaInicio = null,
        TimeOnly? horaFin = null,
        string? descripcion = null,
        DateTime? referenciaTemporal = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador del permiso es obligatorio.", nameof(id));

        if (solicitanteId == Guid.Empty)
            throw new ArgumentException("El solicitante es obligatorio.", nameof(solicitanteId));

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo del permiso es obligatorio.", nameof(motivo));

        if (fechaFin < fechaInicio)
            throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.", nameof(fechaFin));

        EnsureUsuarioValido(creadoPor, nameof(creadoPor));

        if (!esJornadaCompleta && (!horaInicio.HasValue || !horaFin.HasValue))
            throw new ArgumentException("Los permisos parciales deben especificar hora de inicio y fin.", nameof(horaInicio));

        var now = referenciaTemporal ?? DateTime.UtcNow;
        var permiso = new Permiso
        {
            Id = id,
            SolicitanteId = solicitanteId,
            Tipo = tipo,
            Motivo = motivo.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim(),
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            EsJornadaCompleta = esJornadaCompleta,
            HoraInicio = horaInicio,
            HoraFin = horaFin,
            Estado = EstadoSolicitudRrhh.Borrador,
            CreadoPor = creadoPor,
            CreadoEn = now,
            ActualizadoEn = now,
        };

        permiso.RegistrarHistorial("Crear", null, EstadoSolicitudRrhh.Borrador, creadoPor, "Permiso creado como borrador.");
        return permiso;
    }

    public void Enviar(Guid usuarioId)
    {
        EnsureUsuarioValido(usuarioId, nameof(usuarioId));
        EnsureEstadoActual(EstadoSolicitudRrhh.Borrador, "enviar");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Pendiente;
        ActualizadoEn = DateTime.UtcNow;

        RegistrarHistorial("Enviar", estadoAnterior, Estado, usuarioId, "Permiso enviado a revisión.");
    }

    public void Aprobar(Guid usuarioId)
    {
        EnsureUsuarioValido(usuarioId, nameof(usuarioId));
        EnsureEstadoActual(EstadoSolicitudRrhh.Pendiente, "aprobar");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Aprobado;
        AprobadoPor = usuarioId;
        AprobadoEn = DateTime.UtcNow;
        ActualizadoEn = AprobadoEn.Value;

        RegistrarHistorial("Aprobar", estadoAnterior, Estado, usuarioId, "Permiso aprobado.");
    }

    public void Rechazar(Guid usuarioId, string motivoRechazo)
    {
        EnsureUsuarioValido(usuarioId, nameof(usuarioId));

        if (string.IsNullOrWhiteSpace(motivoRechazo))
            throw new ArgumentException("El motivo de rechazo es obligatorio.", nameof(motivoRechazo));

        EnsureEstadoActual(EstadoSolicitudRrhh.Pendiente, "rechazar");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Rechazado;
        MotivoRechazo = motivoRechazo.Trim();
        RechazadoPor = usuarioId;
        RechazadoEn = DateTime.UtcNow;
        ActualizadoEn = RechazadoEn.Value;

        RegistrarHistorial("Rechazar", estadoAnterior, Estado, usuarioId, MotivoRechazo);
    }

    public void Cancelar(Guid usuarioId)
    {
        EnsureUsuarioValido(usuarioId, nameof(usuarioId));

        if (Estado != EstadoSolicitudRrhh.Borrador && Estado != EstadoSolicitudRrhh.Pendiente)
            throw new InvalidOperationException($"No se puede cancelar un permiso en estado {Estado}.");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Cancelado;
        ActualizadoEn = DateTime.UtcNow;

        RegistrarHistorial("Cancelar", estadoAnterior, Estado, usuarioId, "Permiso cancelado.");
    }

    private void EnsureEstadoActual(EstadoSolicitudRrhh esperado, string accion)
    {
        if (Estado != esperado)
            throw new InvalidOperationException($"No se puede {accion} un permiso en estado {Estado}. Se esperaba {esperado}.");
    }

    private static void EnsureUsuarioValido(Guid usuarioId, string paramName)
    {
        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El usuario responsable es obligatorio.", paramName);
    }

    private void RegistrarHistorial(
        string accion,
        EstadoSolicitudRrhh? estadoAnterior,
        EstadoSolicitudRrhh estadoNuevo,
        Guid usuarioId,
        string? detalle)
    {
        _historial.Add(new PermisoHistorialEntry(
            Guid.NewGuid(),
            accion,
            estadoAnterior,
            estadoNuevo,
            usuarioId,
            DateTime.UtcNow,
            detalle));
    }
}

public sealed record PermisoHistorialEntry(
    Guid Id,
    string Accion,
    EstadoSolicitudRrhh? EstadoAnterior,
    EstadoSolicitudRrhh EstadoNuevo,
    Guid UsuarioId,
    DateTime OcurridoEn,
    string? Detalle);