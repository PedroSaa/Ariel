using System.Reflection;
using System.Text.Json;
using DocFlow.Api.Controllers;
using DocFlow.Api.Filters;
using DocFlow.Application.Common.Authorization;
using DocFlow.Application.Admin.Roles.DTOs;
using DocFlow.Application.Admin.Roles.Queries.ListRoles;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class RolesPublicControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly RolesPublicController _controller;

    public RolesPublicControllerTests()
    {
        _controller = new RolesPublicController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAll_Should_Return_200_WithRoleList()
    {
        // Arrange
        var roles = new List<RolDto>
        {
            new(Guid.NewGuid(), "Administrador", "Rol admin", true, [new(Guid.NewGuid(), "admin.usuarios.ver", "Ver usuarios", "admin")]),
            new(Guid.NewGuid(), "Usuario", "Rol usuario", false),
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ListRolesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<RolDto>)roles);

        // Act
        var result = await _controller.GetAll(CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var document = JsonDocument.Parse(json);

        document.RootElement[0].GetProperty("nombre").GetString().Should().Be("Administrador");
        document.RootElement[0].TryGetProperty("permisos", out _).Should().BeFalse();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute()
    {
        // Act
        var attr = typeof(RolesPublicController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .ToList();

        // Assert
        attr.Should().NotBeEmpty("public role routes require authentication");
    }

    [Fact]
    public void Controller_Should_Not_Have_RequireMfaAttribute()
    {
        // Act
        var attr = typeof(RolesPublicController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        // Assert
        attr.Should().BeEmpty("public role routes should not require MFA");
    }

    [Fact]
    public void Controller_Should_Require_Admin_Visibility_Permission()
    {
        var attr = typeof(RolesPublicController)
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .ToList();

        attr.Should().ContainSingle(a => a.Policy == "Permission:admin.roles.ver");
    }
}
