using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.Reportes.Commands.DescargarReporte;
using DocFlow.Application.Reportes.Commands.GenerarReporte;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Queries.GetReporte;
using DocFlow.Domain.Enums;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Reportes;

public class ReportesControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly Guid _reporteId = Guid.NewGuid();
    private readonly Guid _usuarioId = Guid.NewGuid();

    private ReportesController CreateController(string? role = "Usuario")
    {
        var controller = new ReportesController(_mediatorMock.Object);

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

    // ── POST /api/reportes ────────────────────────────────────────────────────

    [Fact]
    public async Task Generar_Should_Return_201_When_Valid_Request()
    {
        var request = new GenerarReporteRequestDto(
            TipoReporte.Correlativo,
            new FiltrosReporteDto { FechaInicio = new DateTime(2026, 1, 1) },
            FormatoExportacion.Pantalla);

        var expectedDto = new ReporteDto(
            _reporteId,
            "Correlativo",
            "{\"FechaInicio\":\"2026-01-01T00:00:00\"}",
            DateTime.UtcNow,
            _usuarioId,
            "Pantalla",
            null,
            new List<Dictionary<string, object>>());

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<GenerarReporteCommand>(c =>
                    c.Tipo == request.Tipo &&
                    c.Formato == request.Formato &&
                    c.GeneradoPorId == _usuarioId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedDto);

        var controller = CreateController();
        var result = await controller.Generar(request, CancellationToken.None);

        var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        createdResult.ActionName.Should().Be(nameof(ReportesController.GetById));
        createdResult.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(_reporteId);
        createdResult.Value.Should().BeEquivalentTo(expectedDto);
    }

    [Fact]
    public async Task Generar_Should_Return_400_When_Validation_Fails()
    {
        var request = new GenerarReporteRequestDto(
            TipoReporte.Correlativo,
            new FiltrosReporteDto(), // No filters → validation fail
            FormatoExportacion.Pantalla);

        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<GenerarReporteCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("Debe especificar al menos un filtro."));

        var controller = CreateController();
        var result = await controller.Generar(request, CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── GET /api/reportes/{id} ────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Should_Return_200_When_Report_Exists()
    {
        var expectedDto = new ReporteDto(
            _reporteId,
            "Correlativo",
            "{\"FechaInicio\":\"2026-01-01T00:00:00\"}",
            DateTime.UtcNow,
            _usuarioId,
            "Pantalla",
            null,
            null);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<GetReporteQuery>(q => q.Id == _reporteId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedDto);

        var controller = CreateController();
        var result = await controller.GetById(_reporteId, CancellationToken.None);

        var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
        var dto = okResult.Value.Should().BeOfType<ReporteDto>().Subject;
        dto.Id.Should().Be(_reporteId);
        dto.Tipo.Should().Be("Correlativo");
    }

    [Fact]
    public async Task GetById_Should_Return_404_When_Report_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<GetReporteQuery>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Reporte {_reporteId} no encontrado."));

        var controller = CreateController();
        var result = await controller.GetById(_reporteId, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /api/reportes/{id}/descargar?formato=excel|pdf ────────────────────

    [Fact]
    public async Task Descargar_Should_Return_File_When_Excel_Format()
    {
        var fileBytes = new byte[] { 0x50, 0x4B, 0x03, 0x04 }; // .xlsx magic

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<DescargarReporteCommand>(c =>
                    c.ReporteId == _reporteId &&
                    c.Formato == FormatoExportacion.Excel),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(fileBytes);

        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "excel", CancellationToken.None);

        var fileResult = result.Should().BeOfType<FileContentResult>().Subject;
        fileResult.ContentType.Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        fileResult.FileDownloadName.Should().Be($"reporte_{_reporteId}.xlsx");
        fileResult.FileContents.Should().BeEquivalentTo(fileBytes);
    }

    [Fact]
    public async Task Descargar_Should_Return_File_When_Pdf_Format()
    {
        var fileBytes = new byte[] { 0x25, 0x50, 0x44, 0x46 }; // %PDF

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<DescargarReporteCommand>(c =>
                    c.ReporteId == _reporteId &&
                    c.Formato == FormatoExportacion.PDF),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(fileBytes);

        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "pdf", CancellationToken.None);

        var fileResult = result.Should().BeOfType<FileContentResult>().Subject;
        fileResult.ContentType.Should().Be("application/pdf");
        fileResult.FileDownloadName.Should().Be($"reporte_{_reporteId}.pdf");
        fileResult.FileContents.Should().BeEquivalentTo(fileBytes);
    }

    [Fact]
    public async Task Descargar_Should_Return_400_When_Formato_Missing()
    {
        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "", CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Descargar_Should_Return_400_When_Formato_Invalid()
    {
        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "csv", CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Descargar_Should_Return_404_When_Report_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<DescargarReporteCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException($"Reporte {_reporteId} no encontrado."));

        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "pdf", CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Descargar_Should_Return_400_When_Validation_Fails_In_Handler()
    {
        _mediatorMock
            .Setup(m => m.Send(
                It.IsAny<DescargarReporteCommand>(),
                It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El formato de descarga debe ser Excel o PDF."));

        var controller = CreateController();
        var result = await controller.Descargar(_reporteId, "excel", CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── Authorization: [Authorize] at controller level ────────────────────────

    [Fact]
    public void Controller_Should_Have_Authorize_Attribute()
    {
        var attrs = typeof(ReportesController).GetCustomAttributes(typeof(AuthorizeAttribute), false);
        attrs.Should().NotBeEmpty("El controller debe tener [Authorize] a nivel de clase.");

        var authAttr = attrs.OfType<AuthorizeAttribute>().First();
        // No specific roles at controller level — all authenticated users can access
        authAttr.Roles.Should().BeNullOrEmpty();
    }

    [Fact]
    public void Endpoints_Without_Explicit_Auth_Should_Inherit_Controller_Authorize()
    {
        string[] methodsToCheck =
        [
            nameof(ReportesController.Generar),
            nameof(ReportesController.GetById),
            nameof(ReportesController.Descargar),
        ];

        foreach (var methodName in methodsToCheck)
        {
            var method = typeof(ReportesController).GetMethod(methodName);

            // Should NOT have AllowAnonymous
            method!.GetCustomAttributes(typeof(AllowAnonymousAttribute), false)
                .Should().BeEmpty($"{methodName} should not have [AllowAnonymous].");
        }
    }
}


