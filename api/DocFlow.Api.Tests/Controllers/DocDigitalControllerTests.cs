using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.DocDigital.Commands.EnviarDocDigital;
using DocFlow.Application.DocDigital.Commands.RefreshTracking;
using DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;
using DocFlow.Application.DocDigital.DTOs;
using DocFlow.Application.DocDigital.Queries.GetDocDigitalBandeja;
using DocFlow.Application.DocDigital.Queries.GetDocDigitalPdf;
using DocFlow.Application.DocDigital.Queries.ListDocDigitalDocumentos;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class DocDigitalControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly DocDigitalController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
    private static readonly Guid SampleDocumentoId = Guid.Parse("11111111-1111-1111-1111-111111111111");

    public DocDigitalControllerTests()
    {
        _controller = new DocDigitalController(_mediatorMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, SampleUserId.ToString())
                    }))
                }
            }
        };
    }

    // ── GET /api/docdigital/bandeja ──

    [Fact]
    public async Task Bandeja_Should_Return_200_With_Inbox_Items()
    {
        var items = new List<DocDigitalBandejaItemDto>
        {
            new("DOC-001", "Cite-2025-001", "Ministerio de Hacienda", "2025-01-15")
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetDocDigitalBandejaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        var result = await _controller.Bandeja(CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(items);
    }

    // ── GET /api/docdigital/documentos ──

    [Fact]
    public async Task ListDocumentos_Should_Return_200_With_Paginated_Results()
    {
        var dtos = new List<DocDigitalDocumentoDto>
        {
            new(SampleDocumentoId, Guid.NewGuid(), "DOC-001", "Cite-2025-001",
                "Pendiente", DateTime.UtcNow)
        };
        var response = new PaginatedDocDigitalResponse(dtos, 1, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListDocDigitalDocumentosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListDocumentos(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task ListDocumentos_Should_Return_200_With_Empty_List()
    {
        var response = new PaginatedDocDigitalResponse(Array.Empty<DocDigitalDocumentoDto>(), 0, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListDocDigitalDocumentosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListDocumentos(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    // ── POST /api/docdigital/registrar ──

    [Fact]
    public async Task Registrar_Should_Return_201_With_DocDigitalDocumentoDto()
    {
        var dto = new DocDigitalDocumentoDto(
            Guid.NewGuid(), SampleDocumentoId, "DOC-001", "Cite-2025-001",
            "Pendiente", DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Registrar(
            new RegistrarDocDigitalRequest("DOC-001", "Cite-2025-001",
                "Ministerio de Hacienda", "Notificación Oficial"),
            CancellationToken.None);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(DocDigitalController.GetPdf));
        created.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(dto.DocumentoId);
        created.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Registrar_Should_Return_400_When_Validation_Fails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El DocDigitalId es obligatorio."));

        var result = await _controller.Registrar(
            new RegistrarDocDigitalRequest("", "", "", ""),
            CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    [Fact]
    public async Task Registrar_Should_Return_409_When_Duplicate()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(
                "El documento con DocDigitalId 'DOC-001' ya fue registrado."));

        var result = await _controller.Registrar(
            new RegistrarDocDigitalRequest("DOC-001", "Cite-2025-001",
                "Ministerio de Hacienda", "Notificación Oficial"),
            CancellationToken.None);

        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().NotBeNull();
    }

    // ── POST /api/docdigital/enviar ──

    [Fact]
    public async Task Enviar_Should_Return_200_With_DocDigitalDocumentoDto()
    {
        var dto = new DocDigitalDocumentoDto(
            Guid.NewGuid(), SampleDocumentoId, "DOC-001", "Cite-2025-001",
            "Entregado", DateTime.UtcNow);

        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Enviar(
            new EnviarDocDigitalRequest(SampleDocumentoId), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Enviar_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Documento no encontrado."));

        var result = await _controller.Enviar(
            new EnviarDocDigitalRequest(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Enviar_Should_Return_422_When_No_Firma()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(
                "El documento requiere firma antes de ser enviado a DocDigital."));

        var result = await _controller.Enviar(
            new EnviarDocDigitalRequest(SampleDocumentoId), CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    [Fact]
    public async Task Enviar_Should_Return_409_When_Already_Sent()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(
                "El documento ya fue enviado a DocDigital (estado actual: Entregado)."));

        var result = await _controller.Enviar(
            new EnviarDocDigitalRequest(SampleDocumentoId), CancellationToken.None);

        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Enviar_Should_Return_400_When_Validation_Fails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El DocumentoId es obligatorio."));

        var result = await _controller.Enviar(
            new EnviarDocDigitalRequest(Guid.Empty), CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── GET /api/docdigital/documentos/{id}/pdf ──

    [Fact]
    public async Task GetPdf_Should_Return_200_With_Pdf_File()
    {
        var pdfStream = new MemoryStream(new byte[] { 0x25, 0x50, 0x44, 0x46 }); // %PDF

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetDocDigitalPdfQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(pdfStream);

        var result = await _controller.GetPdf(SampleDocumentoId, CancellationToken.None);

        var file = result.Should().BeOfType<FileStreamResult>().Subject;
        file.ContentType.Should().Be("application/pdf");
        file.FileDownloadName.Should().Be($"docdigital-{SampleDocumentoId}.pdf");
    }

    [Fact]
    public async Task GetPdf_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetDocDigitalPdfQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Stream?)null);

        var result = await _controller.GetPdf(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /api/docdigital/tracking/refresh ──

    [Fact]
    public async Task RefreshTracking_Should_Return_200_For_Single_Document()
    {
        var refreshResult = new RefreshTrackingResult(1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<RefreshTrackingCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshResult);

        var result = await _controller.RefreshTracking(
            new RefreshTrackingRequest(SampleDocumentoId), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(refreshResult);
    }

    [Fact]
    public async Task RefreshTracking_Should_Return_200_For_Bulk()
    {
        var refreshResult = new RefreshTrackingResult(3);

        _mediatorMock.Setup(m => m.Send(It.IsAny<RefreshTrackingCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshResult);

        var result = await _controller.RefreshTracking(null, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(refreshResult);
    }

    [Fact]
    public async Task RefreshTracking_Should_Return_400_When_Validation_Fails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<RefreshTrackingCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El DocumentoId no puede estar vacío."));

        var result = await _controller.RefreshTracking(
            new RefreshTrackingRequest(Guid.Empty), CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── Complete ciclo: Bandeja → Registrar → Enviar → Refresh (integration-style) ──

    [Fact]
    public async Task FullCycle_Bandeja_Registrar_Enviar_Refresh_Should_All_Succeed()
    {
        // 1. Bandeja
        var bandejaItems = new List<DocDigitalBandejaItemDto>
        {
            new("DOC-CYCLE-001", "Cite-Cycle-001", "Ministerio de Hacienda", "2025-06-01")
        };
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetDocDigitalBandejaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(bandejaItems);

        var bandejaResult = await _controller.Bandeja(CancellationToken.None);
        bandejaResult.Should().BeOfType<OkObjectResult>();

        // 2. Registrar
        var dto = new DocDigitalDocumentoDto(
            Guid.NewGuid(), SampleDocumentoId, "DOC-CYCLE-001", "Cite-Cycle-001",
            "Pendiente", DateTime.UtcNow);
        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var registrarResult = await _controller.Registrar(
            new RegistrarDocDigitalRequest("DOC-CYCLE-001", "Cite-Cycle-001",
                "Ministerio de Hacienda", "Notificación Ciclo"),
            CancellationToken.None);
        registrarResult.Should().BeOfType<CreatedAtActionResult>();

        // 3. Enviar
        var enviadoDto = dto with { Estado = "Entregado", FechaUltimaActualizacion = DateTime.UtcNow };
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarDocDigitalCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(enviadoDto);

        var enviarResult = await _controller.Enviar(
            new EnviarDocDigitalRequest(SampleDocumentoId), CancellationToken.None);
        enviarResult.Should().BeOfType<OkObjectResult>();

        // 4. Refresh tracking
        var refreshResult = new RefreshTrackingResult(1);
        _mediatorMock.Setup(m => m.Send(It.IsAny<RefreshTrackingCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshResult);

        var trackingResult = await _controller.RefreshTracking(
            new RefreshTrackingRequest(SampleDocumentoId), CancellationToken.None);
        var ok = trackingResult.Should().BeOfType<OkObjectResult>().Subject;
        ((RefreshTrackingResult)ok.Value!).DocumentosActualizados.Should().Be(1);
    }
}
