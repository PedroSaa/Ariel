using DocFlow.Application.Auth.DTOs;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Auth.Commands.UpdateProfile;

public class UpdateProfileHandler : IRequestHandler<UpdateProfileCommand, UsuarioDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly ISeUsuariRepository _repo;
    private readonly ISePersonalRepository _personalRepository;

    public UpdateProfileHandler(ICurrentUser currentUser, ISeUsuariRepository repo, ISePersonalRepository personalRepository)
    {
        _currentUser = currentUser;
        _repo = repo;
        _personalRepository = personalRepository;
    }

    public async Task<UsuarioDto> Handle(UpdateProfileCommand cmd, CancellationToken ct)
    {
        if (!_currentUser.UserId.HasValue)
            throw new UnauthorizedAccessException();

        var usuario = await _repo.GetByIdAsync(_currentUser.UserId.Value, ct)
            ?? throw new KeyNotFoundException("No se pudo cargar la cuenta actual.");

        if (usuario.Personal is null)
            throw new KeyNotFoundException("No se pudo cargar el perfil de la cuenta.");

        usuario.Personal.Actualizar(
            cmd.Nombre ?? usuario.Personal.Nombres,
            apellidoPaterno: null,
            apellidoMaterno: null,
            correo: cmd.Email);

        await _personalRepository.UpdateAsync(usuario.Personal, ct);

        var dbPermisos = usuario.Rol?.RolPermisos?.Select(rp => rp.Permiso).ToList() as IReadOnlyList<Permiso>;
        return AuthUserMapper.ToDto(usuario, dbPermisos: dbPermisos);
    }
}
