using DocFlow.Application.Documentos.Online.Commands.RestoreVersion;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.DocumentoOnline.Commands;

public class RestoreVersionHandlerTests
{
    private readonly Mock<IDocumentoOnlineRepository> _repoMock = new();
    private readonly RestoreVersionHandler _handler;

    public RestoreVersionHandlerTests()
    {
        _handler = new RestoreVersionHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Restore_Version_And_Create_New_Version_Entry()
    {
        var onlineId = Guid.NewGuid();
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");

        // Crear archivos temporales para las versiones
        var tempDir = Path.Combine(Path.GetTempPath(), "docflow_test_restore");
        Directory.CreateDirectory(tempDir);

        var v1Path = Path.Combine(tempDir, $"v1_{onlineId}.docx");
        var v2Path = Path.Combine(tempDir, $"v2_{onlineId}.docx");
        var v3Path = Path.Combine(tempDir, $"v3_{onlineId}.docx");

        await File.WriteAllBytesAsync(v1Path, new byte[] { 0x01, 0x02, 0x03 });
        await File.WriteAllBytesAsync(v2Path, new byte[] { 0x04, 0x05, 0x06 });
        // v3Path se creará con la copia de v1

        // El estado actual está en v3
        await File.WriteAllBytesAsync(v3Path, new byte[] { 0x07, 0x08, 0x09 });

        try
        {
            var v1 = VersionDocumentoOnline.Crear(onlineId, 1, v1Path, 3, usuarioId);
            var v2 = VersionDocumentoOnline.Crear(onlineId, 2, v2Path, 3, usuarioId);
            var v3 = VersionDocumentoOnline.Crear(onlineId, 3, v3Path, 3, usuarioId);

            // Poblar via reflexión
            typeof(DocumentoOnline)
                .GetProperty("Versiones")?
                .SetValue(online, new List<VersionDocumentoOnline> { v1, v2, v3 });

            // Simular estado avanzado
            online.RegistrarGuardado(Guid.NewGuid()); // v1, Guardado
            online.RegistrarGuardado(Guid.NewGuid()); // v2, Guardado
            online.RegistrarGuardado(Guid.NewGuid()); // v3, Guardado

            _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(online);

            var cmd = new RestoreVersionCommand(onlineId, 1, usuarioId);
            var result = await _handler.Handle(cmd, CancellationToken.None);

            result.Success.Should().BeTrue();
            result.VersionRestaurada.Should().Be(1);

            // Verificar que se creó v4 (nueva versión de restauración)
            _repoMock.Verify(r => r.AddVersionAsync(
                It.Is<VersionDocumentoOnline>(v => v.VersionNumero == 4),
                It.IsAny<CancellationToken>()), Times.Once);

            _repoMock.Verify(r => r.SaveAsync(online, It.IsAny<CancellationToken>()), Times.Once);

            // Verificar que el archivo de v3 ahora tiene el contenido de v1
            var v3Content = await File.ReadAllBytesAsync(v3Path);
            v3Content.Should().BeEquivalentTo(new byte[] { 0x01, 0x02, 0x03 });
        }
        finally
        {
            if (File.Exists(v1Path)) File.Delete(v1Path);
            if (File.Exists(v2Path)) File.Delete(v2Path);
            if (File.Exists(v3Path)) File.Delete(v3Path);
            if (Directory.Exists(tempDir)) Directory.Delete(tempDir);
        }
    }

    [Fact]
    public async Task Should_Throw_When_DocumentoOnline_Not_Found()
    {
        var onlineId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((DocumentoOnline?)null);

        var cmd = new RestoreVersionCommand(onlineId, 1, Guid.NewGuid());
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"DocumentoOnline {onlineId} no encontrado.");
    }

    [Fact]
    public async Task Should_Throw_When_Already_In_Borrador_State()
    {
        var onlineId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, Guid.NewGuid(), "Plantillas/OFI.docx");

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new RestoreVersionCommand(onlineId, 1, Guid.NewGuid());
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("No se puede restaurar una versión porque el documento ya está en estado Borrador.");
    }

    [Fact]
    public async Task Should_Throw_When_Version_Not_Found()
    {
        var onlineId = Guid.NewGuid();
        var documentoId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();
        var online = DocumentoOnline.Crear(onlineId, documentoId, "Plantillas/OFI.docx");
        online.RegistrarGuardado(usuarioId); // v1, Guardado

        // Poblar colección vacía
        typeof(DocumentoOnline)
            .GetProperty("Versiones")?
            .SetValue(online, new List<VersionDocumentoOnline>());

        _repoMock.Setup(r => r.GetByIdAsync(onlineId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(online);

        var cmd = new RestoreVersionCommand(onlineId, 999, usuarioId);
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Versión 999 no encontrada para DocumentoOnline {onlineId}.");
    }
}
