namespace DocFlow.Domain.Entities;

public class RolPermiso
{
    public Guid RolId { get; private set; }
    public Guid PermisoId { get; private set; }

    public Rol Rol { get; init; } = null!;
    public Permiso Permiso { get; init; } = null!;

    private RolPermiso() { } // EF

    public RolPermiso(Guid rolId, Guid permisoId)
    {
        if (rolId == Guid.Empty)
            throw new ArgumentException("El identificador del rol es obligatorio.", nameof(rolId));

        if (permisoId == Guid.Empty)
            throw new ArgumentException("El identificador del permiso es obligatorio.", nameof(permisoId));

        RolId = rolId;
        PermisoId = permisoId;
    }
}
