namespace DocFlow.Domain.Entities;

public class SeCorfor
{
    public string CorrTip { get; private set; } = string.Empty;
    public int CorrNro { get; private set; }
    public string CorrDes { get; private set; } = string.Empty;
    public DateTime CorrFch { get; private set; }

    private SeCorfor() { }

    public SeCorfor(string corrTip, int corrNro, string corrDes, DateTime corrFch)
    {
        if (string.IsNullOrWhiteSpace(corrTip))
            throw new ArgumentException("El tipo de correlativo es obligatorio.", nameof(corrTip));

        if (string.IsNullOrWhiteSpace(corrDes))
            throw new ArgumentException("La descripción del correlativo es obligatoria.", nameof(corrDes));

        CorrTip = corrTip.Trim();
        CorrNro = corrNro;
        CorrDes = corrDes.Trim();
        CorrFch = corrFch;
    }

    public void Actualizar(int corrNro, string corrDes, DateTime corrFch)
    {
        if (string.IsNullOrWhiteSpace(corrDes))
            throw new ArgumentException("La descripción del correlativo es obligatoria.", nameof(corrDes));

        CorrNro = corrNro;
        CorrDes = corrDes.Trim();
        CorrFch = corrFch;
    }
}
