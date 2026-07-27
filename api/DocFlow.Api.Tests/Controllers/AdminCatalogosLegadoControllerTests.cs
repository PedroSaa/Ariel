using System.Reflection;
using DocFlow.Api.Controllers;
using DocFlow.Api.Filters;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForplaPdf;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeCorfors;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFordocs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeForplas;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeTiptar;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListCatalogoCategorias;
using DocFlow.Application.Common.Authorization;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class AdminCatalogosLegadoControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosLegadoController _controller;

    public AdminCatalogosLegadoControllerTests()
    {
        _controller = new AdminCatalogosLegadoController(_senderMock.Object);
    }

    [Fact]
    public async Task ListCategorias_ReturnsOkWithData()
    {
        var data = new List<CatalogoCategoriaDto> { new(1, "General", 2) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListCatalogoCategoriasQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.ListCategorias(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ListClasificaciones_ReturnsOkWithData()
    {
        var data = new List<SeClasegDto> { new(1, "AB", "General") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeClasegQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.ListClasificaciones(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ListFormatosDocumento_ReturnsOkWithData()
    {
        var data = new List<SeFordocDto> { new(1, 2, 3, "Documento", 4, DateTime.UtcNow, 5, 1, 0, 1, "FMT") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeFordocQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.ListFormatosDocumento(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ListPlantillas_ReturnsOkWithData()
    {
        var data = new List<SeForplaDto> { new("PLA-01", "USR01", 2, "Plantilla", new byte[] { 1 }, "Sistema", null, ".docx", 8.5, 11.0) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeForplaQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.ListPlantillas(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task ListCorrelativos_ReturnsOkWithData()
    {
        var data = new List<SeCorforDto> { new("COR-01", 1, "Correlativo", DateTime.UtcNow) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeCorforQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.ListCorrelativos(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosLegadoController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Where(a => a.GetType() == typeof(AuthorizeAttribute))
            .ToList();

        attr.Should().ContainSingle();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosLegadoController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosLegadoController.ListCategorias), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetCategoria), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateCategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateCategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteCategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListSubcategorias), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetSubcategoria), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateSubcategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateSubcategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteSubcategoria), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListClasificaciones), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetClasificacion), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateClasificacion), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateClasificacion), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteClasificacion), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListFormasEnvio), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetFormaEnvio), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateFormaEnvio), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateFormaEnvio), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteFormaEnvio), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListFormatosDocumento), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetFormatoDocumento), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateFormatoDocumento), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateFormatoDocumento), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteFormatoDocumento), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListPlantillas), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetPlantilla), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreatePlantilla), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdatePlantilla), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeletePlantilla), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListCorrelativos), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetCorrelativo), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateCorrelativo), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateCorrelativo), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteCorrelativo), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.ListAccionesTarea), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.GetAccionTarea), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosLegadoController.CreateAccionTarea), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.UpdateAccionTarea), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosLegadoController.DeleteAccionTarea), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosLegadoController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}
