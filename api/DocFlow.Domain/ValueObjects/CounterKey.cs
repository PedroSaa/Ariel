namespace DocFlow.Domain.ValueObjects;

/// <summary>
/// Value object representing the composite key dimensions for a <see cref="Entities.NumeracionesDocumento.ContadorNumeracion"/>.
/// Nulls are canonicalized to sentinel defaults (empty string for strings, 0 for int).
/// </summary>
public class CounterKey : IEquatable<CounterKey>
{
    public string CodigoContador { get; }
    public string OrgDepCod { get; }
    public string NivelCod { get; }
    public int TipoCod { get; }
    public string DfTipo { get; }

    public CounterKey(
        string codigoContador,
        string orgDepCod,
        string? nivelCod = null,
        int? tipoCod = null,
        string? dfTipo = null)
    {
        CodigoContador = codigoContador?.Trim() ?? string.Empty;
        OrgDepCod = orgDepCod?.Trim() ?? string.Empty;
        NivelCod = nivelCod?.Trim() ?? string.Empty;
        TipoCod = tipoCod ?? 0;
        DfTipo = dfTipo?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Returns a new CounterKey with all nulls replaced by sentinel defaults.
    /// Already canonicalized in the constructor, but this method is provided for explicit use.
    /// </summary>
    public CounterKey Canonicalize() => this;

    public override bool Equals(object? obj) => Equals(obj as CounterKey);

    public bool Equals(CounterKey? other)
    {
        if (other is null) return false;
        return CodigoContador == other.CodigoContador
            && OrgDepCod == other.OrgDepCod
            && NivelCod == other.NivelCod
            && TipoCod == other.TipoCod
            && DfTipo == other.DfTipo;
    }

    public override int GetHashCode() =>
        HashCode.Combine(CodigoContador, OrgDepCod, NivelCod, TipoCod, DfTipo);

    public static bool operator ==(CounterKey? left, CounterKey? right)
        => Equals(left, right);

    public static bool operator !=(CounterKey? left, CounterKey? right)
        => !Equals(left, right);

    public override string ToString() =>
        $"{CodigoContador}/{OrgDepCod}/{NivelCod}/{TipoCod}/{DfTipo}";
}
