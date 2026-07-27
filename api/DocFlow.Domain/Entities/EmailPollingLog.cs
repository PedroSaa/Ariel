namespace DocFlow.Domain.Entities;

public class EmailPollingLog
{
    public Guid Id { get; private set; }
    public Guid CuentaId { get; private set; }
    public DateTime IniciadoEn { get; private set; }
    public DateTime? FinalizadoEn { get; private set; }
    public int Recibidos { get; private set; }
    public int Procesados { get; private set; }
    public int Errores { get; private set; }
    public string? ErrorMensaje { get; private set; }

    public EmailCuenta? Cuenta { get; private set; }

    private EmailPollingLog() { }

    public static EmailPollingLog Iniciar(Guid id, Guid cuentaId)
    {
        if (cuentaId == Guid.Empty)
            throw new ArgumentException("La cuenta del polling email es obligatoria.", nameof(cuentaId));

        return new EmailPollingLog
        {
            Id = id,
            CuentaId = cuentaId,
            IniciadoEn = DateTime.UtcNow,
        };
    }

    public void Completar(int recibidos, int procesados, int errores, string? errorMensaje = null)
    {
        if (recibidos < 0 || procesados < 0 || errores < 0)
            throw new ArgumentOutOfRangeException(nameof(recibidos), "Los contadores de polling no pueden ser negativos.");

        if (FinalizadoEn is not null)
            throw new InvalidOperationException("El polling email ya fue finalizado.");

        Recibidos = recibidos;
        Procesados = procesados;
        Errores = errores;
        ErrorMensaje = errorMensaje;
        FinalizadoEn = DateTime.UtcNow;
    }
}
