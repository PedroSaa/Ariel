using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.RRHH.Commands.AprobarHorasExtra;
using DocFlow.Application.RRHH.Commands.AprobarPermiso;
using DocFlow.Application.RRHH.Commands.CancelarHorasExtra;
using DocFlow.Application.RRHH.Commands.CancelarPermiso;
using DocFlow.Application.RRHH.Commands.CrearHorasExtra;
using DocFlow.Application.RRHH.Commands.CrearPermiso;
using DocFlow.Application.RRHH.Commands.EnviarHorasExtra;
using DocFlow.Application.RRHH.Commands.EnviarPermiso;
using DocFlow.Application.RRHH.Commands.RechazarHorasExtra;
using DocFlow.Application.RRHH.Commands.RechazarPermiso;
using DocFlow.Application.RRHH.DTOs;
using DocFlow.Application.RRHH.Queries.GetHorasExtra;
using DocFlow.Application.RRHH.Queries.GetPermiso;
using DocFlow.Application.RRHH.Queries.ListHorasExtras;
using DocFlow.Application.RRHH.Queries.ListPermisos;
using DocFlow.Domain.Enums.RRHH;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class RRHHControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly RRHHController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

    public RRHHControllerTests()
    {
        _controller = new RRHHController(_mediatorMock.Object)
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

    // ─── Permisos ────────────────────────────────────────────────────────────

    [Fact]
    public async Task ListPermisos_Should_Return_200_With_Paginated_Response()
    {
        var response = new PaginatedRrhhResponse<PermisoListItemDto>(Array.Empty<PermisoListItemDto>(), 0, 1, 1);
        _mediatorMock.Setup(m => m.Send(It.IsAny<ListPermisosQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListPermisos(ct: CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetPermiso_Should_Return_200_With_Detail()
    {
        var dto = SamplePermisoDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPermisoQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetPermiso(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetPermiso_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetPermisoQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Permiso no encontrado."));

        var result = await _controller.GetPermiso(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CrearPermiso_Should_Return_201_With_Created()
    {
        var created = new PermisoCreado(Guid.NewGuid(), "Borrador");
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var req = new CrearPermisoRequest(
            Guid.NewGuid(), TipoPermiso.Administrativo, "Trámite",
            new DateOnly(2026, 6, 1), new DateOnly(2026, 6, 2));

        var result = await _controller.CrearPermiso(req, CancellationToken.None);

        result.Should().BeOfType<CreatedAtActionResult>()
            .Which.Value.Should().BeEquivalentTo(created);
    }

    [Fact]
    public async Task EnviarPermiso_Should_Return_200_With_Detail()
    {
        var dto = SamplePermisoDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.EnviarPermiso(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task EnviarPermiso_Should_Return_409_When_Invalid_Transition()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<EnviarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Estado inválido."));

        var result = await _controller.EnviarPermiso(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task AprobarPermiso_Should_Return_200_With_Detail()
    {
        var dto = SamplePermisoDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<AprobarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.AprobarPermiso(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task AprobarPermiso_Should_Return_409_When_Invalid_Transition()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<AprobarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No está en Pendiente."));

        var result = await _controller.AprobarPermiso(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task RechazarPermiso_Should_Return_200_With_Detail()
    {
        var dto = SamplePermisoDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<RechazarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.RechazarPermiso(dto.Id, new RechazarRequest("Sin presupuesto"), CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task CancelarPermiso_Should_Return_409_When_Invalid_State()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CancelarPermisoCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No se puede cancelar."));

        var result = await _controller.CancelarPermiso(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    // ─── Horas Extras ────────────────────────────────────────────────────────

    [Fact]
    public async Task ListHorasExtras_Should_Return_200_With_Paginated_Response()
    {
        var response = new PaginatedRrhhResponse<HorasExtraListItemDto>(Array.Empty<HorasExtraListItemDto>(), 0, 1, 1);
        _mediatorMock.Setup(m => m.Send(It.IsAny<ListHorasExtrasQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.ListHorasExtras(ct: CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetHorasExtra_Should_Return_200_With_Detail()
    {
        var dto = SampleHorasExtraDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetHorasExtraQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetHorasExtra(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetHorasExtra_Should_Return_404_When_NotFound()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetHorasExtraQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("No encontrado."));

        var result = await _controller.GetHorasExtra(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task CrearHorasExtra_Should_Return_201_With_Created()
    {
        var created = new HorasExtraCreada(Guid.NewGuid(), "Borrador");
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearHorasExtraCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(created);

        var req = new CrearHorasExtraRequest(
            Guid.NewGuid(),
            new DateOnly(2026, 6, 1),
            new TimeOnly(18, 0),
            new TimeOnly(21, 0),
            "Cierre mensual");

        var result = await _controller.CrearHorasExtra(req, CancellationToken.None);

        result.Should().BeOfType<CreatedAtActionResult>()
            .Which.Value.Should().BeEquivalentTo(created);
    }

    [Fact]
    public async Task AprobarHorasExtra_Should_Return_409_When_Invalid_Transition()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<AprobarHorasExtraCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No está en Pendiente."));

        var result = await _controller.AprobarHorasExtra(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task RechazarHorasExtra_Should_Return_409_When_Invalid_Transition()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<RechazarHorasExtraCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("No está en Pendiente."));

        var result = await _controller.RechazarHorasExtra(Guid.NewGuid(), new RechazarRequest("motivo"), CancellationToken.None);

        result.Should().BeOfType<ConflictObjectResult>();
    }

    [Fact]
    public async Task CancelarHorasExtra_Should_Return_200_With_Detail()
    {
        var dto = SampleHorasExtraDetalle();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CancelarHorasExtraCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.CancelarHorasExtra(dto.Id, CancellationToken.None);

        result.Should().BeOfType<OkObjectResult>()
            .Which.Value.Should().BeEquivalentTo(dto);
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────

    private static PermisoDetalleDto SamplePermisoDetalle() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Administrativo",
        "Trámite personal",
        null,
        "2026-06-01",
        "2026-06-02",
        true,
        null,
        null,
        "Borrador",
        null,
        null,
        null,
        null,
        null,
        SampleUserId,
        DateTime.UtcNow.ToString("o"),
        DateTime.UtcNow.ToString("o"),
        Array.Empty<RrhhHistorialDto>());

    private static HorasExtraDetalleDto SampleHorasExtraDetalle() => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "2026-06-01",
        "18:00",
        "21:00",
        3m,
        "Cierre mensual",
        null,
        "Borrador",
        null,
        null,
        null,
        null,
        null,
        SampleUserId,
        DateTime.UtcNow.ToString("o"),
        DateTime.UtcNow.ToString("o"),
        Array.Empty<RrhhHistorialDto>());
}
