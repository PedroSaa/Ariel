namespace DocFlow.Domain.Entities;

public class SeFordoc
{
    public short TipoCod { get; private set; }
    public short TipoRec { get; private set; }
    public short TipoInt { get; private set; }
    public string TipoDesc { get; private set; } = string.Empty;
    public int CorrN { get; private set; }
    public DateTime CorrFecha { get; private set; }
    public int? TipoEnv { get; private set; }
    public short SeFordocVistaI { get; private set; }
    public short SeFordocVistaE { get; private set; }
    public short SeFordocVistaR { get; private set; }
    public string? SeFordocFormatoNum { get; private set; }

    private SeFordoc() { }

    public SeFordoc(
        short tipoCod,
        short tipoRec,
        short tipoInt,
        string tipoDesc,
        int corrN,
        DateTime corrFecha,
        int? tipoEnv = null,
        short seFordocVistaI = 0,
        short seFordocVistaE = 0,
        short seFordocVistaR = 0,
        string? seFordocFormatoNum = null)
    {
        if (tipoCod <= 0)
            throw new ArgumentOutOfRangeException(nameof(tipoCod), "El código de formato de documento es obligatorio.");

        if (tipoRec < 0)
            throw new ArgumentOutOfRangeException(nameof(tipoRec), "El tipo de recepción no puede ser negativo.");

        if (tipoInt < 0)
            throw new ArgumentOutOfRangeException(nameof(tipoInt), "El tipo interno no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(tipoDesc))
            throw new ArgumentException("La descripción del formato es obligatoria.", nameof(tipoDesc));

        TipoCod = tipoCod;
        TipoRec = tipoRec;
        TipoInt = tipoInt;
        TipoDesc = tipoDesc.Trim();
        CorrN = corrN;
        CorrFecha = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
        TipoEnv = tipoEnv;
        SeFordocVistaI = seFordocVistaI;
        SeFordocVistaE = seFordocVistaE;
        SeFordocVistaR = seFordocVistaR;
        SeFordocFormatoNum = TrimToNull(seFordocFormatoNum);
    }

    public void Actualizar(
        short tipoRec,
        short tipoInt,
        string tipoDesc,
        int corrN,
        DateTime corrFecha,
        int? tipoEnv = null,
        short seFordocVistaI = 0,
        short seFordocVistaE = 0,
        short seFordocVistaR = 0,
        string? seFordocFormatoNum = null)
    {
        if (tipoRec < 0)
            throw new ArgumentOutOfRangeException(nameof(tipoRec), "El tipo de recepción no puede ser negativo.");

        if (tipoInt < 0)
            throw new ArgumentOutOfRangeException(nameof(tipoInt), "El tipo interno no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(tipoDesc))
            throw new ArgumentException("La descripción del formato es obligatoria.", nameof(tipoDesc));

        TipoRec = tipoRec;
        TipoInt = tipoInt;
        TipoDesc = tipoDesc.Trim();
        CorrN = corrN;
        CorrFecha = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
        TipoEnv = tipoEnv;
        SeFordocVistaI = seFordocVistaI;
        SeFordocVistaE = seFordocVistaE;
        SeFordocVistaR = seFordocVistaR;
        SeFordocFormatoNum = TrimToNull(seFordocFormatoNum);
    }

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
