namespace DocFlow.Domain.Entities;

public class SeForpla
{
    public string CodForm { get; private set; } = string.Empty;
    public string Usucod { get; private set; } = string.Empty;
    public short? TipoCod { get; private set; }
    public string NomForm { get; private set; } = string.Empty;
    public byte[] BlobForm { get; private set; } = [];
    public string SisForm { get; private set; } = string.Empty;
    public string? ObsForm { get; private set; }
    public string ExtForm { get; private set; } = string.Empty;
    public double? Alto { get; private set; }
    public double? Ancho { get; private set; }

    private SeForpla() { }

    public SeForpla(
        string codForm,
        string usucod,
        short? tipoCod,
        string nomForm,
        byte[] blobForm,
        string sisForm,
        string? obsForm,
        string extForm,
        double? alto = null,
        double? ancho = null)
    {
        if (string.IsNullOrWhiteSpace(codForm))
            throw new ArgumentException("El código de plantilla es obligatorio.", nameof(codForm));

        if (string.IsNullOrWhiteSpace(usucod))
            throw new ArgumentException("El usuario es obligatorio.", nameof(usucod));

        if (tipoCod.HasValue && tipoCod <= 0)
            throw new ArgumentOutOfRangeException(nameof(tipoCod), "El tipo de documento debe ser mayor que cero cuando se especifica.");

        if (string.IsNullOrWhiteSpace(nomForm))
            throw new ArgumentException("El nombre de la plantilla es obligatorio.", nameof(nomForm));

        if (blobForm is null || blobForm.Length == 0)
            throw new ArgumentException("El contenido de la plantilla es obligatorio.", nameof(blobForm));

        if (string.IsNullOrWhiteSpace(sisForm))
            throw new ArgumentException("El sistema es obligatorio.", nameof(sisForm));

        if (string.IsNullOrWhiteSpace(extForm))
            throw new ArgumentException("La extensión es obligatoria.", nameof(extForm));

        CodForm = codForm.Trim();
        Usucod = usucod.Trim();
        TipoCod = tipoCod;
        NomForm = nomForm.Trim();
        BlobForm = blobForm;
        SisForm = sisForm.Trim();
        ObsForm = TrimToNull(obsForm);
        ExtForm = extForm.Trim();
        Alto = alto;
        Ancho = ancho;
    }

    public void Actualizar(
        short? tipoCod,
        string nomForm,
        byte[] blobForm,
        string sisForm,
        string? obsForm,
        string extForm,
        double? alto = null,
        double? ancho = null)
    {
        if (tipoCod.HasValue && tipoCod <= 0)
            throw new ArgumentOutOfRangeException(nameof(tipoCod), "El tipo de documento debe ser mayor que cero cuando se especifica.");

        if (string.IsNullOrWhiteSpace(nomForm))
            throw new ArgumentException("El nombre de la plantilla es obligatorio.", nameof(nomForm));

        if (blobForm is null || blobForm.Length == 0)
            throw new ArgumentException("El contenido de la plantilla es obligatorio.", nameof(blobForm));

        if (string.IsNullOrWhiteSpace(sisForm))
            throw new ArgumentException("El sistema es obligatorio.", nameof(sisForm));

        if (string.IsNullOrWhiteSpace(extForm))
            throw new ArgumentException("La extensión es obligatoria.", nameof(extForm));

        TipoCod = tipoCod;
        NomForm = nomForm.Trim();
        BlobForm = blobForm;
        SisForm = sisForm.Trim();
        ObsForm = TrimToNull(obsForm);
        ExtForm = extForm.Trim();
        Alto = alto;
        Ancho = ancho;
    }

    private static string? TrimToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
