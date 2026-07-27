using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.RechazarPermiso;

public record RechazarPermisoCommand(Guid PermisoId, Guid RechazadoPor, string MotivoRechazo) : IRequest<PermisoDetalleDto>;

public class RechazarPermisoValidator : AbstractValidator<RechazarPermisoCommand>
{
    public RechazarPermisoValidator()
    {
        RuleFor(x => x.PermisoId).NotEmpty();
        RuleFor(x => x.RechazadoPor).NotEmpty();
        RuleFor(x => x.MotivoRechazo).NotEmpty().MaximumLength(1000).WithMessage("El motivo de rechazo es obligatorio.");
    }
}

public class RechazarPermisoHandler : IRequestHandler<RechazarPermisoCommand, PermisoDetalleDto>
{
    private readonly IPermisoRepository _repo;

    public RechazarPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoDetalleDto> Handle(RechazarPermisoCommand cmd, CancellationToken ct)
    {
        var permiso = await _repo.GetByIdAsync(cmd.PermisoId, ct)
            ?? throw new KeyNotFoundException($"Permiso {cmd.PermisoId} no encontrado.");

        permiso.Rechazar(cmd.RechazadoPor, cmd.MotivoRechazo);
        await _repo.SaveAsync(permiso, ct);

        return PermisoDtoMapper.ToDetail(permiso);
    }
}
