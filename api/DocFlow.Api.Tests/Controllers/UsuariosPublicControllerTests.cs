using System.Reflection;
using System.Text.Json;
using DocFlow.Api.Controllers;
using DocFlow.Api.Filters;
using DocFlow.Application.Common.Authorization;
using DocFlow.Application.Admin.Usuarios.DTOs;
using DocFlow.Application.Admin.Usuarios.Queries.GetUsuario;
using DocFlow.Application.Admin.Usuarios.Queries.ListUsuarios;
using DocFlow.Application.Common;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class UsuariosPublicControllerTests
{
    private readonly Mock<ISender> _mediatorMock = new();
    private readonly UsuariosPublicController _controller;

    public UsuariosPublicControllerTests()
    {
        _controller = new UsuariosPublicController(_mediatorMock.Object);
    }

    [Fact]
    public async Task List_Should_Return_200_WithPagedResult()
    {
        // Arrange
        var items = new List<UsuarioAdminDto>
        {
            new(Guid.NewGuid(), "User One", "user1@test.com", "Usuario", null, null, true, DateTime.UtcNow, null),
        };
        var pagedResult = new PagedResult<UsuarioAdminDto>(items, 1, 1, 1);

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<ListUsuariosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.List(page: 1, pageSize: 20, ct: CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var document = JsonDocument.Parse(json);

        document.RootElement.GetProperty("items")[0].GetProperty("nombreCompleto").GetString().Should().Be("User One");
        document.RootElement.GetProperty("items")[0].TryGetProperty("esCuentaPropia", out _).Should().BeFalse();
        document.RootElement.GetProperty("items")[0].TryGetProperty("esUltimoAdminActivo", out _).Should().BeFalse();
    }

    [Fact]
    public async Task GetById_Should_Return_200_WhenFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        var dto = new UsuarioAdminDto(id, "User One", "user1@test.com", "Usuario", null, null, true, DateTime.UtcNow, null);
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetUsuarioQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        // Act
        var result = await _controller.GetById(id, CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var json = JsonSerializer.Serialize(ok.Value, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        using var document = JsonDocument.Parse(json);

        document.RootElement.GetProperty("nombreCompleto").GetString().Should().Be("User One");
        document.RootElement.TryGetProperty("esCuentaPropia", out _).Should().BeFalse();
        document.RootElement.TryGetProperty("esUltimoAdminActivo", out _).Should().BeFalse();
    }

    [Fact]
    public async Task GetById_Should_Return_404_WhenNotFound()
    {
        // Arrange
        var id = Guid.NewGuid();
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetUsuarioQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Usuario {id} no encontrado."));

        // Act
        var result = await _controller.GetById(id, CancellationToken.None);

        // Assert
        var notFound = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        notFound.Value.Should().BeEquivalentTo(new { mensaje = $"Usuario {id} no encontrado." });
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute()
    {
        // Act
        var attr = typeof(UsuariosPublicController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .ToList();

        // Assert
        attr.Should().NotBeEmpty("public user routes require authentication");
    }

    [Fact]
    public void Controller_Should_Not_Have_RequireMfaAttribute()
    {
        // Act
        var attr = typeof(UsuariosPublicController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        // Assert
        attr.Should().BeEmpty("public user routes should not require MFA");
    }

    [Fact]
    public void Controller_Should_Require_Admin_Visibility_Permission()
    {
        var attr = typeof(UsuariosPublicController)
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .ToList();

        attr.Should().ContainSingle(a => a.Policy == "Permission:admin.usuarios.ver");
    }
}
