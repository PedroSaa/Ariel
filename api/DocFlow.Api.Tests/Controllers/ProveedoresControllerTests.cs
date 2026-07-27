using DocFlow.Api.Controllers;
using DocFlow.Application.Proveedores.Commands.ActivarProveedor;
using DocFlow.Application.Proveedores.Commands.ActualizarProveedor;
using DocFlow.Application.Proveedores.Commands.CrearProveedor;
using DocFlow.Application.Proveedores.Commands.DesactivarProveedor;
using DocFlow.Application.Proveedores.DTOs;
using DocFlow.Application.Proveedores.Queries.GetProveedor;
using DocFlow.Application.Proveedores.Queries.ListProveedores;
using DocFlow.Application.Proveedores.Queries.VerificarChileProveedor;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class ProveedoresControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly ProveedoresController _controller;

    public ProveedoresControllerTests()
    {
        _controller = new ProveedoresController(_mediatorMock.Object);
    }

    // ── POST Create ──

    [Fact]
    public async Task Create_Should_Return_201_With_ProveedorDto()
    {
        var dto = SampleProveedorDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Create(
            new CrearProveedorRequest("12345678-5", "Acme SA", "Construcción"), CancellationToken.None);

        var created = result.Should().BeOfType<CreatedAtActionResult>().Subject;
        created.ActionName.Should().Be(nameof(ProveedoresController.GetById));
        created.RouteValues.Should().ContainKey("id").WhoseValue.Should().Be(dto.Id);
        created.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Create_Should_Return_400_When_ValidationException()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El RUT ingresado no es válido."));

        var result = await _controller.Create(
            new CrearProveedorRequest("invalid", "Acme SA", "Construcción"), CancellationToken.None);

        var badReq = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        badReq.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_Should_Return_409_When_Duplicate_Rut()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<CrearProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Ya existe un proveedor con el RUT 12345678-5."));

        var result = await _controller.Create(
            new CrearProveedorRequest("12345678-5", "Acme SA", "Construcción"), CancellationToken.None);

        var conflict = result.Should().BeOfType<ConflictObjectResult>().Subject;
        conflict.Value.Should().NotBeNull();
    }

    // ── PUT Update ──

    [Fact]
    public async Task Update_Should_Return_200_When_Successful()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActualizarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var id = Guid.NewGuid();
        var result = await _controller.Update(id,
            new ActualizarProveedorRequest(Nombre: "Nuevo Nombre"), CancellationToken.None);

        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task Update_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActualizarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Proveedor no encontrado."));

        var result = await _controller.Update(Guid.NewGuid(),
            new ActualizarProveedorRequest(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Fact]
    public async Task Update_Should_Return_400_When_Rut_Changed()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActualizarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new FluentValidation.ValidationException("El RUT no puede modificarse."));

        var result = await _controller.Update(Guid.NewGuid(),
            new ActualizarProveedorRequest(Rut: "11111111-1"), CancellationToken.None);

        result.Should().BeOfType<BadRequestObjectResult>();
    }

    // ── PUT Activate ──

    [Fact]
    public async Task Activate_Should_Return_200_When_Successful()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActivarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Activate(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task Activate_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<ActivarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Proveedor no encontrado."));

        var result = await _controller.Activate(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── PUT Deactivate ──

    [Fact]
    public async Task Deactivate_Should_Return_200_When_Successful()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<DesactivarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Deactivate(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<OkResult>();
    }

    [Fact]
    public async Task Deactivate_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<DesactivarProveedorCommand>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Proveedor no encontrado."));

        var result = await _controller.Deactivate(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── GET List ──

    [Fact]
    public async Task List_Should_Return_200_With_Paginated_Results()
    {
        var items = new List<ProveedorListItemDto>
        {
            new(Guid.NewGuid(), "12345678-5", "Acme SA", "Construcción", "Activo")
        };
        var response = new PaginatedProveedoresResponse(items, 1, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListProveedoresQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.List(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    [Fact]
    public async Task List_Should_Return_200_With_Empty_List()
    {
        var response = new PaginatedProveedoresResponse(Array.Empty<ProveedorListItemDto>(), 0, 1, 1);

        _mediatorMock.Setup(m => m.Send(It.IsAny<ListProveedoresQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _controller.List(ct: CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(response);
    }

    // ── GET GetById ──

    [Fact]
    public async Task GetById_Should_Return_200_With_ProveedorDto()
    {
        var dto = SampleProveedorDto();
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetProveedorQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.GetById(dto.Id, CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task GetById_Should_Return_404_When_Not_Found()
    {
        _mediatorMock.Setup(m => m.Send(It.IsAny<GetProveedorQuery>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException("Proveedor no encontrado."));

        var result = await _controller.GetById(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeOfType<NotFoundObjectResult>();
    }

    // ── POST Verify ──

    [Fact]
    public async Task Verify_Should_Return_200_When_Found()
    {
        var dto = new ChileProveedorResultDto(
            Encontrado: true,
            RazonSocial: "Acme Chile SA",
            Giro: "Construcción Civil",
            Direccion: "Av. Providencia 123");

        _mediatorMock.Setup(m => m.Send(It.IsAny<VerificarChileProveedorQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Verify(
            new VerificarRequest("12345678-5"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Verify_Should_Return_200_When_Not_Found()
    {
        var dto = new ChileProveedorResultDto(
            Encontrado: false,
            Advertencia: "No encontrado en ChileProveedor");

        _mediatorMock.Setup(m => m.Send(It.IsAny<VerificarChileProveedorQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Verify(
            new VerificarRequest("11111111-1"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    [Fact]
    public async Task Verify_Should_Return_200_When_Service_Unavailable()
    {
        var dto = new ChileProveedorResultDto(
            Encontrado: false,
            Advertencia: "ChileProveedor no disponible");

        _mediatorMock.Setup(m => m.Send(It.IsAny<VerificarChileProveedorQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(dto);

        var result = await _controller.Verify(
            new VerificarRequest("12345678-5"), CancellationToken.None);

        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        ok.Value.Should().BeEquivalentTo(dto);
    }

    // ── Helper ──

    private static ProveedorDto SampleProveedorDto() => new(
        Id: Guid.NewGuid(),
        Rut: "12345678-5",
        Nombre: "Acme SA",
        Giro: "Construcción",
        Direccion: "Av. Siempre Viva 742",
        Telefono: "+56912345678",
        Email: "contacto@acme.cl",
        Contacto: "Juan Pérez",
        Estado: "Activo",
        CreadoEn: DateTime.UtcNow.ToString("o"));
}
