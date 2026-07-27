using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetResumenEquipoJornada;
using DocFlow.Application.RRHH.Queries.GetResumenJornadaDiaria;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class JornadaCumplimientoControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly JornadaCumplimientoController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("aaaaaaaa-bbbb-cccc-dddd-eeeeeeeeeeee");
    private static readonly Guid SampleDeptId = Guid.NewGuid();

    public JornadaCumplimientoControllerTests()
    {
        _controller = new JornadaCumplimientoController(_mediatorMock.Object)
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

    private static ResumenJornadaDiaDto SampleDayDto(DateOnly fecha) => new(
        fecha.ToString("yyyy-MM-dd"),
        SampleUserId,
        TieneJornadaAsignada: true,
        DiaSemana: "Lunes",
        HoraInicioEsperada: "08:00",
        HoraFinEsperada: "17:00",
        MinutosEsperados: 480,
        MinutosTrabajados: 540,
        AtrasoMinutos: 0,
        SalidaAnticipadaMinutos: 0,
        Estado: "Completa",
        ConAtraso: false);

    // ── GET /api/jornadas/cumplimiento/mi-resumen ─────────────────────────────

    [Fact]
    public async Task MiResumen_Returns_200_With_List()
    {
        var fecha = new DateOnly(2026, 6, 29);
        var dto = SampleDayDto(fecha);
        _mediatorMock.Setup(m => m.Send(
                It.Is<GetResumenJornadaDiariaQuery>(q => q.EmpleadoId == SampleUserId),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync([dto]);

        var result = await _controller.MiResumen(fecha, fecha, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeAssignableTo<IReadOnlyList<ResumenJornadaDiaDto>>();
    }

    [Fact]
    public async Task MiResumen_Uses_EmpleadoId_From_NameIdentifier_Claim()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetResumenJornadaDiariaQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var fecha = new DateOnly(2026, 6, 29);
        await _controller.MiResumen(fecha, fecha, CancellationToken.None);

        _mediatorMock.Verify(m => m.Send(
            It.Is<GetResumenJornadaDiariaQuery>(q => q.EmpleadoId == SampleUserId),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MiResumen_Returns_422_On_ValidationException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetResumenJornadaDiariaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Rango de fechas supera 31 días."));

        var result = await _controller.MiResumen(
            new DateOnly(2026, 1, 1), new DateOnly(2026, 3, 1), CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    [Fact]
    public async Task MiResumen_Returns_404_On_KeyNotFoundException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetResumenJornadaDiariaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Empleado no encontrado."));

        var result = await _controller.MiResumen(
            new DateOnly(2026, 6, 29), new DateOnly(2026, 6, 29), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET /api/jornadas/cumplimiento/equipo ─────────────────────────────────

    [Fact]
    public async Task Equipo_Returns_200_With_Paginated_Response()
    {
        var fecha = new DateOnly(2026, 6, 29);
        var response = new PaginatedResumenEquipoResponse([], 0, 1, 1);
        _mediatorMock.Setup(m => m.Send(
                It.IsAny<GetResumenEquipoJornadaQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.Equipo(SampleDeptId, fecha, 1, 20, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task Equipo_Returns_422_On_ValidationException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetResumenEquipoJornadaQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ValidationException("Departamento inválido."));

        var result = await _controller.Equipo(Guid.Empty, new DateOnly(2026, 6, 29), 1, 20, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }
}
