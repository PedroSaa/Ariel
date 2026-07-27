using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.RRHH.Commands.ActualizarJornada;
using DocFlow.Application.RRHH.Commands.CambiarEstadoJornada;
using DocFlow.Application.RRHH.Commands.CrearJornada;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetJornada;
using DocFlow.Application.RRHH.Queries.ListJornadas;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class JornadasControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly JornadasController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

    public JornadasControllerTests()
    {
        _controller = new JornadasController(_mediatorMock.Object)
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

    private static JornadaDto SampleJornadaDto() => new(
        Guid.NewGuid(),
        "Jornada Estándar",
        null,
        true,
        5,
        44.0,
        SampleUserId,
        DateTime.UtcNow.ToString("o"),
        DateTime.UtcNow.ToString("o"),
        []);

    // ─── GET /api/jornadas ────────────────────────────────────────────────────

    [Fact]
    public async Task List_Should_Return_200_With_Paginated_Response()
    {
        var response = new PaginatedJornadasResponse([], 0, 1, 1);
        _mediatorMock.Setup(m => m.Send(It.IsAny<ListJornadasQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.List(ct: CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    // ─── GET /api/jornadas/{id} ───────────────────────────────────────────────

    [Fact]
    public async Task GetById_Should_Return_200_With_Dto()
    {
        var dto = SampleJornadaDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetById(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetById_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Jornada no encontrada."));

        var result = await _controller.GetById(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ─── POST /api/jornadas ───────────────────────────────────────────────────

    [Fact]
    public async Task Crear_Should_Return_201_With_Dto()
    {
        var dto = SampleJornadaDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var req = new CrearJornadaRequest("Jornada Estándar", null, 5);

        var result = await _controller.Crear(req, CancellationToken.None);

        result.Should().BeOfType<CreatedAtActionResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Crear_Should_Return_422_When_ValidationException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("Nombre requerido."));

        var req = new CrearJornadaRequest("", null, 0);
        var result = await _controller.Crear(req, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    // ─── PUT /api/jornadas/{id} ───────────────────────────────────────────────

    [Fact]
    public async Task Actualizar_Should_Return_200_With_Dto()
    {
        var dto = SampleJornadaDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActualizarJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var req = new ActualizarJornadaRequest("Jornada Actualizada", null, 10, []);
        var result = await _controller.Actualizar(dto.Id, req, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Actualizar_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActualizarJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrada."));

        var req = new ActualizarJornadaRequest("x", null, 0, []);
        var result = await _controller.Actualizar(Guid.NewGuid(), req, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ─── POST /api/jornadas/{id}/estado ──────────────────────────────────────

    [Fact]
    public async Task CambiarEstado_Should_Return_200_With_Dto()
    {
        var dto = SampleJornadaDto() with { Activa = false };
        _mediatorMock.Setup(m => m.Send(It.IsAny<CambiarEstadoJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var req = new CambiarEstadoJornadaRequest(false);
        var result = await _controller.CambiarEstado(dto.Id, req, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task CambiarEstado_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CambiarEstadoJornadaCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrada."));

        var req = new CambiarEstadoJornadaRequest(true);
        var result = await _controller.CambiarEstado(Guid.NewGuid(), req, CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }
}
