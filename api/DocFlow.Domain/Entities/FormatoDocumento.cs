namespace DocFlow.Domain.Entities;

public class FormatoDocumento
{
    public int Id { get; private set; }
    public string Codigo { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;

    private FormatoDocumento() { }

    public FormatoDocumento(int id, string codigo, string nombre)
    {
        Id = id;
        Codigo = codigo;
        Nombre = nombre;
    }
}
