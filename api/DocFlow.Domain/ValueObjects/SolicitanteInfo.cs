namespace DocFlow.Domain.ValueObjects;

public class SolicitanteInfo
{
    public string Nombre { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? Telefono { get; private set; }

    private SolicitanteInfo() { }

    public SolicitanteInfo(string nombre, string? email = null, string? telefono = null)
    {
        Nombre = nombre;
        Email = email;
        Telefono = telefono;
    }
}
