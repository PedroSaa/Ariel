namespace DocFlow.Domain.Entities;

public enum RoleGroup
{
    Administrador,
    OtrosUsuarios
}

public class Rol
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string? Descripcion { get; private set; }
    public bool EsSistema { get; private set; }
    public string? CodigoSistema { get; private set; }
    public RoleGroup Grupo { get; private set; }

    public ICollection<SeUsuari> Usuarios { get; private set; } = [];
    public ICollection<RolPermiso> RolPermisos { get; private set; } = [];

    private Rol() { } // EF

    public Rol(Guid id, string nombre, string? descripcion, bool esSistema = false, string? codigoSistema = null, RoleGroup grupo = RoleGroup.OtrosUsuarios)
    {
        Id = id;
        Nombre = nombre;
        Descripcion = descripcion;
        EsSistema = esSistema;
        CodigoSistema = codigoSistema;
        Grupo = grupo;
    }

    public void Update(string nombre, string? descripcion, string? codigoSistema = null, RoleGroup? grupo = null)
    {
        Nombre = nombre;
        Descripcion = descripcion;
        CodigoSistema = codigoSistema;
        if (grupo.HasValue)
            Grupo = grupo.Value;
    }
}
