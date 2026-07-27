namespace DocFlow.Domain.Entities;

public class Serem
{
    public string RemCod { get; private set; } = string.Empty;
    public short? RemRutValid { get; private set; }
    public string? RemSector { get; private set; }
    public string RemNomb { get; private set; } = string.Empty;
    public string? RemComuna { get; private set; }
    public int? RemNro { get; private set; }
    public string? RemEmail { get; private set; }
    public string? RemFax { get; private set; }
    public string? RemRut { get; private set; }
    public string? RemDirec { get; private set; }
    public string? RemTelef { get; private set; }
    public string RemTipo { get; private set; } = string.Empty;
    public string? RemZip { get; private set; }
    public string? RemRegion { get; private set; }
    public string? RemBlock { get; private set; }
    public string? RemCalle { get; private set; }
    public decimal? RemCodDocDigital { get; private set; }

    public SeremTipo Tipo { get; private set; } = null!;

    private Serem() { }

    public Serem(
        string remCod,
        string remTipo,
        string remNomb,
        short? remRutValid = null,
        string? remSector = null,
        string? remComuna = null,
        int? remNro = null,
        string? remEmail = null,
        string? remFax = null,
        string? remRut = null,
        string? remDirec = null,
        string? remTelef = null,
        string? remZip = null,
        string? remRegion = null,
        string? remBlock = null,
        string? remCalle = null,
        decimal? remCodDocDigital = null)
    {
        if (string.IsNullOrWhiteSpace(remCod))
            throw new ArgumentException("El código de remitente es obligatorio.", nameof(remCod));

        if (string.IsNullOrWhiteSpace(remTipo))
            throw new ArgumentException("El tipo de remitente es obligatorio.", nameof(remTipo));

        if (string.IsNullOrWhiteSpace(remNomb))
            throw new ArgumentException("El nombre del remitente es obligatorio.", nameof(remNomb));

        RemCod = remCod.Trim();
        RemTipo = remTipo.Trim();
        RemNomb = remNomb.Trim();
        RemRutValid = remRutValid;
        RemSector = TrimToNull(remSector);
        RemComuna = TrimToNull(remComuna);
        RemNro = remNro;
        RemEmail = TrimToNull(remEmail);
        RemFax = TrimToNull(remFax);
        RemRut = TrimToNull(remRut);
        RemDirec = TrimToNull(remDirec);
        RemTelef = TrimToNull(remTelef);
        RemZip = TrimToNull(remZip);
        RemRegion = TrimToNull(remRegion);
        RemBlock = TrimToNull(remBlock);
        RemCalle = TrimToNull(remCalle);
        RemCodDocDigital = remCodDocDigital;
    }

    public void Actualizar(
        string remTipo,
        string remNomb,
        short? remRutValid = null,
        string? remSector = null,
        string? remComuna = null,
        int? remNro = null,
        string? remEmail = null,
        string? remFax = null,
        string? remRut = null,
        string? remDirec = null,
        string? remTelef = null,
        string? remZip = null,
        string? remRegion = null,
        string? remBlock = null,
        string? remCalle = null,
        decimal? remCodDocDigital = null)
    {
        if (string.IsNullOrWhiteSpace(remTipo))
            throw new ArgumentException("El tipo de remitente es obligatorio.", nameof(remTipo));

        if (string.IsNullOrWhiteSpace(remNomb))
            throw new ArgumentException("El nombre del remitente es obligatorio.", nameof(remNomb));

        RemTipo = remTipo.Trim();
        RemNomb = remNomb.Trim();
        RemRutValid = remRutValid;
        RemSector = TrimToNull(remSector);
        RemComuna = TrimToNull(remComuna);
        RemNro = remNro;
        RemEmail = TrimToNull(remEmail);
        RemFax = TrimToNull(remFax);
        RemRut = TrimToNull(remRut);
        RemDirec = TrimToNull(remDirec);
        RemTelef = TrimToNull(remTelef);
        RemZip = TrimToNull(remZip);
        RemRegion = TrimToNull(remRegion);
        RemBlock = TrimToNull(remBlock);
        RemCalle = TrimToNull(remCalle);
        RemCodDocDigital = remCodDocDigital;
    }

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
