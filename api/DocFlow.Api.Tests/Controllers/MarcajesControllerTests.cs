using System.Reflection;
using System.Security.Claims;
using DocFlow.Api.Controllers;
using DocFlow.Application.Marcajes.Commands.RegistrarMarcaje;
using DocFlow.Application.Marcajes.DTOs;
using DocFlow.Application.Marcajes.Queries.GetMarcajesHistorial;
using DocFlow.Application.Marcajes.Queries.GetMarcajesHoy;
using DocFlow.Application.Marcajes.Queries.GetResumenDepartamentoMarcajes;
using DocFlow.Domain.Enums;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class MarcajesControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly MarcajesController _controller;

    private static readonly Guid SampleUserId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");
    private static readonly Guid SampleMarcajeId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid SampleDepartamentoId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public MarcajesControllerTests()
    {
        _controller = new MarcajesController(_mediatorMock.Object)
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

    [Fact]
    public async Task Registrar_Should_Return_201_When_Request_Is_Valid()
    {
        var dto = CreateDto(TipoMarcaje.Entrada);

        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarMarcajeCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Registrar(
            new RegistrarMarcajeRequest(TipoMarcaje.Entrada, "Recepción"),
            CancellationToken.None);

        var created = result.Should().BeOfType<ObjectResult>().Subject;
        created.StatusCode.Should().Be(StatusCodes.Status201Created);
        created.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Registrar_Should_Return_422_When_Validation_Fails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<RegistrarMarcajeCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("No se permite registrar dos marcajes consecutivos del mismo tipo."));

        var result = await _controller.Registrar(
            new RegistrarMarcajeRequest(TipoMarcaje.Entrada, null),
            CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    [Fact]
    public async Task GetHoy_Should_Return_200_With_Items()
    {
        var items = new[]
        {
            CreateDto(TipoMarcaje.Entrada),
            CreateDto(TipoMarcaje.Salida, Guid.Parse("33333333-3333-3333-3333-333333333333"))
        };

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMarcajesHoyQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(items);

        var result = await _controller.GetHoy(CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(items);
    }

    [Fact]
    public async Task GetHistorial_Should_Return_200_With_Paginated_Response()
    {
        var response = new PaginatedMarcajesResponse(
            new[] { CreateDto(TipoMarcaje.Entrada) },
            1,
            1,
            1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMarcajesHistorialQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.GetHistorial(1, 10, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task GetHistorial_Should_Return_422_When_Validation_Fails()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetMarcajesHistorialQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El tamaño de página debe estar entre 1 y 100."));

        var result = await _controller.GetHistorial(1, 500, CancellationToken.None);

        result.Should().BeOfType<UnprocessableEntityObjectResult>();
    }

    [Fact]
    public async Task GetResumenEquipo_Should_Return_200_With_Paginated_Response()
    {
        var fecha = new DateOnly(2026, 5, 14);
        var response = new PaginatedResumenDepartamentoMarcajesResponse(
            [new ResumenDepartamentoMarcajeDto(SampleUserId, SampleDepartamentoId, fecha, 2, new DateTime(2026, 05, 14, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 05, 14, 18, 0, 0, DateTimeKind.Utc), "salida")],
            1,
            1,
            1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<GetResumenDepartamentoMarcajesQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.GetResumenEquipo(SampleDepartamentoId, fecha, 1, 10, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public void GetResumenEquipo_Should_Require_Administrador_Role()
    {
        var method = typeof(MarcajesController).GetMethod(nameof(MarcajesController.GetResumenEquipo));
        var authorizeAttribute = method?.GetCustomAttribute<AuthorizeAttribute>();

        authorizeAttribute.Should().NotBeNull();
        authorizeAttribute!.Roles.Should().Be("Administrador");
    }

    [Fact]
    public void Controller_Should_Require_Authorization_For_Framework_403_Gating()
    {
        var authorizeAttribute = typeof(MarcajesController).GetCustomAttribute<AuthorizeAttribute>();

        authorizeAttribute.Should().NotBeNull();
    }

    private static MarcajeDto CreateDto(TipoMarcaje tipo, Guid? id = null)
        => new(
            id ?? SampleMarcajeId,
            SampleUserId,
            tipo.ToString().ToLowerInvariant(),
            new DateTime(2026, 05, 14, tipo == TipoMarcaje.Entrada ? 8 : 18, 0, 0, DateTimeKind.Utc),
            new DateOnly(2026, 05, 14),
            SampleDepartamentoId,
            "Recepción",
            SampleUserId);
}
