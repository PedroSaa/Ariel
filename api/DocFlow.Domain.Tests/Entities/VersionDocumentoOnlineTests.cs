using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class VersionDocumentoOnlineTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues_WhenCreated()
    {
        var documentoOnlineId = Guid.NewGuid();
        var creadoPorId = Guid.NewGuid();
        var contenidoRuta = "Versiones/abc123/v1.docx";
        const long tamanoBytes = 150_000;
        const int versionNumero = 1;

        var version = VersionDocumentoOnline.Crear(
            documentoOnlineId, versionNumero, contenidoRuta, tamanoBytes, creadoPorId);

        version.Id.Should().NotBeEmpty();
        version.DocumentoOnlineId.Should().Be(documentoOnlineId);
        version.VersionNumero.Should().Be(versionNumero);
        version.ContenidoRuta.Should().Be(contenidoRuta);
        version.TamanoBytes.Should().Be(tamanoBytes);
        version.CreadoPorId.Should().Be(creadoPorId);
        version.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldAcceptZeroByteDocument()
    {
        var version = VersionDocumentoOnline.Crear(
            Guid.NewGuid(), 0, "Versiones/empty/v0.docx", 0, Guid.NewGuid());

        version.TamanoBytes.Should().Be(0);
        version.VersionNumero.Should().Be(0);
    }

    [Fact]
    public void Crear_ShouldGenerateUniqueIdsForMultipleVersions()
    {
        var docOnlineId = Guid.NewGuid();
        var usuarioId = Guid.NewGuid();

        var v1 = VersionDocumentoOnline.Crear(docOnlineId, 1, "v1.docx", 100, usuarioId);
        var v2 = VersionDocumentoOnline.Crear(docOnlineId, 2, "v2.docx", 200, usuarioId);
        var v3 = VersionDocumentoOnline.Crear(docOnlineId, 3, "v3.docx", 300, usuarioId);

        v1.Id.Should().NotBe(v2.Id);
        v2.Id.Should().NotBe(v3.Id);
        v1.Id.Should().NotBe(v3.Id);
    }
}
