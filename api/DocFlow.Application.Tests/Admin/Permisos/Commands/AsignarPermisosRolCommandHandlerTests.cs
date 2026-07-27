using DocFlow.Application.Admin.Permisos.Commands;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Admin.Permisos.Commands;

public class AsignarPermisosRolCommandHandlerTests
{
    private readonly Mock<IRolRepository> _rolRepoMock = new();
    private readonly Mock<IPermisoRepository> _permisoRepoMock = new();

    private AsignarPermisosRolCommandHandler CreateSut()
        => new(_rolRepoMock.Object, _permisoRepoMock.Object);

    [Fact]
    public async Task Handle_WithValidIds_ReplacesPermissionsAtomically()
    {
        // Arrange
        var rolId = Guid.NewGuid();
        var permisoId1 = Guid.NewGuid();
        var permisoId2 = Guid.NewGuid();
        var rol = new Rol(rolId, "Supervisor", null);

        _rolRepoMock.Setup(x => x.GetByIdAsync(rolId)).ReturnsAsync(rol);
        _permisoRepoMock.Setup(x => x.GetByIdAsync(permisoId1)).ReturnsAsync(new Permiso(permisoId1, "p1", null, "g1"));
        _permisoRepoMock.Setup(x => x.GetByIdAsync(permisoId2)).ReturnsAsync(new Permiso(permisoId2, "p2", null, "g1"));

        var sut = CreateSut();
        var command = new AsignarPermisosRolCommand(rolId, new[] { permisoId1, permisoId2 });

        // Act
        await sut.Handle(command, CancellationToken.None);

        // Assert
        _permisoRepoMock.Verify(x => x.UpdateRolPermisosAsync(rolId, new[] { permisoId1, permisoId2 }), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEmptyPermisoIds_ClearsAllPermissions()
    {
        // Arrange
        var rolId = Guid.NewGuid();
        _rolRepoMock.Setup(x => x.GetByIdAsync(rolId)).ReturnsAsync(new Rol(rolId, "Supervisor", null));

        var sut = CreateSut();
        var command = new AsignarPermisosRolCommand(rolId, Array.Empty<Guid>());

        // Act
        await sut.Handle(command, CancellationToken.None);

        // Assert
        _permisoRepoMock.Verify(x => x.UpdateRolPermisosAsync(rolId, It.Is<IEnumerable<Guid>>(e => !e.Any())), Times.Once);
    }

    [Fact]
    public async Task Handle_WithUnknownPermisoId_ThrowsKeyNotFoundException()
    {
        // Arrange
        var rolId = Guid.NewGuid();
        var unknownId = Guid.NewGuid();
        _rolRepoMock.Setup(x => x.GetByIdAsync(rolId)).ReturnsAsync(new Rol(rolId, "Supervisor", null));
        _permisoRepoMock.Setup(x => x.GetByIdAsync(unknownId)).ReturnsAsync((Permiso?)null);

        var sut = CreateSut();
        var command = new AsignarPermisosRolCommand(rolId, new[] { unknownId });

        // Act
        var act = () => sut.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{unknownId}*");
        _permisoRepoMock.Verify(x => x.UpdateRolPermisosAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<Guid>>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNonExistentRol_ThrowsKeyNotFoundException()
    {
        // Arrange
        var rolId = Guid.NewGuid();
        _rolRepoMock.Setup(x => x.GetByIdAsync(rolId)).ReturnsAsync((Rol?)null);

        var sut = CreateSut();
        var command = new AsignarPermisosRolCommand(rolId, new[] { Guid.NewGuid() });

        // Act
        var act = () => sut.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"*{rolId}*");
        _permisoRepoMock.Verify(x => x.UpdateRolPermisosAsync(It.IsAny<Guid>(), It.IsAny<IEnumerable<Guid>>()), Times.Never);
    }
}

public class AsignarPermisosRolCommandValidatorTests
{
    private readonly AsignarPermisosRolCommandValidator _validator = new();

    [Fact]
    public void Validate_WithEmptyRolId_Fails()
    {
        // Arrange
        var command = new AsignarPermisosRolCommand(Guid.Empty, new[] { Guid.NewGuid() });

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "RolId");
    }

    [Fact]
    public void Validate_WithNullPermisoIds_Fails()
    {
        // Arrange
        var command = new AsignarPermisosRolCommand(Guid.NewGuid(), null!);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PermisoIds");
    }

    [Fact]
    public void Validate_WithValidCommand_Passes()
    {
        // Arrange
        var command = new AsignarPermisosRolCommand(Guid.NewGuid(), new[] { Guid.NewGuid() });

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
