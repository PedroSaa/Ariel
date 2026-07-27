namespace DocFlow.Domain.Entities;

public class SeTiptar
{
    public string DFTACCION { get; private set; } = string.Empty;
    public string? DFTACOBSV { get; private set; }
    public string? DFTACDESC { get; private set; }

    private SeTiptar() { }

    public SeTiptar(string dftaccion, string? dftacobsv = null, string? dftacdesc = null)
    {
        if (string.IsNullOrWhiteSpace(dftaccion))
            throw new ArgumentException("La acción de tarea es obligatoria.", nameof(dftaccion));

        DFTACCION = dftaccion.Trim();
        DFTACOBSV = TrimToNull(dftacobsv);
        DFTACDESC = TrimToNull(dftacdesc);
    }

    public void Actualizar(string? dftacobsv = null, string? dftacdesc = null)
    {
        DFTACOBSV = TrimToNull(dftacobsv);
        DFTACDESC = TrimToNull(dftacdesc);
    }

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
