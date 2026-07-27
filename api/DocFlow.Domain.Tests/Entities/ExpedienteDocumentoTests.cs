using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class ExpedienteDocumentoTests
{
    [Fact]
    public void Crear_ShouldSetAllFields()
    {
        var expedienteId = Guid.NewGuid();
        var documentoId = Guid.NewGuid();
        var agregadoPorId = Guid.NewGuid();

        var link = ExpedienteDocumento.Crear(expedienteId, documentoId, agregadoPorId);

        link.ExpedienteId.Should().Be(expedienteId);
        link.DocumentoId.Should().Be(documentoId);
        link.AgregadoPorId.Should().Be(agregadoPorId);
        link.FechaAgregado.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Crear_ShouldServeAsCompositeJoin()
    {
        var link = ExpedienteDocumento.Crear(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        // Composite join entity has no single Id; both FKs form the composite key
        link.ExpedienteId.Should().NotBeEmpty();
        link.DocumentoId.Should().NotBeEmpty();
    }
}
