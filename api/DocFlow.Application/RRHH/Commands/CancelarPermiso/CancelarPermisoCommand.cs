using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.CancelarPermiso;

public record CancelarPermisoCommand(Guid PermisoId, Guid UsuarioId) : IRequest<PermisoDetalleDto>;

public class CancelarPermisoValidator : AbstractValidator<CancelarPermisoCommand>
{
    public CancelarPermisoValidator()
    {
        RuleFor(x => x.PermisoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class CancelarPermisoHandler : IRequestHandler<CancelarPermisoCommand, PermisoDetalleDto>
{
    private readonly IPermisoRepository _repo;

    public CancelarPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoDetalleDto> Handle(CancelarPermisoCommand cmd, CancellationToken ct)
    {
        var permiso = await _repo.GetByIdAsync(cmd.PermisoId, ct)
            ?? throw new KeyNotFoundException($"Permiso {cmd.PermisoId} no encontrado.");

        permiso.Cancelar(cmd.UsuarioId);
        await _repo.SaveAsync(permiso, ct);

        return PermisoDtoMapper.ToDetail(permiso);
    }
}
