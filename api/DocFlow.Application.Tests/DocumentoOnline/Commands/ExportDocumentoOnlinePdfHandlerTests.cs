using DocFlow.Application.Documentos.Online.Commands.ExportDocumentoOnlinePdf;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Commands;

public class ExportDocumentoOnlinePdfHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _repoMock = new();
    private readonly Mock<IOnlyOfficeDocumentService> _conversionMock = new();
    private readonly ExportDocumentoOnlinePdfHandler _handler;

    public ExportDocumentoOnlinePdfHandlerTests()
    {
        _handler = new ExportDocumentoOnlinePdfHandler(_repoMock.Object, _conversionMock.Object);
    }

    [Fact]
    public async Task Should_Return_Pdf_Bytes_When_Content_Available()
    {
        var documentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        // Crear DocumentoOnline con una versión guardada
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        // Crear archivo temporal para la versión
        var tempDir = Path.Combine(Path.GetTempPath(), "docflow_test_export");
        Directory.CreateDirectory(tempDir);
        var docxPath = Path.Combine(tempDir, $"v1_{onlineId}.docx");
        await File.WriteAllBytesAsync(docxPath, new byte[] { 0x50, 0x4B, 0x03, 0x04 }); // ZIP magic bytes

        try
        {
            // Simular una versión guardada
            var version = VersionDocumentoOnline.Crear(onlineId, 1, docxPath, 1024, usuarioId);

            // Poblar la colección Versiones via reflexión (es privada)
            typeof(DocumentoOnline)
                .GetProperty("Versiones")?
                .SetValue(online, new List<VersionDocumentoOnline> { version });

            typeof(DocumentoOnline)
                .GetProperty("VersionActual")?
                .SetValue(online, 1);

            _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(online);

            var expectedPdf = new byte[] { 0x25, 0x50, 0x44, 0x46 }; // %PDF
            _conversionMock.Setup(s => s.ConvertToPdfAsync(
                    It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedPdf);

            var cmd = new ExportDocumentoOnlinePdfCommand(documentoId, onlineId);
            var (fileBytes, fileName) = await _handler.Handle(cmd, CancellationToken.None);

            fileBytes.Should().NotBeNull();
            fileBytes.Should().BeEquivalentTo(expectedPdf);
            fileName.Should().Be($"documento_{documentoId}_export.pdf");
        }
        finally
        {
            if (File.Exists(docxPath))
                File.Delete(docxPath);
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir);
        }
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var onlineId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var cmd = new ExportDocumentoOnlinePdfCommand(Guid.NewGuid(), onlineId);
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"DocumentoOnline {onlineId} no encontrado.");
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Has_No_Versions()
    {
        var documentoId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new ExportDocumentoOnlinePdfCommand(documentoId, onlineId);
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No hay contenido para exportar. El documento online no tiene versiones guardadas.");
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Belongs_To_Different_Documento()
    {
        var documentoId = Guid.NewGuid();
        var otherDocId = Guid.NewGuid();
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, otherDocId, "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new ExportDocumentoOnlinePdfCommand(documentoId, onlineId);
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"El DocumentoOnline {onlineId} no pertenece al Documento {documentoId}.");
    }
}
