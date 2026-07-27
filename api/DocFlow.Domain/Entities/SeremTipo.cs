namespace DocFlow.Domain.Entities;

public class SeremTipo
{
    public string RemTipo { get; private set; } = string.Empty;
    public string RemDesc { get; private set; } = string.Empty;

    public ICollection<Serem> Serems { get; private set; } = [];

    private SeremTipo() { }

    public SeremTipo(string remTipo, string remDesc)
    {
        if (string.IsNullOrWhiteSpace(remTipo))
            throw new ArgumentException("El tipo de remitente es obligatorio.", nameof(remTipo));

        if (string.IsNullOrWhiteSpace(remDesc))
            throw new ArgumentException("La descripción del tipo de remitente es obligatoria.", nameof(remDesc));

        RemTipo = remTipo.Trim();
        RemDesc = remDesc.Trim();
    }

    public void Actualizar(string remDesc)
    {
        if (string.IsNullOrWhiteSpace(remDesc))
            throw new ArgumentException("La descripción del tipo de remitente es obligatoria.", nameof(remDesc));

        RemDesc = remDesc.Trim();
    }
}
