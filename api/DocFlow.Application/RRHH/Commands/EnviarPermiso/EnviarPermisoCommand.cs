using DocFlow.Application.RRHH.DTOs;
using DocFlow.Domain.Interfaces.RRHH;
using FluentValidation;
using MediatR;

namespace DocFlow.Application.RRHH.Commands.EnviarPermiso;

public record EnviarPermisoCommand(Guid PermisoId, Guid UsuarioId) : IRequest<PermisoDetalleDto>;

public class EnviarPermisoValidator : AbstractValidator<EnviarPermisoCommand>
{
    public EnviarPermisoValidator()
    {
        RuleFor(x => x.PermisoId).NotEmpty();
        RuleFor(x => x.UsuarioId).NotEmpty();
    }
}

public class EnviarPermisoHandler : IRequestHandler<EnviarPermisoCommand, PermisoDetalleDto>
{
    private readonly IPermisoRepository _repo;

    public EnviarPermisoHandler(IPermisoRepository repo) => _repo = repo;

    public async Task<PermisoDetalleDto> Handle(EnviarPermisoCommand cmd, CancellationToken ct)
    {
        var permiso = await _repo.GetByIdAsync(cmd.PermisoId, ct)
            ?? throw new KeyNotFoundException($"Permiso {cmd.PermisoId} no encontrado.");

        permiso.Enviar(cmd.UsuarioId);
        await _repo.SaveAsync(permiso, ct);

        return PermisoDtoMapper.ToDetail(permiso);
    }
}
