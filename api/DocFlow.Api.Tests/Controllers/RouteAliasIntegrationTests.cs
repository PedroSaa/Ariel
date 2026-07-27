using System.Reflection;
using DocFlow.Api.Controllers;
using DocFlow.Application.Admin.Integraciones.Commands.ActualizarIntegracion;
using DocFlow.Application.Admin.Respaldos.Commands.TriggerRespaldo;
using DocFlow.Application.Admin.Respaldos.Commands.UpsertRespaldoConfig;
using DocFlow.Application.Admin.Respaldos.DTOs;
using DocFlow.Application.Admin.Respaldos.Queries.GetRespaldoConfig;
using DocFlow.Application.Admin.Roles.DTOs;
using DocFlow.Application.Admin.Roles.Queries.ListRoles;
using DocFlow.Application.Admin.Usuarios.DTOs;
using DocFlow.Application.Admin.Usuarios.Queries.ListUsuarios;
using DocFlow.Application.Common;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Configuration;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

/// <summary>
/// Integration tests that verify route aliases delegate to the same handlers as the original routes.
/// </summary>
public class RouteAliasIntegrationTests
{
    [Fact]
    public async Task UsuariosPublic_List_Sends_ListUsuariosQuery()
    {
        // Arrange
        var mediatorMock = new Mock<ISender>(MockBehavior.Strict);
        mediatorMock
            .Setup(x => x.Send(It.IsAny<ListUsuariosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<UsuarioAdminDto>(new List<UsuarioAdminDto>(), 0, 1, 1));

        var controller = new UsuariosPublicController(mediatorMock.Object);

        // Act
        await controller.List(page: 1, pageSize: 20, CancellationToken.None);

        // Assert — same query as AdminUsuariosController.List would send
        mediatorMock.Verify(x => x.Send(
            It.IsAny<ListUsuariosQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RolesPublic_GetAll_Sends_ListRolesQuery()
    {
        // Arrange
        var mediatorMock = new Mock<IMediator>(MockBehavior.Strict);
        mediatorMock
            .Setup(x => x.Send(It.IsAny<ListRolesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<RolDto>());

        var controller = new RolesPublicController(mediatorMock.Object);

        // Act
        await controller.GetAll(CancellationToken.None);

        // Assert — same query as admin RolesController.GetAll
        mediatorMock.Verify(x => x.Send(
            It.IsAny<ListRolesQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Respaldos_Post_Sends_TriggerRespaldoCommand()
    {
        // Arrange
        var mediatorMock = new Mock<ISender>(MockBehavior.Strict);
        mediatorMock
            .Setup(x => x.Send(It.IsAny<TriggerRespaldoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RespaldoDto(Guid.NewGuid(), "test", DateTime.UtcNow, 0, EstadoRespaldo.Pendiente, "/ruta"));

        var settings = new BackupSettings { OutputPath = @"C:\Respaldos" };
        var controller = new AdminRespaldosController(mediatorMock.Object, settings);

        // Act
        await controller.Post(CancellationToken.None);

        // Assert — same command as Trigger endpoint
        mediatorMock.Verify(x => x.Send(
            It.IsAny<TriggerRespaldoCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Respaldos_GetConfig_Sends_GetRespaldoConfigQuery()
    {
        // Arrange
        var mediatorMock = new Mock<ISender>(MockBehavior.Strict);
        mediatorMock
            .Setup(x => x.Send(It.IsAny<GetRespaldoConfigQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RespaldoConfigDto(Guid.NewGuid(), 60, true, 10, 30, "./Respaldos", 30, DateTime.UtcNow));

        var settings = new BackupSettings { OutputPath = @"C:\Respaldos" };
        var controller = new AdminRespaldosController(mediatorMock.Object, settings);

        // Act
        await controller.GetConfig(CancellationToken.None);

        // Assert
        mediatorMock.Verify(x => x.Send(
            It.IsAny<GetRespaldoConfigQuery>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Respaldos_UpdateConfig_Sends_UpsertRespaldoConfigCommand()
    {
        // Arrange
        var mediatorMock = new Mock<ISender>(MockBehavior.Strict);
        mediatorMock
            .Setup(x => x.Send(It.IsAny<UpsertRespaldoConfigCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RespaldoConfigDto(Guid.NewGuid(), 120, false, 5, 7, "/backups", 60, DateTime.UtcNow));

        var settings = new BackupSettings { OutputPath = @"C:\Respaldos" };
        var controller = new AdminRespaldosController(mediatorMock.Object, settings);
        var cmd = new UpsertRespaldoConfigCommand(120, false, 5, 7, "/backups", 60);

        // Act
        await controller.UpdateConfig(cmd, CancellationToken.None);

        // Assert
        mediatorMock.Verify(x => x.Send(
            It.IsAny<UpsertRespaldoConfigCommand>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Route_Templates_Are_Correctly_Configured()
    {
        // UsuariosPublicController → api/usuarios
        var usuariosRoute = typeof(UsuariosPublicController).GetCustomAttribute<RouteAttribute>();
        usuariosRoute.Should().NotBeNull();
        usuariosRoute!.Template.Should().Be("api/usuarios");

        // RolesPublicController → api/roles
        var rolesRoute = typeof(RolesPublicController).GetCustomAttribute<RouteAttribute>();
        rolesRoute.Should().NotBeNull();
        rolesRoute!.Template.Should().Be("api/roles");

        // AdminIntegracionesController PUT {servicio} (no :guid constraint)
        var integracionesUpdateMethod = typeof(AdminIntegracionesController)
            .GetMethod("Update", new[] { typeof(string), typeof(ActualizarIntegracionRequest), typeof(CancellationToken) });
        integracionesUpdateMethod.Should().NotBeNull();
        var httpPut = integracionesUpdateMethod!.GetCustomAttribute<HttpPutAttribute>();
        httpPut.Should().NotBeNull();
        httpPut!.Template.Should().Be("{servicio}");

        // AdminRespaldosController POST (no template = root)
        var respaldosPostMethod = typeof(AdminRespaldosController)
            .GetMethod("Post", new[] { typeof(CancellationToken) });
        respaldosPostMethod.Should().NotBeNull();
        respaldosPostMethod!.GetCustomAttribute<HttpPostAttribute>().Should().NotBeNull();
        respaldosPostMethod!.GetCustomAttribute<HttpPostAttribute>()!.Template.Should().BeNullOrEmpty();

        // AdminRespaldosController GET config
        var configGetMethod = typeof(AdminRespaldosController)
            .GetMethod("GetConfig", new[] { typeof(CancellationToken) });
        configGetMethod.Should().NotBeNull();
        configGetMethod!.GetCustomAttribute<HttpGetAttribute>().Should().NotBeNull();
        configGetMethod!.GetCustomAttribute<HttpGetAttribute>()!.Template.Should().Be("config");

        // AdminRespaldosController PUT config
        var configPutMethod = typeof(AdminRespaldosController)
            .GetMethod("UpdateConfig", new[] { typeof(UpsertRespaldoConfigCommand), typeof(CancellationToken) });
        configPutMethod.Should().NotBeNull();
        configPutMethod!.GetCustomAttribute<HttpPutAttribute>().Should().NotBeNull();
        configPutMethod!.GetCustomAttribute<HttpPutAttribute>()!.Template.Should().Be("config");
    }
}
