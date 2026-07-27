namespace DocFlow.Domain.Entities.NumeracionesDocumento;

/// <summary>
/// Catálogo de plantillas de numeración.
/// Define el formato/patrón de cómo se muestra el número de un documento.
/// </summary>
public class PlantillaNumeracion
{
    public int Id { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public string? Patron { get; private set; }
    public bool Activo { get; private set; } = true;

    private PlantillaNumeracion() { }

    public PlantillaNumeracion(int id, string descripcion, string patron)
    {
        Id = id;
        Descripcion = descripcion?.Trim() ?? string.Empty;
        Patron = patron?.Trim() ?? string.Empty;
    }

    public void Actualizar(string descripcion, string patron)
    {
        Descripcion = descripcion?.Trim() ?? string.Empty;
        Patron = patron?.Trim() ?? string.Empty;
    }

    public void Desactivar()
    {
        Activo = false;
    }

    public void Activar()
    {
        Activo = true;
    }
}
