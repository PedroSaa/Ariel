namespace DocFlow.Domain.Entities;

public class CatalogoSubcategoria
{
    public int CatCod { get; private set; }
    public short IdSubcategoria { get; private set; }
    public string SubcatNombre { get; private set; } = string.Empty;
    public string? SubcatDescripcion { get; private set; }

    public CatalogoCategoria Categoria { get; private set; } = null!;

    private CatalogoSubcategoria() { }

    public CatalogoSubcategoria(int catCod, short idSubcategoria, string subcatNombre, string? subcatDescripcion)
    {
        if (catCod <= 0)
            throw new ArgumentOutOfRangeException(nameof(catCod), "El código de categoría es obligatorio.");

        if (idSubcategoria <= 0)
            throw new ArgumentOutOfRangeException(nameof(idSubcategoria), "El identificador de subcategoría es obligatorio.");

        if (string.IsNullOrWhiteSpace(subcatNombre))
            throw new ArgumentException("El nombre de la subcategoría es obligatorio.", nameof(subcatNombre));

        CatCod = catCod;
        IdSubcategoria = idSubcategoria;
        SubcatNombre = subcatNombre.Trim();
        SubcatDescripcion = string.IsNullOrWhiteSpace(subcatDescripcion) ? null : subcatDescripcion.Trim();
    }

    public void Actualizar(string subcatNombre, string? subcatDescripcion)
    {
        if (string.IsNullOrWhiteSpace(subcatNombre))
            throw new ArgumentException("El nombre de la subcategoría es obligatorio.", nameof(subcatNombre));

        SubcatNombre = subcatNombre.Trim();
        SubcatDescripcion = string.IsNullOrWhiteSpace(subcatDescripcion) ? null : subcatDescripcion.Trim();
    }
}
