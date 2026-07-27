using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class DocumentoOnlineTests
{
    [Fact]
    public void Crear_ShouldSetDefaultValues_WhenCreated()
    {
        var id = Guid.NewGuid();
        var documentoId = Guid.NewGuid();
        var plantillaRuta = "Plantillas/MEM.docx";

        var docOnline = DocumentoOnline.Crear(id, documentoId, plantillaRuta);

        docOnline.Id.Should().Be(id);
        docOnline.DocumentoId.Should().Be(documentoId);
        docOnline.PlantillaRuta.Should().Be(plantillaRuta);
        docOnline.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Borrador);
        docOnline.VersionActual.Should().Be(0);
        docOnline.EditadoPorId.Should().BeNull();
        docOnline.FechaEdicion.Should().BeNull();
        docOnline.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        docOnline.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RegistrarGuardado_ShouldTransitionToGuardado_AndBumpVersion()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var editadoPorId = Guid.NewGuid();

        docOnline.RegistrarGuardado(editadoPorId);

        docOnline.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Guardado);
        docOnline.VersionActual.Should().Be(1);
        docOnline.EditadoPorId.Should().Be(editadoPorId);
        docOnline.FechaEdicion.Should().NotBeNull();
        docOnline.FechaEdicion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        docOnline.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void RegistrarGuardado_ShouldBumpVersionMultipleTimes()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();

        docOnline.RegistrarGuardado(usuarioId);
        docOnline.VersionActual.Should().Be(1);

        // Go back to Borrador via Restaurar so we can save again
        docOnline.Restaurar();

        docOnline.RegistrarGuardado(usuarioId);
        docOnline.VersionActual.Should().Be(2);
    }

    [Fact]
    public void RegistrarGuardado_ShouldThrow_WhenFirmado()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();
        docOnline.RegistrarGuardado(usuarioId);
        docOnline.Firmar(usuarioId);

        var act = () => docOnline.RegistrarGuardado(usuarioId);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No se puede guardar un documento online en estado Firmado.");
    }

    [Fact]
    public void Firmar_ShouldTransitionToFirmado_WhenGuardado()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();
        docOnline.RegistrarGuardado(usuarioId);

        docOnline.Firmar(usuarioId);

        docOnline.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Firmado);
        docOnline.EditadoPorId.Should().Be(usuarioId);
        docOnline.FechaEdicion.Should().NotBeNull();
        docOnline.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Firmar_ShouldThrow_WhenBorrador()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");

        var act = () => docOnline.Firmar(Guid.NewGuid());
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Solo se puede firmar un documento online en estado Guardado.");
    }

    [Fact]
    public void Firmar_ShouldThrow_WhenAlreadyFirmado()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();
        docOnline.RegistrarGuardado(usuarioId);
        docOnline.Firmar(usuarioId);

        var act = () => docOnline.Firmar(usuarioId);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Restaurar_ShouldTransitionToBorrador_WhenGuardado()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();
        docOnline.RegistrarGuardado(usuarioId);

        docOnline.Restaurar();

        docOnline.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Borrador);
        docOnline.ActualizadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Restaurar_ShouldTransitionToBorrador_WhenFirmado()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");
        var usuarioId = Guid.NewGuid();
        docOnline.RegistrarGuardado(usuarioId);
        docOnline.Firmar(usuarioId);

        docOnline.Restaurar();

        docOnline.ContenidoEstado.Should().Be(EstadoDocumentoOnline.Borrador);
    }

    [Fact]
    public void Restaurar_ShouldThrow_WhenAlreadyBorrador()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");

        var act = () => docOnline.Restaurar();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("No se puede restaurar un documento online que ya está en estado Borrador.");
    }

    [Fact]
    public void NavigationProperties_ShouldBeInitialized()
    {
        var docOnline = DocumentoOnline.Crear(Guid.NewGuid(), Guid.NewGuid(), "Plantillas/MEM.docx");

        docOnline.Versiones.Should().NotBeNull();
        docOnline.Versiones.Should().BeEmpty();
    }
}
