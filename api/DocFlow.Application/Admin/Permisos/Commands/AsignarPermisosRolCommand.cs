using DocFlow.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.Admin.Permisos.Commands;

public record AsignarPermisosRolCommand(Guid RolId, IEnumerable<Guid> PermisoIds)
    : IRequest;

public class AsignarPermisosRolCommandHandler : IRequestHandler<AsignarPermisosRolCommand>
{
    private readonly IRolRepository _rolRepo;
    private readonly IPermisoRepository _permisoRepo;

    public AsignarPermisosRolCommandHandler(IRolRepository rolRepo, IPermisoRepository permisoRepo)
    {
        _rolRepo = rolRepo;
        _permisoRepo = permisoRepo;
    }

    public async Task Handle(AsignarPermisosRolCommand cmd, CancellationToken ct)
    {
        var rol = await _rolRepo.GetByIdAsync(cmd.RolId)
            ?? throw new KeyNotFoundException($"No se encontró el rol con id {cmd.RolId}.");

        var permisoList = cmd.PermisoIds.ToList();

        foreach (var pid in permisoList)
        {
            var permiso = await _permisoRepo.GetByIdAsync(pid);
            if (permiso is null)
                throw new KeyNotFoundException($"No se encontró el permiso con id {pid}.");
        }

        await _permisoRepo.UpdateRolPermisosAsync(cmd.RolId, permisoList);
    }
}

public class AsignarPermisosRolCommandValidator : AbstractValidator<AsignarPermisosRolCommand>
{
    public AsignarPermisosRolCommandValidator()
    {
        RuleFor(x => x.RolId)
            .NotEmpty().WithMessage("El identificador del rol es obligatorio.");

        RuleFor(x => x.PermisoIds)
            .NotNull().WithMessage("La lista de permisos es obligatoria.");
    }
}
