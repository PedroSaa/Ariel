using DocFlow.Application.Auth.Commands.UpdateProfile;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Auth;

public class UpdateProfileCommandHandlerTests
{
    private readonly Mock<ICurrentUser> _currentUserMock = new();
    private readonly Mock<ISeUsuariRepository> _usuarioRepositoryMock = new();
    private readonly Mock<ISePersonalRepository> _personalRepositoryMock = new();

    private UpdateProfileHandler CreateSut() =>
        new(_currentUserMock.Object, _usuarioRepositoryMock.Object, _personalRepositoryMock.Object);

    [Fact]
    public async Task Handle_WithNombreAndEmail_ReturnsCanonicalUpdatedUser()
    {
        var usuario = AuthUserFactory.CreateUser("Nombre Inicial", "inicial@docflow.cl", nameof(RolUsuario.Usuario), AuthUserFactory.UsuarioPermissions(), passwordHash: "stored-hash");

        _currentUserMock.SetupGet(x => x.UserId).Returns(usuario.Id);
        _currentUserMock.SetupGet(x => x.IsAuthenticated).Returns(true);
        _usuarioRepositoryMock.Setup(x => x.GetByIdAsync(usuario.Id, It.IsAny<CancellationToken>())).ReturnsAsync(usuario);

        var sut = CreateSut();

        var result = await sut.Handle(new UpdateProfileCommand("Nombre Final", "final@docflow.cl"), CancellationToken.None);

        result.Nombre.Should().Be("Nombre Final");
        result.Email.Should().Be("final@docflow.cl");
        _personalRepositoryMock.Verify(x => x.UpdateAsync(usuario.Personal!, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutAuthenticatedUser_ThrowsUnauthorized()
    {
        _currentUserMock.SetupGet(x => x.UserId).Returns((Guid?)null);
        _currentUserMock.SetupGet(x => x.IsAuthenticated).Returns(false);

        var sut = CreateSut();

        var act = () => sut.Handle(new UpdateProfileCommand("Nombre Final", null), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
