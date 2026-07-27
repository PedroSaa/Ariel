namespace DocFlow.Domain.Entities;

public class RespaldoConfig
{
    private const string DefaultOutputPath = "./Respaldos";

    public Guid Id { get; private set; }
    public int IntervaloMinutos { get; private set; }
    public bool Habilitado { get; private set; }
    public int MaxBackupCount { get; private set; }
    public int RetentionDays { get; private set; }
    public string OutputPath { get; private set; } = DefaultOutputPath;
    public int TimeoutMinutos { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    private RespaldoConfig() { }

    public static RespaldoConfig Crear(
        Guid id,
        int intervalo,
        bool habilitado,
        int maxBackupCount,
        int retentionDays,
        string outputPath,
        int timeoutMinutos)
    {
        return new RespaldoConfig
        {
            Id = id,
            IntervaloMinutos = intervalo,
            Habilitado = habilitado,
            MaxBackupCount = maxBackupCount,
            RetentionDays = retentionDays,
            OutputPath = string.IsNullOrWhiteSpace(outputPath) ? DefaultOutputPath : outputPath,
            TimeoutMinutos = timeoutMinutos,
            ActualizadoEn = DateTime.UtcNow
        };
    }

    public void Actualizar(
        int intervalo,
        bool habilitado,
        int maxBackupCount,
        int retentionDays,
        string outputPath,
        int timeoutMinutos)
    {
        IntervaloMinutos = intervalo;
        Habilitado = habilitado;
        MaxBackupCount = maxBackupCount;
        RetentionDays = retentionDays;
        OutputPath = string.IsNullOrWhiteSpace(outputPath) ? DefaultOutputPath : outputPath;
        TimeoutMinutos = timeoutMinutos;
        ActualizadoEn = DateTime.UtcNow;
    }
}
