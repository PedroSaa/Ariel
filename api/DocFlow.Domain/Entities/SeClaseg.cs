namespace DocFlow.Domain.Entities;

public class SeClaseg
{
    public short DFClasif { get; private set; }
    public string DFNCLASIF { get; private set; } = string.Empty;
    public string DFDClasif { get; private set; } = string.Empty;

    private SeClaseg() { }

    public SeClaseg(short dfClasif, string dfNClasif, string dfDClasif)
    {
        if (dfClasif <= 0)
            throw new ArgumentOutOfRangeException(nameof(dfClasif), "El código de clasificación es obligatorio.");

        if (string.IsNullOrWhiteSpace(dfNClasif))
            throw new ArgumentException("El nombre de la clasificación es obligatorio.", nameof(dfNClasif));

        if (string.IsNullOrWhiteSpace(dfDClasif))
            throw new ArgumentException("La descripción de la clasificación es obligatoria.", nameof(dfDClasif));

        DFClasif = dfClasif;
        DFNCLASIF = dfNClasif.Trim();
        DFDClasif = dfDClasif.Trim();
    }

    public void Actualizar(string dfNClasif, string dfDClasif)
    {
        if (string.IsNullOrWhiteSpace(dfNClasif))
            throw new ArgumentException("El nombre de la clasificación es obligatorio.", nameof(dfNClasif));

        if (string.IsNullOrWhiteSpace(dfDClasif))
            throw new ArgumentException("La descripción de la clasificación es obligatoria.", nameof(dfDClasif));

        DFNCLASIF = dfNClasif.Trim();
        DFDClasif = dfDClasif.Trim();
    }
}
