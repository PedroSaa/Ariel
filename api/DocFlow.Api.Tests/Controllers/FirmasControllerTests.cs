using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.Firmas.Commands.SolicitarFirma;
using DocFlow.Application.Firmas.Commands.ValidarFirma;
using DocFlow.Application.Firmas.DTOs;
using DocFlow.Application.Firmas.Queries.GetFirmaTicket;
using Microsoft.AspNetCore.Http;
using DocFlow.Application.Firmas.Queries.GetHistorialFirmas;
using DocFlow.Domain.Enums;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class FirmasControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly FirmasController _controller;

    public FirmasControllerTests()
    {
        _controller = new FirmasController(_mediatorMock.Object);
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }))
            }
        };
    }

    // ── POST /tickets ──

    [Fact]
    public async Task SolicitarFirma_Should_Return_201_With_Response()
    {
        var response = SampleSolicitarResponse();
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SolicitarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.SolicitarFirma(
            new SolicitarFirmaRequest(Guid.NewGuid()), CancellationToken.None);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(FirmasController.GetTicket));
        created.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task SolicitarFirma_Should_Return_404_When_Documento_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SolicitarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Documento no encontrado."));

        var result = await _controller.SolicitarFirma(
            new SolicitarFirmaRequest(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task SolicitarFirma_Should_Return_409_When_Active_Ticket_Exists()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SolicitarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Ya existe un ticket de firma activo para este documento."));

        var result = await _controller.SolicitarFirma(
            new SolicitarFirmaRequest(Guid.NewGuid()), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task SolicitarFirma_Should_Return_400_When_Validation_Fails()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<SolicitarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("DocumentoId es requerido."));

        var result = await _controller.SolicitarFirma(
            new SolicitarFirmaRequest(Guid.Empty), CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── GET /tickets/{id} ──

    [Fact]
    public async Task GetTicket_Should_Return_200_With_Dto()
    {
        var dto = SampleDetalleDto();
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetFirmaTicketQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetTicket(dto.Id, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetTicket_Should_Return_404_When_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetFirmaTicketQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Ticket no encontrado."));

        var result = await _controller.GetTicket(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST /tickets/{id}/validate ──

    [Fact]
    public async Task ValidarFirma_Should_Return_200_With_Updated_Dto()
    {
        var dto = SampleDetalleDto(estado: "Firmado");
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ValidarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.ValidarFirma(dto.Id, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task ValidarFirma_Should_Return_404_When_Ticket_Not_Found()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ValidarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Ticket no encontrado."));

        var result = await _controller.ValidarFirma(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task ValidarFirma_Should_Return_422_When_Ticket_Not_Validable()
    {
        _mediatorMock
            .Setup(m => m.Send(It.IsAny<ValidarFirmaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Ticket no puede ser validado en su estado actual."));

        var result = await _controller.ValidarFirma(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    // ── GET /historial ──

    [Fact]
    public async Task GetHistorial_Should_Return_200_With_Paged_Result()
    {
        var paged = new PagedResult<FirmaTicketResumenDto>(
            Items: new List<FirmaTicketResumenDto>
            {
                new(
                    Id: Guid.NewGuid(),
                    DocumentoId: Guid.NewGuid(),
                    DocumentoNumero: "REC-2026-0001",
                    Estado: "Pendiente",
                    SolicitadoPor: Guid.NewGuid(),
                    FechaSolicitud: DateTime.UtcNow,
                    FechaValidacion: null)
            },
            TotalCount: 1,
            PageNumber: 1,
            PageSize: 20);

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetHistorialFirmasQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(paged);

        var result = await _controller.GetHistorial(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(paged);
    }

    [Fact]
    public async Task GetHistorial_Should_Return_200_With_Empty_List()
    {
        var paged = new PagedResult<FirmaTicketResumenDto>(
            Items: Array.Empty<FirmaTicketResumenDto>(),
            TotalCount: 0,
            PageNumber: 1,
            PageSize: 20);

        _mediatorMock
            .Setup(m => m.Send(It.IsAny<GetHistorialFirmasQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(paged);

        var result = await _controller.GetHistorial(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(paged);
    }

    [Fact]
    public async Task GetHistorial_Should_Pass_Estado_Filter_When_Provided()
    {
        var paged = new PagedResult<FirmaTicketResumenDto>(
            Items: Array.Empty<FirmaTicketResumenDto>(),
            TotalCount: 0,
            PageNumber: 1,
            PageSize: 20);

        _mediatorMock
            .Setup(m => m.Send(
                It.Is<GetHistorialFirmasQuery>(q => q.Estado == EstadoFirma.Firmado),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(paged);

        var result = await _controller.GetHistorial(
            estado: "Firmado", ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(paged);
    }

    // ── Helpers ──

    private static SolicitarFirmaResponse SampleSolicitarResponse() =>
        new(
            TicketId: Guid.NewGuid(),
            DocumentoId: Guid.NewGuid(),
            ExternalTicketId: "ext-ticket-001",
            Estado: "Pendiente",
            FechaSolicitud: DateTime.UtcNow);

    private static FirmaTicketDetalleDto SampleDetalleDto(string estado = "Pendiente") =>
        new(
            Id: Guid.NewGuid(),
            DocumentoId: Guid.NewGuid(),
            ExternalTicketId: "ext-ticket-001",
            Estado: estado,
            SolicitadoPor: Guid.NewGuid(),
            SolicitadoPorNombre: "Juan Pérez",
            FechaSolicitud: DateTime.UtcNow,
            FechaValidacion: estado == "Firmado" ? DateTime.UtcNow : null,
            Observacion: null,
            DocumentoNumero: "REC-2026-0001",
            DocumentoEstado: "EnProceso");
}
