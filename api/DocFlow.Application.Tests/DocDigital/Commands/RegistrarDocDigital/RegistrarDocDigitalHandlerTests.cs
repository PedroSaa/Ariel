using DocFlow.Application.DocDigital.Commands.RegistrarDocDigital;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Commands.RegistrarDocDigital;

public class RegistrarDocDigitalHandlerTests
{
    private readonly Mock<IDocDigitalDocumentoRepository> _ddRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly RegistrarDocDigitalHandler _handler;

    public RegistrarDocDigitalHandlerTests()
    {
        _handler = new RegistrarDocDigitalHandler(
            _ddRepoMock.Object,
            _bandejaRepoMock.Object);
    }

    [Fact]
    public async Task Should_Create_Documento_And_DocDigitalDocumento()
    {
        _ddRepoMock.Setup(r => r.GetByDocDigitalIdAsync("DD-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocDigitalDocumento?)null);
        _bandejaRepoMock.Setup(r => r.GetNextCorrelativoAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(41);
        _bandejaRepoMock.Setup(r => r.SaveAsync(It.IsAny<Documento>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _ddRepoMock.Setup(r => r.AddAsync(It.IsAny<DocDigitalDocumento>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var cmd = new RegistrarDocDigitalCommand(
            "DD-001", "Cite N° 123/2026", "Ministerio de Hacienda",
            "Solicitud de informe", Guid.NewGuid());

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.DocDigitalId.Should().Be("DD-001");
        result.Cite.Should().Be("Cite N° 123/2026");
        result.Estado.Should().Be("Pendiente");
        result.DocumentoId.Should().NotBeEmpty();

        _bandejaRepoMock.Verify(r => r.SaveAsync(
                It.IsAny<Documento>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _bandejaRepoMock.Verify(r => r.GetNextCorrelativoAsync(It.IsAny<CancellationToken>()), Times.Once);

        _ddRepoMock.Verify(r => r.AddAsync(
                It.IsAny<DocDigitalDocumento>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Should_Throw_On_Duplicate_DocDigitalId()
    {
        var existing = DocDigitalDocumento.Crear(
            Guid.NewGuid(), Guid.NewGuid(), "DD-001", "Cite existente");

        _ddRepoMock.Setup(r => r.GetByDocDigitalIdAsync("DD-001", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var cmd = new RegistrarDocDigitalCommand(
            "DD-001", "Cite nuevo", "Remitente", "Materia", Guid.NewGuid());

        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ya fue registrado*");
    }

    [Fact]
    public async Task Should_Save_Documento_With_Formato_REC()
    {
        Documento? savedDocumento = null;

        _ddRepoMock.Setup(r => r.GetByDocDigitalIdAsync("DD-002", It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocDigitalDocumento?)null);

        _bandejaRepoMock.Setup(r => r.GetNextCorrelativoAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(11);

        _bandejaRepoMock.Setup(r => r.SaveAsync(
                It.IsAny<Documento>(), It.IsAny<CancellationToken>()))
            .Callback<Documento, CancellationToken>((doc, _) => savedDocumento = doc)
            .Returns(Task.CompletedTask);
        _ddRepoMock.Setup(r => r.AddAsync(It.IsAny<DocDigitalDocumento>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var cmd = new RegistrarDocDigitalCommand(
            "DD-002", "Cite test", "Remitente", "Materia", Guid.NewGuid());

        await _handler.Handle(cmd, CancellationToken.None);

        savedDocumento.Should().NotBeNull();
        savedDocumento!.Formato.Should().Be(Domain.Enums.TipoFormato.REC);
        savedDocumento.EsExterno.Should().BeTrue();
        savedDocumento.Remitente.Should().Be("Remitente");
        savedDocumento.Materia.Should().Be("Materia");
        savedDocumento.Correlativo.Should().Be(11);
        savedDocumento.Numero.Should().Be("DD-002");
    }
}
