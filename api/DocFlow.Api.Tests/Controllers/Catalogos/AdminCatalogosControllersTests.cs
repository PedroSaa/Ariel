using System.Reflection;
using DocFlow.Api.Controllers.Catalogos;
using DocFlow.Api.Filters;
using DocFlow.Application.Admin.CatalogosLegado.Commands.ActualizarCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoCategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearCatalogoSubcategoria;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeCorfor;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeFordoc;
using DocFlow.Application.Admin.CatalogosLegado.Commands.CrearSeForpla;
using DocFlow.Application.Admin.CatalogosLegado.DTOs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.GetSeForplaPdf;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListCatalogoCategorias;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListCatalogoSubcategorias;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeClaseg;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeCorfors;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFordocs;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeForplas;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeFormaEnvio;
using DocFlow.Application.Admin.CatalogosLegado.Queries.ListSeTiptar;
using DocFlow.Application.Common.Authorization;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers.Catalogos;

public class AdminCatalogosCategoriasControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosCategoriasController _controller;

    public AdminCatalogosCategoriasControllerTests()
    {
        _controller = new AdminCatalogosCategoriasController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<CatalogoCategoriaDto> { new(1, "General", 2) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListCatalogoCategoriasQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosCategoriasController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Where(a => a.GetType() == typeof(AuthorizeAttribute))
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosCategoriasController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosCategoriasController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosCategoriasController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosCategoriasController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosCategoriasController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosCategoriasController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosCategoriasController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosSubcategoriasControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosSubcategoriasController _controller;

    public AdminCatalogosSubcategoriasControllerTests()
    {
        _controller = new AdminCatalogosSubcategoriasController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<CatalogoSubcategoriaDto> { new(1, "General", 2, "Sub", null) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListCatalogoSubcategoriasQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(null, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosSubcategoriasController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .Where(a => a.GetType() == typeof(AuthorizeAttribute))
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosSubcategoriasController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosSubcategoriasController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosSubcategoriasController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosSubcategoriasController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosSubcategoriasController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosSubcategoriasController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosSubcategoriasController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosClasificacionesControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosClasificacionesController _controller;

    public AdminCatalogosClasificacionesControllerTests()
    {
        _controller = new AdminCatalogosClasificacionesController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeClasegDto> { new(1, "AB", "General") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeClasegQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosClasificacionesController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosClasificacionesController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosClasificacionesController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosClasificacionesController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosClasificacionesController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosClasificacionesController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosClasificacionesController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosClasificacionesController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosFormasEnvioControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosFormasEnvioController _controller;

    public AdminCatalogosFormasEnvioControllerTests()
    {
        _controller = new AdminCatalogosFormasEnvioController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeFormaEnvioDto> { new(1, "Correo") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeFormaEnvioQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosFormasEnvioController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosFormasEnvioController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosFormasEnvioController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosFormasEnvioController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosFormasEnvioController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosFormasEnvioController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosFormasEnvioController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosFormasEnvioController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosFormatosDocumentoControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosFormatosDocumentoController _controller;

    public AdminCatalogosFormatosDocumentoControllerTests()
    {
        _controller = new AdminCatalogosFormatosDocumentoController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeFordocDto> { new(1, 2, 3, "Documento", 4, DateTime.UtcNow, 5, 1, 0, 1, "FMT") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeFordocQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosFormatosDocumentoController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosFormatosDocumentoController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosFormatosDocumentoController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosFormatosDocumentoController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosFormatosDocumentoController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosFormatosDocumentoController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosFormatosDocumentoController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosFormatosDocumentoController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosPlantillasControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosPlantillasController _controller;

    public AdminCatalogosPlantillasControllerTests()
    {
        _controller = new AdminCatalogosPlantillasController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeForplaDto> { new("PLA-01", "USR01", 2, "Plantilla", new byte[] { 1 }, "Sistema", null, ".docx", 8.5, 11.0) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeForplaQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task GetPdf_ReturnsFileContentResult()
    {
        _senderMock
            .Setup(x => x.Send(It.IsAny<GetSeForplaPdfQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((new byte[] { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31 }, "Plantilla.pdf"));

        var result = await _controller.GetPdf("PLA-01", CancellationToken.None);

        result.Should().BeOfType<FileContentResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosPlantillasController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosPlantillasController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosPlantillasController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosPlantillasController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosPlantillasController.GetPdf), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosPlantillasController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosPlantillasController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosPlantillasController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosPlantillasController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosCorrelativosControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosCorrelativosController _controller;

    public AdminCatalogosCorrelativosControllerTests()
    {
        _controller = new AdminCatalogosCorrelativosController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeCorforDto> { new("COR-01", 1, "Correlativo", DateTime.UtcNow) };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeCorforQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosCorrelativosController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosCorrelativosController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosCorrelativosController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosCorrelativosController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosCorrelativosController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosCorrelativosController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosCorrelativosController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosCorrelativosController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}

public class AdminCatalogosAccionesTareaControllerTests
{
    private readonly Mock<ISender> _senderMock = new();
    private readonly AdminCatalogosAccionesTareaController _controller;

    public AdminCatalogosAccionesTareaControllerTests()
    {
        _controller = new AdminCatalogosAccionesTareaController(_senderMock.Object);
    }

    [Fact]
    public async Task List_ReturnsOkWithData()
    {
        var data = new List<SeTiptarDto> { new("ACC-01", "Obs", "Desc") };
        _senderMock.Setup(x => x.Send(It.IsAny<ListSeTiptarQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(data);

        var result = await _controller.List(CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_Without_RoleRestriction()
    {
        var attr = typeof(AdminCatalogosAccionesTareaController)
            .GetCustomAttributes(inherit: true)
            .OfType<AuthorizeAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
        attr[0].Roles.Should().BeNullOrWhiteSpace();
    }

    [Fact]
    public void Controller_Should_Have_RequireMfaAttribute()
    {
        var attr = typeof(AdminCatalogosAccionesTareaController)
            .GetCustomAttributes(typeof(RequireMfaAttribute), inherit: true)
            .Cast<RequireMfaAttribute>()
            .ToList();

        attr.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(nameof(AdminCatalogosAccionesTareaController.List), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosAccionesTareaController.GetById), "admin.catalogos.ver")]
    [InlineData(nameof(AdminCatalogosAccionesTareaController.Create), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosAccionesTareaController.Update), "admin.catalogos.editar")]
    [InlineData(nameof(AdminCatalogosAccionesTareaController.Delete), "admin.catalogos.editar")]
    public void Actions_Should_Have_HasPermissionAttribute(string actionName, string expectedPermission)
    {
        var method = typeof(AdminCatalogosAccionesTareaController).GetMethod(actionName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        var attr = method!
            .GetCustomAttributes(typeof(HasPermissionAttribute), inherit: true)
            .Cast<HasPermissionAttribute>()
            .FirstOrDefault();

        attr.Should().NotBeNull();
        attr!.Policy.Should().Be($"Permission:{expectedPermission}");
    }
}
