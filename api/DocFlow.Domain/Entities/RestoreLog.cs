using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Entities;

public class RestoreLog
{
    public Guid Id { get; private set; }
    public Guid RespaldoId { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public DateTime? FechaFin { get; private set; }
    public EstadoRestore Estado { get; private set; }
    public string? MensajeError { get; private set; }

    private RestoreLog() { }

    public static RestoreLog Crear(Guid respaldoId)
    {
        return new RestoreLog
        {
            Id = Guid.NewGuid(),
            RespaldoId = respaldoId,
            FechaInicio = DateTime.UtcNow,
            Estado = EstadoRestore.Pendiente
        };
    }

    public void MarcarEnProceso()
    {
        Estado = EstadoRestore.EnProceso;
    }

    public void Completar()
    {
        Estado = EstadoRestore.Completado;
        FechaFin = DateTime.UtcNow;
    }

    public void Fallar(string? mensajeError)
    {
        Estado = EstadoRestore.Fallido;
        MensajeError = mensajeError;
        FechaFin = DateTime.UtcNow;
    }
}
