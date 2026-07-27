namespace DocFlow.Domain.Entities;

public class CatalogoCategoria
{
    public int CatCod { get; private set; }
    public string CatDesc { get; private set; } = string.Empty;

    public ICollection<CatalogoSubcategoria> Subcategorias { get; private set; } = [];

    private CatalogoCategoria() { }

    public CatalogoCategoria(int catCod, string catDesc)
    {
        if (catCod <= 0)
            throw new ArgumentOutOfRangeException(nameof(catCod), "El código de categoría es obligatorio.");

        if (string.IsNullOrWhiteSpace(catDesc))
            throw new ArgumentException("La descripción de la categoría es obligatoria.", nameof(catDesc));

        CatCod = catCod;
        CatDesc = catDesc.Trim();
    }

    public void Actualizar(string catDesc)
    {
        if (string.IsNullOrWhiteSpace(catDesc))
            throw new ArgumentException("La descripción de la categoría es obligatoria.", nameof(catDesc));

        CatDesc = catDesc.Trim();
    }
}
