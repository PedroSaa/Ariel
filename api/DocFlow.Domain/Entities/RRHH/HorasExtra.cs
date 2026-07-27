using DocFlow.Domain.Enums.RRHH;

namespace DocFlow.Domain.Entities.RRHH;

public class HorasExtra
{
    private readonly List<HorasExtraHistorialEntry> _historial = [];

    public Guid Id { get; private set; }
    public Guid FuncionarioId { get; private set; }
    public DateOnly Fecha { get; private set; }
    public TimeOnly HoraInicio { get; private set; }
    public TimeOnly HoraFin { get; private set; }
    public decimal CantidadHoras { get; private set; }
    public string Motivo { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public EstadoSolicitudRrhh Estado { get; private set; }
    public string? MotivoRechazo { get; private set; }
    public Guid? AprobadoPor { get; private set; }
    public DateTime? AprobadoEn { get; private set; }
    public Guid? RechazadoPor { get; private set; }
    public DateTime? RechazadoEn { get; private set; }
    public Guid CreadoPor { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public IReadOnlyCollection<HorasExtraHistorialEntry> Historial => _historial.AsReadOnly();

    private HorasExtra() { }

    public static HorasExtra Crear(
        Guid id,
        Guid funcionarioId,
        DateOnly fecha,
        TimeOnly horaInicio,
        TimeOnly horaFin,
        string motivo,
        Guid creadoPor,
        string? descripcion = null,
        DateTime? referenciaTemporal = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador del registro de horas extras es obligatorio.", nameof(id));

        if (funcionarioId == Guid.Empty)
            throw new ArgumentException("El funcionario es obligatorio.", nameof(funcionarioId));

        if (fecha == default)
            throw new ArgumentException("La fecha es obligatoria.", nameof(fecha));

        if (horaFin <= horaInicio)
            throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.", nameof(horaFin));

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("El motivo es obligatorio.", nameof(motivo));

        EnsureUsuarioValido(creadoPor, nameof(creadoPor));

        var cantidadHoras = (decimal)(horaFin - horaInicio).TotalHours;
        if (cantidadHoras <= 0)
            throw new ArgumentException("La cantidad de horas debe ser mayor a cero.", nameof(horaFin));

        var now = referenciaTemporal ?? DateTime.UtcNow;
        var horasExtra = new HorasExtra
        {
            Id = id,
            FuncionarioId = funcionarioId,
            Fecha = fecha,
            HoraInicio = horaInicio,
            HoraFin = horaFin,
            CantidadHoras = cantidadHoras,
            Motivo = motivo.Trim(),
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim(),
            Estado = EstadoSolicitudRrhh.Borrador,
            CreadoPor = creadoPor,
            CreadoEn = now,
            ActualizadoEn = now,
        };

        horasExtra.RegistrarHistorial("Crear", null, EstadoSolicitudRrhh.Borrador, creadoPor, "Registro de horas extras creado como borrador.");
        return horasExtra;
    }

    public void Enviar(Guid usuarioId)
    {
        EnsureUsuarioValido(usuarioId, nameof(usuarioId));
        EnsureEstadoActual(EstadoSolicitudRrhh.Borrador, "enviar");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Pendiente;
        ActualizadoEn = DateTime.UtcNow;

        RegistrarHistorial("Enviar", estadoAnterior, Estado, usuarioId, "Registro enviado a revisión.");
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

        RegistrarHistorial("Aprobar", estadoAnterior, Estado, usuarioId, "Registro de horas extras aprobado.");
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
            throw new InvalidOperationException($"No se puede cancelar un registro en estado {Estado}.");

        var estadoAnterior = Estado;
        Estado = EstadoSolicitudRrhh.Cancelado;
        ActualizadoEn = DateTime.UtcNow;

        RegistrarHistorial("Cancelar", estadoAnterior, Estado, usuarioId, "Registro cancelado.");
    }

    private void EnsureEstadoActual(EstadoSolicitudRrhh esperado, string accion)
    {
        if (Estado != esperado)
            throw new InvalidOperationException($"No se puede {accion} un registro en estado {Estado}. Se esperaba {esperado}.");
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
        _historial.Add(new HorasExtraHistorialEntry(
            Guid.NewGuid(),
            accion,
            estadoAnterior,
            estadoNuevo,
            usuarioId,
            DateTime.UtcNow,
            detalle));
    }
}

public sealed record HorasExtraHistorialEntry(
    Guid Id,
    string Accion,
    EstadoSolicitudRrhh? EstadoAnterior,
    EstadoSolicitudRrhh EstadoNuevo,
    Guid UsuarioId,
    DateTime OcurridoEn,
    string? Detalle);