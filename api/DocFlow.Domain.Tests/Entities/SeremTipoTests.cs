using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class SeremTipoTests
{
    [Fact]
    public void Constructor_ShouldTrimValues_AndStartWithEmptySerems()
    {
        var tipo = new SeremTipo(" A01 ", " Remitentes ");

        tipo.RemTipo.Should().Be("A01");
        tipo.RemDesc.Should().Be("Remitentes");
        tipo.Serems.Should().BeEmpty();
    }

    [Fact]
    public void Actualizar_ShouldReplaceDescription()
    {
        var tipo = new SeremTipo("A01", "Inicial");

        tipo.Actualizar("Actualizada");

        tipo.RemDesc.Should().Be("Actualizada");
    }
}
