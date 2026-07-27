namespace DocFlow.Domain.Entities;

public class Departamento
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Codigo { get; private set; } = string.Empty;
    public bool Activo { get; private set; }
    public DateTime CreadoEn { get; private set; }
    public DateTime ActualizadoEn { get; private set; }

    public ICollection<SeUsuari> Usuarios { get; private set; } = [];

    private Departamento() { }

    private static string Normalizar(string value) => value.Trim();

    public static Departamento Crear(Guid id, string nombre, string codigo)
    {
        return new Departamento
        {
            Id = id,
            Nombre = Normalizar(nombre),
            Codigo = Normalizar(codigo),
            Activo = true,
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        };
    }

    public void Actualizar(string nombre, string codigo)
    {
        Nombre = Normalizar(nombre);
        Codigo = Normalizar(codigo);
        ActualizadoEn = DateTime.UtcNow;
    }

    public void Activar() { Activo = true; ActualizadoEn = DateTime.UtcNow; }

    public void Desactivar() { Activo = false; ActualizadoEn = DateTime.UtcNow; }
}
