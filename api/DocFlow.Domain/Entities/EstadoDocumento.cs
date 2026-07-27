namespace DocFlow.Domain.Entities;

/// <summary>
/// Catalog entity for document states (not to be confused with the EstadoDocumento enum).
/// </summary>
public class EstadoCatalogo
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;

    private EstadoCatalogo() { }

    public EstadoCatalogo(int id, string nombre)
    {
        Id = id;
        Nombre = nombre;
    }
}
