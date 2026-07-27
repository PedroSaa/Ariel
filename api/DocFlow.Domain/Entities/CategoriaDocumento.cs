namespace DocFlow.Domain.Entities;

public class CategoriaDocumento
{
    public int Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public Guid? DepartamentoId { get; private set; }

    private CategoriaDocumento() { }

    public CategoriaDocumento(int id, string nombre, Guid? departamentoId)
    {
        Id = id;
        Nombre = nombre;
        DepartamentoId = departamentoId;
    }
}
