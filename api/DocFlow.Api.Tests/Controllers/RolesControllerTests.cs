using System.Reflection;
using DocFlow.Api.Controllers;
using DocFlow.Api.Filters;
using DocFlow.Application.Admin.Permisos.Commands;
using DocFlow.Application.Admin.Permisos.DTOs;
using DocFlow.Application.Admin.Permisos.Queries;
using DocFlow.Application.Admin.Roles.Commands.ActualizarRol;
using DocFlow.Application.Admin.Roles.Commands.CrearRol;
using DocFlow.Application.Admin.Roles.Commands.EliminarRol;
using DocFlow.Application.Admin.Roles.DTOs;
using DocFlow.Application.Admin.Roles.Queries.GetRol;
using DocFlow.Application.Admin.Roles.Queries.ListRoles;
using DocFlow.Application.Common.Authorization;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class RolesControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly RolesController _controller;

    public RolesControllerTests()
    {
        _controller = new RolesController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAll_Should_Return_200_WithRoles()
    {
        // Arrange
        var roles = new List<RolDto>
        {
            new(Guid.NewGuid(), "Admin", "Administrador", false),
            new(Guid.NewGuid(), "User", "Usuario", false)
        };
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ListRolesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(roles);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<RolDto>>().Subject;
        value.Should().HaveCount(2);
    }

    [Fact]
    public async Task Create_WithValidCommand_Returns_201()
    {
        // Arrange
        var dto = new RolDto(Guid.NewGuid(), "Admin", "Administrador", false);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<CrearRolCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // Act
        var result = await _controller.Create(new CrearRolCommand("Admin", "Administrador"));

        // Assert
        var created = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(RolesController.GetAll));
    }

    [Fact]
    public async Task Update_WithMatchingIds_Returns_200()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new RolDto(id, "Updated", "New desc", false);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ActualizarRolCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // Act
        var result = await _controller.Update(id, new ActualizarRolCommand(id, "Updated", "New desc"));

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(dto);
    }

    [Fact]
    public async Task Update_WithMismatchedIds_Returns_400()
    {
        // Arrange
        var id = Guid.NewGuid();
        var differentId = Guid.NewGuid();

        // Act
        var result = await _controller.Update(id, new ActualizarRolCommand(differentId, "Name", null));

        // Assert
        result.Result.Should().BeOfType<BadRequestResult>();
    }

    [Fact]
    public async Task Delete_WithValidId_Returns_204()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<EliminarRolCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(Unit.Value));

        // Act
        var result = await _controller.Delete(id);

        // Assert
        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Delete_WhenSistemaRole_Returns_409()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<EliminarRolCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No se puede eliminar un rol del sistema."));

        // Act
        var result = await _controller.Delete(id);

        // Assert
        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().Be("No se puede eliminar un rol del sistema.");
    }

    [Fact]
    public async Task Delete_WhenRoleHasUsuarios_Returns_409()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<EliminarRolCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No se puede eliminar un rol con 3 usuarios asignados."));

        // Act
        var result = await _controller.Delete(id);

        // Assert
        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().Be("No se puede eliminar un rol con 3 usuarios asignados.");
    }

    [Fact]
    public async Task Delete_WhenNotFound_Returns_404()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<EliminarRolCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Rol {id} no encontrado."));

        // Act
        var result = await _controller.Delete(id);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().Be($"Rol {id} no encontrado.");
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        // Act
        var attr = typeof(RolesController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Where(a => a.GetType() == typeof(AuthorizeAttribute))
            .ToList();

        // Assert
        attr.Should().ContainSingle();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        // Act
        var attr = typeof(RolesController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        // Assert
        attr.Should().NotBeEmpty("Admin endpoints require MFA enforcement");
    }

    [Theory]
    [InlineData("GetAll", "admin.roles.ver")]
    [InlineData("GetById", "admin.roles.ver")]
    [InlineData("Create", "admin.roles.crear")]
    [InlineData("Update", "admin.roles.editar")]
    [InlineData("Delete", "admin.roles.eliminar")]
    [InlineData("GetPermisos", "admin.roles.permisos")]
    [InlineData("AssignPermisos", "admin.roles.permisos")]
    public void Action_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        // Arrange
        var method = typeof(RolesController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        // Act
        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        // Assert
        attr.Should().NotBeNull($"Action {actionName} should have [HasPermission(\"{expectedPermission}\")]");
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }

    // ── Permiso endpoints ────────────────────────────────────────────────

    [Fact]
    public async Task GetPermisos_WithExistingRole_Returns_200_WithPermissions()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new RolDto(id, "Admin", "Admin role", true,
            new List<PermisoDto> { new(Guid.NewGuid(), "bandeja.ver", null, "bandeja") });

        _mediatorMock
            .Setup(x => x.Send(It.Is<GetRolQuery>(q => q.Id == id), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // Act
        var result = await _controller.GetPermisos(id);

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().Be(dto);
    }

    [Fact]
    public async Task GetPermisos_WithNonExistentRole_Returns_404()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetRolQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"No se encontró el rol con id {id}."));

        // Act
        var result = await _controller.GetPermisos(id);

        // Assert
        var notFound = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeEquivalentTo(new { mensaje = $"No se encontró el rol con id {id}." });
    }

    [Fact]
    public async Task AssignPermisos_WithValidIds_Returns_200()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new RolesController.AssignPermisosRequest(new[] { Guid.NewGuid(), Guid.NewGuid() });

        _mediatorMock
            .Setup(x => x.Send(It.Is<AsignarPermisosRolCommand>(c => c.RolId == id), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(Unit.Value));

        // Act
        var result = await _controller.AssignPermisos(id, request);

        // Assert
        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task AssignPermisos_WithNonExistentRole_Returns_404()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new RolesController.AssignPermisosRequest(new[] { Guid.NewGuid() });

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<AsignarPermisosRolCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"No se encontró el rol con id {id}."));

        // Act
        var result = await _controller.AssignPermisos(id, request);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeEquivalentTo(new { mensaje = $"No se encontró el rol con id {id}." });
    }

    [Fact]
    public async Task AssignPermisos_WithNullPermisoIds_Returns_400()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new RolesController.AssignPermisosRequest(null!);

        // Act
        var result = await _controller.AssignPermisos(id, request);

        // Assert
        var badRequest = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().BeEquivalentTo(new { mensaje = "La lista de permisos es obligatoria." });
    }
}
