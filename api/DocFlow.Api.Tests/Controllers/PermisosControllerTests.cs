using System.Reflection;
using DocFlow.Api.Controllers;
using DocFlow.Api.Filters;
using DocFlow.Application.Admin.Permisos.DTOs;
using DocFlow.Application.Admin.Permisos.Queries;
using DocFlow.Application.Common.Authorization;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class PermisosControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly PermisosController _controller;

    public PermisosControllerTests()
    {
        _controller = new PermisosController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAll_Should_Return_200_WithPermissions()
    {
        // Arrange
        var permisos = new List<PermisoDto>
        {
            new(Guid.NewGuid(), "bandeja.ver", "Ver bandeja", "bandeja"),
            new(Guid.NewGuid(), "documentos.crear", "Crear documentos", "documentos"),
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ListPermisosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<PermisoDto>)permisos);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<PermisoDto>>().Subject;
        value.Should().HaveCount(2);
        value.Should().Contain(p => p.Nombre == "bandeja.ver");
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        // Act
        var attr = typeof(PermisosController)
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
        var attr = typeof(PermisosController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        // Assert
        attr.Should().NotBeEmpty("Admin endpoints require MFA enforcement");
    }

    [Fact]
    public void Controller_Should_Have_RouteAttribute()
    {
        // Act
        var attr = typeof(PermisosController)
            .GetCustomAttributes(typeof(RouteAttribute), inherit: true)
            .Cast<RouteAttribute>()
            .ToList();

        // Assert
        attr.Should().Contain(a => a.Template == "api/admin/permisos");
    }

    [Fact]
    public void GetAll_Should_Have_HasPermissionAttribute()
    {
        // Arrange
        var method = typeof(PermisosController).GetMethod("GetAll",
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        // Act
        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        // Assert
        attr.Should().NotBeNull("Action GetAll should have [HasPermission(\"admin.roles.ver\")]");
        attr!.Policy.Should().Be("Permission:admin.roles.ver");
    }
}
