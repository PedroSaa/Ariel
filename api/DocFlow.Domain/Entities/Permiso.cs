namespace DocFlow.Domain.Entities;

public class Permiso
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public string Grupo { get; private set; } = string.Empty;
    public bool EsSistema { get; private set; }

    private Permiso() { } // EF

    public Permiso(Guid id, string nombre, string? descripcion, string grupo, bool esSistema = false)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("El identificador del permiso es obligatorio.", nameof(id));

        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre del permiso es obligatorio.", nameof(nombre));

        if (string.IsNullOrWhiteSpace(grupo))
            throw new ArgumentException("El grupo del permiso es obligatorio.", nameof(grupo));

        Id = id;
        Nombre = nombre.Trim();
        Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
        Grupo = grupo.Trim();
        EsSistema = esSistema;
    }
}
