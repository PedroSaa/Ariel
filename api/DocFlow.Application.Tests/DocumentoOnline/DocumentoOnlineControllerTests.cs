using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.Documentos.Online.Commands.ExportDocumentoOnlinePdf;
using DocFlow.Application.Documentos.Online.Commands.RestoreVersion;
using DocFlow.Application.Documentos.Online.Commands.SaveDocumentoOnline;
using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Application.Documentos.Online.Queries.GetCurrentDocumentoOnline;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineConfig;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineFields;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineVersions;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Primitives;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline;

public class DocumentoOnlineControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Mock<IOnlyOfficeJwtService> _jwtServiceMock = new();
    private readonly Mock<IDocumentoOnlineRepository> _onlineRepoMock = new();
    private readonly Mock<IHttpClientFactory> _httpClientFactoryMock = new();
    private readonly Mock<IConfiguration> _configMock = new();

    private readonly Guid _documentoId = Guid.NewGuid();
    private readonly Guid _usuarioId = Guid.NewGuid();

    private DocumentoOnlineController CreateController(string? role = "Usuario")
    {
        _configMock.Setup(c => c["OnlyOffice:DocumentServerUrl"])
            .Returns("https://onlyoffice.example.com");

        var controller = new DocumentoOnlineController(
            _mediatorMock.Object,
            _jwtServiceMock.Object,
            _onlineRepoMock.Object,
            _httpClientFactoryMock.Object,
            _configMock.Object);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _usuarioId.ToString()),
        };
        if (role is not null)
            claims.Add(new Claim(ClaimTypes.Role, role));

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth")),
                Request = { Scheme = "https", Host = new HostString("localhost:5000") },
            },
        };

        return controller;
    }

    // ── GET /online (current state) ──────────────────────────────────────────

    [Fact]
    public async Task GetCurrent_Should_Return_200_When_DocumentoOnline_Exists()
    {
        var dto = new DocumentoOnlineResponseDto
        {
            Estado = "Borrador",
            VersionActual = 0,
        };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCurrentDocumentoOnlineQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var controller = CreateController();
        var result = await controller.GetCurrent(_documentoId, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var body = okResult.Value.Should().BeOfType<DocumentoOnlineResponseDto>().Subject;
        body.Estado.Should().Be("Borrador");
        body.VersionActual.Should().Be(0);
        // EditorUrl should be wired from config
        body.EditorUrl.Should().Be("https://onlyoffice.example.com");
    }

    [Fact]
    public async Task GetCurrent_Should_Return_404_When_DocumentoOnline_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetCurrentDocumentoOnlineQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No existe DocumentoOnline."));

        var controller = CreateController();
        var result = await controller.GetCurrent(_documentoId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /online/config ───────────────────────────────────────────────────

    [Fact]
    public async Task GetConfig_Should_Return_200_With_Wired_Urls()
    {
        var dto = new DocumentoOnlineConfigDto
        {
            DocumentoOnlineId = Guid.NewGuid(),
            DocumentoId = _documentoId,
            EditorKey = "key_0",
            Permissions = "edit",
            VersionActual = 0,
            Estado = "Borrador",
        };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetDocumentoOnlineConfigQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var controller = CreateController();
        var result = await controller.GetConfig(_documentoId, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var config = okResult.Value.Should().BeOfType<DocumentoOnlineConfigDto>().Subject;
        config.EditorUrl.Should().Be("https://onlyoffice.example.com");
        config.DocumentUrl.Should().NotBeNullOrEmpty();
        config.CallbackUrl.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task GetConfig_Should_Return_404_When_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetDocumentoOnlineConfigQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrado."));

        var controller = CreateController();
        var result = await controller.GetConfig(_documentoId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /online/callback ────────────────────────────────────────────────

    [Fact]
    public async Task Callback_Should_Return_401_When_Jwt_Invalid()
    {
        _jwtServiceMock
            .Setup(j => j.ValidateToken("bad-token"))
            .Returns(false);

        var controller = CreateController();
        controller.ControllerContext.HttpContext.Request.Body = new MemoryStream();

        var callback = new OnlyOfficeCallbackRequest("key_0", 2, Token: "bad-token");
        var result = await controller.Callback(_documentoId, callback, CancellationToken.None);

        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Fact]
    public async Task Callback_Should_Return_400_When_Key_Is_Missing()
    {
        var controller = CreateController();
        controller.ControllerContext.HttpContext.Request.Body = new MemoryStream();

        var callback = new OnlyOfficeCallbackRequest("", 2);
        var result = await controller.Callback(_documentoId, callback, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Callback_Should_Return_404_When_DocumentoOnline_Not_Found()
    {
        _jwtServiceMock.Setup(j => j.ValidateToken(It.IsAny<string>())).Returns(true);
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var controller = CreateController();
        controller.ControllerContext.HttpContext.Request.Body = new MemoryStream();

        var callback = new OnlyOfficeCallbackRequest(
            $"{Guid.NewGuid()}_0", 2, Token: "valid-token");
        var result = await controller.Callback(_documentoId, callback, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /online/versions ─────────────────────────────────────────────────

    [Fact]
    public async Task GetVersions_Should_Return_200_With_Ordered_List()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), _documentoId, "Plantillas/OFI.docx");
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var versiones = new List<VersionDocumentoOnlineDto>
        {
            new() { VersionNumero = 2, CreadoPor = "Admin" },
            new() { VersionNumero = 1, CreadoPor = "Usuario" },
        };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetDocumentoOnlineVersionsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(versiones);

        var controller = CreateController();
        var result = await controller.GetVersions(_documentoId, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var list = okResult.Value.Should().BeAssignableTo<IReadOnlyList<VersionDocumentoOnlineDto>>().Subject;
        list.Should().HaveCount(2);
        list[0].VersionNumero.Should().Be(2);
    }

    [Fact]
    public async Task GetVersions_Should_Return_404_When_DocumentoOnline_Not_Found()
    {
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var controller = CreateController();
        var result = await controller.GetVersions(_documentoId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /online/versions/{v}/restore ────────────────────────────────────

    [Fact]
    public async Task RestoreVersion_As_Admin_Should_Return_200()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), _documentoId, "Plantillas/OFI.docx");
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var dto = new RestoreResultDto { Success = true, VersionRestaurada = 1 };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<RestoreVersionCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var controller = CreateController(role: "Administrador");
        var result = await controller.RestoreVersion(_documentoId, 1, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task RestoreVersion_As_Usuario_Should_Return_403()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), _documentoId, "Plantillas/OFI.docx");
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var controller = CreateController(role: "Usuario");

        // Simulate [Authorize(Roles = "Administrador")] by checking User claims
        var isAdmin = controller.HttpContext.User.IsInRole("Administrador");
        isAdmin.Should().BeFalse();

        // The [Authorize(Roles = "Administrador")] attribute on the action
        // is enforced by the ASP.NET Core middleware, not by our direct call.
        // We verify the attribute is present via reflection.
        var method = typeof(DocumentoOnlineController).GetMethod(nameof(DocumentoOnlineController.RestoreVersion));
        var attrs = method!.GetCustomAttributes(typeof(AuthorizeAttribute), false);
        var authAttr = attrs.OfType<AuthorizeAttribute>().FirstOrDefault();
        authAttr.Should().NotBeNull();
        authAttr!.Roles.Should().Be("Administrador");
    }

    [Fact]
    public async Task RestoreVersion_Should_Return_404_When_DocumentoOnline_Not_Found()
    {
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var controller = CreateController(role: "Administrador");
        var result = await controller.RestoreVersion(_documentoId, 1, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /online/export ──────────────────────────────────────────────────

    [Fact]
    public async Task ExportPdf_Should_Return_200_With_Pdf_ContentType()
    {
        var online = DocumentoOnline.Crear(Guid.NewGuid(), _documentoId, "Plantillas/OFI.docx");
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var pdfBytes = new byte[] { 0x25, 0x50, 0x44, 0x46 }; // %PDF
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ExportDocumentoOnlinePdfCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((pdfBytes, "documento_export.pdf"));

        var controller = CreateController();
        var result = await controller.ExportPdf(_documentoId, CancellationToken.None);

        var fileResult = result.Should().BeOfType<FileContentResult>().Subject;
        fileResult.ContentType.Should().Be("application/pdf");
        fileResult.FileDownloadName.Should().Be("documento_export.pdf");
        fileResult.FileContents.Should().BeEquivalentTo(pdfBytes);
    }

    [Fact]
    public async Task ExportPdf_Should_Return_404_When_DocumentoOnline_Not_Found()
    {
        _onlineRepoMock
            .Setup(r => r.GetByDocumentoIdAsync(_documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var controller = CreateController();
        var result = await controller.ExportPdf(_documentoId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /online/fields ───────────────────────────────────────────────────

    [Fact]
    public async Task GetFields_Should_Return_200_With_5_Fields()
    {
        var fields = new List<CampoDinamicoDto>
        {
            new() { Nombre = "fecha", Valor = "13/05/2026", Tipo = "fecha" },
            new() { Nombre = "numeroDocumento", Valor = "DOC-001", Tipo = "texto" },
            new() { Nombre = "remitente", Valor = "Test", Tipo = "texto" },
            new() { Nombre = "destinatario", Valor = "Dest", Tipo = "texto" },
            new() { Nombre = "formato", Valor = "OFI", Tipo = "texto" },
        };
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetDocumentoOnlineFieldsQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(fields);

        var controller = CreateController();
        var result = await controller.GetFields(_documentoId, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var list = okResult.Value.Should().BeAssignableTo<IReadOnlyList<CampoDinamicoDto>>().Subject;
        list.Should().HaveCount(5);
        list[0].Nombre.Should().Be("fecha");
    }

    [Fact]
    public async Task GetFields_Should_Return_404_When_Documento_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetDocumentoOnlineFieldsQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Documento no encontrado."));

        var controller = CreateController();
        var result = await controller.GetFields(_documentoId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── Authorization: [Authorize] at controller level ───────────────────────

    [Fact]
    public void Controller_Should_Have_Authorize_Attribute()
    {
        var attrs = typeof(DocumentoOnlineController).GetCustomAttributes(typeof(AuthorizeAttribute), false);
        attrs.Should().NotBeEmpty("El controller debe tener [Authorize] a nivel de clase.");

        var authAttr = attrs.OfType<AuthorizeAttribute>().First();
        // No specific roles at controller level — all authenticated users can access
        authAttr.Roles.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Callback_Endpoint_Should_Have_AllowAnonymous()
    {
        var method = typeof(DocumentoOnlineController).GetMethod(nameof(DocumentoOnlineController.Callback));
        var attrs = method!.GetCustomAttributes(typeof(AllowAnonymousAttribute), false);
        attrs.Should().NotBeEmpty("El endpoint de callback debe tener [AllowAnonymous].");
    }

    [Fact]
    public void RestoreVersion_Endpoint_Should_Require_Administrador_Role()
    {
        var method = typeof(DocumentoOnlineController).GetMethod(nameof(DocumentoOnlineController.RestoreVersion));
        var attrs = method!.GetCustomAttributes(typeof(AuthorizeAttribute), false);
        var authAttr = attrs.OfType<AuthorizeAttribute>().FirstOrDefault();

        authAttr.Should().NotBeNull("El endpoint de restauración debe tener [Authorize(Roles = \"Administrador\")].");
        authAttr!.Roles.Should().Be("Administrador");
    }

    [Fact]
    public void Endpoints_Without_Explicit_Auth_Should_Inherit_Controller_Authorize()
    {
        // Endpoints that should NOT have their own [Authorize] or [AllowAnonymous]
        // and thus inherit [Authorize] from the controller.
        string[] methodsToCheck =
        [
            nameof(DocumentoOnlineController.GetCurrent),
            nameof(DocumentoOnlineController.GetConfig),
            nameof(DocumentoOnlineController.GetVersions),
            nameof(DocumentoOnlineController.ExportPdf),
            nameof(DocumentoOnlineController.GetFields),
        ];

        foreach (var methodName in methodsToCheck)
        {
            var method = typeof(DocumentoOnlineController).GetMethod(methodName);

            // Should NOT have AllowAnonymous
            method!.GetCustomAttributes(typeof(AllowAnonymousAttribute), false)
                .Should().BeEmpty($"{methodName} should not have [AllowAnonymous].");

            // May or may not have its own Authorize; that's OK as long as it doesn't have AllowAnonymous
        }
    }
}
