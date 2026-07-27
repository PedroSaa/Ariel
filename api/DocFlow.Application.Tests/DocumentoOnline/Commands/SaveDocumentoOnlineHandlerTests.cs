using DocFlow.Application.Documentos.Online.Commands.SaveDocumentoOnline;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Commands;

public class SaveDocumentoOnlineHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _repoMock = new();
    private readonly SaveDocumentoOnlineHandler _handler;

    public SaveDocumentoOnlineHandlerTests()
    {
        _handler = new SaveDocumentoOnlineHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Create_Version_And_Update_Estado_When_Saving()
    {
        var documentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new SaveDocumentoOnlineCommand(
            documentoId, onlineId, usuarioId,
            @"Versiones\v1.docx", 102400);

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Success.Should().BeTrue();
        result.VersionNumero.Should().Be(1);
        result.Estado.Should().Be("Guardado");

        _repoMock.Verify(r => r.AddVersionAsync(
            It.Is<VersionDocumentoOnline>(v =>
                v.DocumentoOnlineId == onlineId &&
                v.VersionNumero == 1 &&
                v.ContenidoRuta == @"Versiones\v1.docx" &&
                v.TamanoBytes == 102400),
            It.IsAny<CancellationToken>()), Times.Once);

        _repoMock.Verify(r => r.SaveAsync(online, It.IsAny<CancellationToken>()), Times.Once);

        _repoMock.Verify(r => r.AddAdjuntoAsync(
            It.Is<Adjunto>(a =>
                a.DocumentoId == documentoId &&
                a.NombreArchivo == "version_1.docx" &&
                a.Tamano == 102400),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var onlineId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var cmd = new SaveDocumentoOnlineCommand(
            Guid.NewGuid(), onlineId, Guid.NewGuid(),
            "path.docx", 1024);

        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"DocumentoOnline {onlineId} no encontrado.");
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Belongs_To_Different_Documento()
    {
        var documentoId = Guid.NewGuid();
        var otherDocumentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, otherDocumentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new SaveDocumentoOnlineCommand(
            documentoId, onlineId, Guid.NewGuid(),
            "path.docx", 1024);

        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"El DocumentoOnline {onlineId} no pertenece al Documento {documentoId}.");
    }

    [Fact]
    public async Task Should_Throw_When_Saving_Firmado_DocumentoOnline()
    {
        var documentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        // Forzar estado a Guardado y luego a Firmado para simular
        online.RegistrarGuardado(usuarioId);
        online.Firmar(usuarioId);

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new SaveDocumentoOnlineCommand(
            documentoId, onlineId, usuarioId,
            "path.docx", 1024);

        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No se puede guardar un documento online en estado Firmado.");
    }

    [Fact]
    public async Task Should_Increment_Version_On_Multiple_Saves()
    {
        var documentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        // Primer guardado
        var cmd1 = new SaveDocumentoOnlineCommand(
            documentoId, onlineId, usuarioId, "path_v1.docx", 1000);
        var result1 = await _handler.Handle(cmd1, CancellationToken.None);

        result1.VersionNumero.Should().Be(1);

        // Segundo guardado (simular recarga del online con estado actualizado)
        online.RegistrarGuardado(usuarioId); // Esto ya fue llamado por el handler en el primer save
        // En realidad, el handler llama RegistrarGuardado que incrementa VersionActual
        // Pero en el test el mock devuelve el mismo objeto, así que el estado ya está cambiado

        // Reset para segundo save simulado con versión 1
        var online2 = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");
        online2.RegistrarGuardado(usuarioId); // v1, estado Guardado

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online2);

        var cmd2 = new SaveDocumentoOnlineCommand(
            documentoId, onlineId, usuarioId, "path_v2.docx", 2000);
        var result2 = await _handler.Handle(cmd2, CancellationToken.None);

        result2.VersionNumero.Should().Be(2);
    }
}
