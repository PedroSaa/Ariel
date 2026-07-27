using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.RRHH.Commands.AsignarJornada;
using DocFlow.Application.RRHH.Commands.EliminarAsignacionJornada;
using DocFlow.Application.RRHH.Commands.FinalizarAsignacionJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetAsignacionJornada;
using DocFlow.Application.RRHH.Queries.GetAsignacionesJornada;
using DocFlow.Domain.Enums.RRHH;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class AsignacionesJornadaControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly AsignacionesJornadaController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("b2c3d4e5-f6a7-8901-bcde-f12345678901");
    private static readonly Guid SampleJornadaId = Guid.NewGuid();
    private static readonly Guid SampleDestinoId = Guid.NewGuid();

    public AsignacionesJornadaControllerTests()
    {
        _controller = new AsignacionesJornadaController(_mediatorMock.Object)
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

    private static AsignacionJornadaDto SampleDto(Guid? id = null) => new(
        id ?? Guid.NewGuid(),
        SampleJornadaId,
        "Jornada Estándar",
        NivelAsignacionJornada.Trabajador.ToString(),
        SampleDestinoId,
        "2026-01-01",
        null,
        SampleUserId,
        DateTime.UtcNow.ToString("o"),
        DateTime.UtcNow.ToString("o"));

    // ─── GET /api/jornadas/asignaciones ──────────────────────────────────────

    [Fact]
    public async Task List_Should_Return_200_With_Paginated_Response()
    {
        var response = new PaginatedAsignacionesJornadaResponse([], 0, 1, 1);
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAsignacionesJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.List(ct: CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    // ─── GET /api/jornadas/asignaciones/{id} ──────────────────────────────────

    [Fact]
    public async Task GetById_Should_Return_200_With_Dto()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAsignacionJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetById(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetById_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetAsignacionJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Asignación no encontrada."));

        var result = await _controller.GetById(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ─── POST /api/jornadas/asignaciones ─────────────────────────────────────

    [Fact]
    public async Task Asignar_Should_Return_201_With_Dto()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<AsignarJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var req = new AsignarJornadaRequest(
            SampleJornadaId, NivelAsignacionJornada.Trabajador, SampleDestinoId,
            new DateOnly(2026, 1, 1), null);

        var result = await _controller.Asignar(req, CancellationToken.None);

        result.Should().BeOfType<CreatedAtActionResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Asignar_Should_Return_422_When_ValidationException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<AsignarJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("Solapamiento detectado."));

        var req = new AsignarJornadaRequest(
            SampleJornadaId, NivelAsignacionJornada.Trabajador, SampleDestinoId,
            new DateOnly(2026, 1, 1), null);

        var result = await _controller.Asignar(req, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    [Fact]
    public async Task Asignar_Should_Return_422_When_ArgumentException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<AsignarJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("Fecha inválida."));

        var req = new AsignarJornadaRequest(
            SampleJornadaId, NivelAsignacionJornada.Trabajador, SampleDestinoId,
            new DateOnly(2026, 1, 1), null);

        var result = await _controller.Asignar(req, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    // ─── POST /api/jornadas/asignaciones/{id}/finalizar ──────────────────────

    [Fact]
    public async Task Finalizar_Should_Return_200_With_Dto()
    {
        var dto = SampleDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<FinalizarAsignacionJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var req = new FinalizarAsignacionRequest(new DateOnly(2026, 6, 30));
        var result = await _controller.Finalizar(dto.Id, req, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Finalizar_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<FinalizarAsignacionJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrada."));

        var req = new FinalizarAsignacionRequest(new DateOnly(2026, 6, 30));
        var result = await _controller.Finalizar(Guid.NewGuid(), req, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Finalizar_Should_Return_422_When_FechaHasta_Before_FechaDesde()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<FinalizarAsignacionJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("FechaHasta no puede ser anterior a FechaDesde."));

        var req = new FinalizarAsignacionRequest(new DateOnly(2025, 1, 1));
        var result = await _controller.Finalizar(Guid.NewGuid(), req, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>()
            .Which.Value.Should().BeEquivalentTo(new { mensaje = "FechaHasta no puede ser anterior a FechaDesde." });
    }

    // ─── DELETE /api/jornadas/asignaciones/{id} ───────────────────────────────

    [Fact]
    public async Task Eliminar_Should_Return_204()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EliminarAsignacionJornadaCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.FromResult(MediatR.Unit.Value));

        var result = await _controller.Eliminar(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public async Task Eliminar_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EliminarAsignacionJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrada."));

        var result = await _controller.Eliminar(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }
}
