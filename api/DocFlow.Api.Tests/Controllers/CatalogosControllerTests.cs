using System.Reflection;
using DocFlow.Api.Controllers;
using DocFlow.Application.Catalogos.DTOs;
using DocFlow.Application.Catalogos.Queries;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

public class CatalogosControllerTests
{
    private readonly Mock<IMediator> _mediatorMock = new();
    private readonly CatalogosController _controller;

    public CatalogosControllerTests()
    {
        _controller = new CatalogosController(_mediatorMock.Object);
    }

    [Fact]
    public void Controller_Should_Have_AuthorizeAttribute_WithoutRoleRestriction()
    {
        // Act
        var attr = typeof(CatalogosController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .ToList();

        // Assert
        attr.Should().Contain(a => string.IsNullOrEmpty(a.Roles) || a.Roles == null);
    }

    [Fact]
    public async Task GetFormatos_Should_Return_200_WithData()
    {
        // Arrange
        var formatos = new List<FormatoDocumentoDto>
        {
            new(1, "REC", "Recibido"),
            new(2, "PAR", "Partes")
        };
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetFormatosDocumentoQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(formatos);

        // Act
        var result = await _controller.GetFormatos(CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<FormatoDocumentoDto>>().Subject;
        value.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetEstados_Should_Return_200_WithData()
    {
        // Arrange
        var estados = new List<EstadoDocumentoDto>
        {
            new(1, "Pendiente"),
            new(2, "Recibido")
        };
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetEstadosDocumentoQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(estados);

        // Act
        var result = await _controller.GetEstados(CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<EstadoDocumentoDto>>().Subject;
        value.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetCategorias_Should_Return_200_WithData()
    {
        // Arrange
        var categorias = new List<CategoriaDocumentoDto>
        {
            new(1, "UASG", Guid.NewGuid()),
            new(2, "COMPRAS", null)
        };
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetCategoriasDocumentoQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(categorias);

        // Act
        var result = await _controller.GetCategorias(CancellationToken.None);

        // Assert
        var ok = result.Should().BeOfType<OkObjectResult>().Subject;
        var value = ok.Value.Should().BeAssignableTo<IReadOnlyList<CategoriaDocumentoDto>>().Subject;
        value.Should().HaveCount(2);
    }
}
