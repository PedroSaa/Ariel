using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.AprobarPermiso;

public record AprobarPermisoCommand(Guid PermisoId, Guid AprobadoPor) : IRequest<PermisoDetalleDto>;

public class AprobarPermisoValidator : AbstractValidator<AprobarPermisoCommand>
{
    public AprobarPermisoValidator()
    {
        RuleFor(x => x.PermisoId).NotEmpty();
        RuleFor(x => x.AprobadoPor).NotEmpty();
    }
}

public class AprobarPermisoHandler : IRequestHandler<AprobarPermisoCommand, PermisoDetalleDto>
{
    private readonly IPermisoRepository _repo;

    public AprobarPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoDetalleDto> Handle(AprobarPermisoCommand cmd, CancellationToken ct)
    {
        var permiso = await _repo.GetByIdAsync(cmd.PermisoId, ct)
            ?? throw new KeyNotFoundException($"Permiso {cmd.PermisoId} no encontrado.");

        permiso.Aprobar(cmd.AprobadoPor);
        await _repo.SaveAsync(permiso, ct);

        return PermisoDtoMapper.ToDetail(permiso);
    }
}
