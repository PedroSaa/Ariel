using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.DomainEvents;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Admin.Usuarios.Commands.BloquearUsuario;

public record BloquearUsuarioCommand(Guid UsuarioId) : IRequest;

public class BloquearUsuarioCommandHandler : IRequestHandler<BloquearUsuarioCommand>
{
    private readonly IUsuarioAdminRepository _repo;
    private readonly IMediator _mediator;
    private readonly ICurrentUser _currentUser;

    public BloquearUsuarioCommandHandler(IUsuarioAdminRepository repo, IMediator mediator, ICurrentUser currentUser)
    {
        _repo = repo;
        _mediator = mediator;
        _currentUser = currentUser;
    }

    public async Task Handle(BloquearUsuarioCommand cmd, CancellationToken ct)
    {
        var usuario = await _repo.GetByIdAsync(cmd.UsuarioId, ct)
            ?? throw new KeyNotFoundException($"Usuario {cmd.UsuarioId} no encontrado.");

        var personal = usuario.Personal
            ?? throw new KeyNotFoundException($"Perfil personal del usuario {cmd.UsuarioId} no encontrado.");

        var currentUserId = _currentUser.UserId;
        if (currentUserId.HasValue && currentUserId.Value == usuario.Id)
            throw new InvalidOperationException("No puedes bloquear tu propia cuenta.");

        if (usuario.Activo && usuario.RolNombre == "Administrador")
        {
            var activeAdminCount = await _repo.CountActiveAdministratorsAsync(ct);
            if (activeAdminCount <= 1)
                throw new InvalidOperationException("No puedes bloquear al último administrador activo.");
        }

        usuario.Bloquear();
        usuario.RevokeAuthSessions();
        await _repo.UpdateAsync(personal, usuario, ct);

        await _mediator.Publish(new UsuarioBloqueadoEvent(usuario.Id, 30, usuario.IntentosFallidos, "manual"), ct);
    }
}
