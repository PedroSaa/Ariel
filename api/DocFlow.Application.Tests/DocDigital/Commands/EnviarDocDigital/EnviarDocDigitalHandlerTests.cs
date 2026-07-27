using DocFlow.Application.DocDigital.Commands.EnviarDocDigital;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocDigital.Commands.EnviarDocDigital;

public class EnviarDocDigitalHandlerTests
{
    private readonly Mock<IDocDigitalService> _serviceMock = new();
    private readonly Mock<IDocDigitalDocumentoRepository> _ddRepoMock = new();
    private readonly Mock<IBandejaRepository> _bandejaRepoMock = new();
    private readonly EnviarDocDigitalHandler _handler;

    public EnviarDocDigitalHandlerTests()
    {
        _handler = new EnviarDocDigitalHandler(
            _serviceMock.Object, _ddRepoMock.Object, _bandejaRepoMock.Object);
    }

    private static Documento CreateSignedDocumento(Guid id)
    {
        var doc = Documento.Crear(
            id, 1, "NUM-001", DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.REC, "Remitente", "Materia", Guid.NewGuid());
        doc.Recibir();
        doc.IniciarProceso();
        doc.Firmar();
        doc.TieneFirma = true; // Repository-computed flag; set manually for unit test
        return doc;
    }

    [Fact]
    public async Task Should_Enviar_And_Transition_To_Entregado()
    {
        var documentoId = Guid.NewGuid();
        var documento = CreateSignedDocumento(documentoId);
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-X", "Cite");

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);
        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);

        var cmd = new EnviarDocDigitalCommand(documentoId);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Estado.Should().Be("Entregado");
        dd.Estado.Should().Be(EstadoSeguimiento.Entregado);

        _serviceMock.Verify(s => s.EnviarAsync(
                documentoId, It.IsAny<byte[]>(), It.IsAny<CancellationToken>()),
            Times.Once);
        _ddRepoMock.Verify(r => r.UpdateAsync(dd, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_Documento_Not_Found()
    {
        var documentoId = Guid.NewGuid();
        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Documento?)null);

        var cmd = new EnviarDocDigitalCommand(documentoId);
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*no encontrado*");
    }

    [Fact]
    public async Task Should_Throw_When_No_Firma()
    {
        var documentoId = Guid.NewGuid();
        // Create document that hasn't been signed (just Recibir, no Firmar)
        var documento = Documento.Crear(
            documentoId, 1, "NUM-002", DateOnly.FromDateTime(DateTime.UtcNow),
            TipoFormato.REC, "Remitente", "Materia", Guid.NewGuid());
        documento.Recibir();
        documento.IniciarProceso();
        // NOT firmado — TieneFirma should be false

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);

        var cmd = new EnviarDocDigitalCommand(documentoId);
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*requiere firma*");
    }

    [Fact]
    public async Task Should_Throw_When_Already_Sent()
    {
        var documentoId = Guid.NewGuid();
        var documento = CreateSignedDocumento(documentoId);
        var dd = DocDigitalDocumento.Crear(Guid.NewGuid(), documentoId, "DD-Y", "Cite");
        dd.ActualizarEstado(EstadoSeguimiento.Entregado);

        _bandejaRepoMock.Setup(r => r.GetByIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(documento);
        _ddRepoMock.Setup(r => r.GetByDocumentoIdAsync(documentoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(dd);

        var cmd = new EnviarDocDigitalCommand(documentoId);
        var act = async () => await _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ya fue enviado*");
    }
}
