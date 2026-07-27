using System.Text.RegularExpressions;

namespace DocFlow.Domain.ValueObjects;

public class CodigoSeguimientoOirs
{
    public int Anio { get; private set; }
    public int Secuencia { get; private set; }

    private CodigoSeguimientoOirs() { }

    public CodigoSeguimientoOirs(int anio, int secuencia)
    {
        Anio = anio;
        Secuencia = secuencia;
    }

    /// <summary>Canonical public representation, e.g. "OIRS-2026-0042".</summary>
    public string Formatear() => $"OIRS-{Anio}-{Secuencia:D4}";

    public override string ToString() => Formatear();

    /// <summary>Parses the canonical "OIRS-YYYY-NNNN" format. Accepts any case.</summary>
    public static bool TryParse(string? value, out CodigoSeguimientoOirs? codigo)
    {
        codigo = null;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var match = Regex.Match(
            value.Trim(),
            @"^OIRS-(?<anio>\d{4})-(?<secuencia>\d+)$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        if (!match.Success)
            return false;

        codigo = new CodigoSeguimientoOirs(
            int.Parse(match.Groups["anio"].Value),
            int.Parse(match.Groups["secuencia"].Value));
        return true;
    }
}
