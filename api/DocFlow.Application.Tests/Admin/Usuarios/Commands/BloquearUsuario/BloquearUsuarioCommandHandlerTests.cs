using DocFlow.Application.Admin.Usuarios.Commands.BloquearUsuario;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.DomainEvents;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Admin.Usuarios.Commands.BloquearUsuario;

public class BloquearUsuarioCommandHandlerTests
{
    private readonly Mock<IUsuarioAdminRepository> _repoMock = new();
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Guid _currentUserId = Guid.NewGuid();

    private BloquearUsuarioCommandHandler CreateSut()
    {
        _currentUserMock.SetupGet(c => c.UserId).Returns(_currentUserId);
        return new(_repoMock.Object, _mediatorMock.Object, _currentUserMock.Object);
    }

    [Fact]
    public async Task Handle_BloqueaUsuarioYRevocaSesion()
    {
        var usuario = CreateUser(isAdmin: false);
        _repoMock.Setup(x => x.GetByIdAsync(usuario.Id, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);

        var sut = CreateSut();

        await sut.Handle(new BloquearUsuarioCommand(usuario.Id), CancellationToken.None);

        usuario.EstaBloqueado().Should().BeTrue();
        usuario.AuthSessionVersion.Should().Be(1);
        _repoMock.Verify(x => x.UpdateAsync(usuario.Personal!, usuario, It.IsAny<CancellationToken>()), Times.Once);
        _mediatorMock.Verify(x => x.Publish(It.Is<UsuarioBloqueadoEvent>(e => e.Origen == "manual"), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static SeUsuari CreateUser(bool isAdmin)
    {
        var personal = SePersonal.Crear("testuser", "Test User", correo: "test@docflow.cl");
        var usuario = SeUsuari.Crear(Guid.NewGuid(), "testuser", "hash", null, null, estadoCuenta: true);
        usuario.VincularPersonal(personal);
        if (isAdmin)
            typeof(SeUsuari).GetProperty(nameof(SeUsuari.Rol))!.SetValue(usuario, new Rol(Guid.NewGuid(), "Administrador", "Administrador del sistema"));
        return usuario;
    }
}
