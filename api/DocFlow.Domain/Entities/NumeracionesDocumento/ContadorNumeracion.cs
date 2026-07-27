namespace DocFlow.Domain.Entities.NumeracionesDocumento;

public class ContadorNumeracion
{
    public Guid Id { get; private set; }
    public string CodigoContador { get; private set; } = string.Empty;
    public string OrgDepCod { get; private set; } = string.Empty;
    public string NivelCod { get; private set; } = string.Empty;
    public int TipoCod { get; private set; } = 0;
    public string DfTipo { get; private set; } = string.Empty;
    public string Periodicidad { get; private set; } = "CONTINUO";
    public string PeriodoRef { get; private set; } = string.Empty;
    public long UltimoValor { get; private set; }
    public bool Activo { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public string CreatedBy { get; private set; } = string.Empty;
    public string UpdatedBy { get; private set; } = string.Empty;

    private ContadorNumeracion() { }

    public ContadorNumeracion(
        Guid id,
        string codigoContador,
        string orgDepCod,
        string nivelCod,
        int tipoCod,
        string dfTipo,
        string periodicidad,
        string periodoRef,
        long ultimoValor,
        string createdBy = "")
    {
        if (string.IsNullOrWhiteSpace(codigoContador))
            throw new ArgumentException("El código de contador es obligatorio.", nameof(codigoContador));
        if (string.IsNullOrWhiteSpace(orgDepCod))
            throw new ArgumentException("El código de organización es obligatorio.", nameof(orgDepCod));
        if (periodicidad is not ("CONTINUO" or "ANUAL" or "MENSUAL"))
            throw new ArgumentException("Periodicidad debe ser CONTINUO, ANUAL o MENSUAL.", nameof(periodicidad));
        if (ultimoValor < 0)
            throw new ArgumentOutOfRangeException(nameof(ultimoValor), "El valor no puede ser negativo.");

        Id = id;
        CodigoContador = codigoContador.Trim();
        OrgDepCod = orgDepCod.Trim();
        NivelCod = nivelCod.Trim();
        TipoCod = tipoCod;
        DfTipo = dfTipo.Trim();
        Periodicidad = periodicidad;
        PeriodoRef = periodoRef.Trim();
        UltimoValor = ultimoValor;
        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
        CreatedBy = createdBy?.Trim() ?? string.Empty;
        UpdatedBy = createdBy?.Trim() ?? string.Empty;
    }

    public long ObtenerSiguienteValor()
    {
        UltimoValor++;
        UpdatedAt = DateTime.UtcNow;
        return UltimoValor;
    }

    public void EstablecerValor(long valor)
    {
        if (valor < 0)
            throw new ArgumentOutOfRangeException(nameof(valor), "El valor no puede ser negativo.");
        UltimoValor = valor;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Desactivar()
    {
        Activo = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activar()
    {
        Activo = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public string CalcularPeriodoRef()
    {
        var now = DateTime.UtcNow;
        return Periodicidad switch
        {
            "ANUAL" => now.Year.ToString(),
            "MENSUAL" => $"{now.Year}-{now.Month:D2}",
            _ => string.Empty // CONTINUO
        };
    }

    public bool DebeReiniciar(string periodoRefActual)
    {
        return Periodicidad != "CONTINUO" && PeriodoRef != periodoRefActual;
    }
}
