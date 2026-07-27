using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.ValueObjects;

public class CounterKeyTests
{
    [Fact]
    public void Constructor_WithNonNullValues_ShouldSetProperties()
    {
        var key = new CounterKey("DOC", "ORG001", "N1", 1, "E");

        key.CodigoContador.Should().Be("DOC");
        key.OrgDepCod.Should().Be("ORG001");
        key.NivelCod.Should().Be("N1");
        key.TipoCod.Should().Be(1);
        key.DfTipo.Should().Be("E");
    }

    [Fact]
    public void Constructor_WithNullStrings_ShouldDefaultToEmpty()
    {
        var key = new CounterKey("DOC", "ORG001", null, null, null);

        key.NivelCod.Should().Be("");
        key.DfTipo.Should().Be("");
    }

    [Fact]
    public void Constructor_WithNullInt_ShouldDefaultToZero()
    {
        var key = new CounterKey("DOC", "ORG001");

        key.TipoCod.Should().Be(0);
    }

    [Fact]
    public void Canonicalize_ShouldReturnSameInstance()
    {
        var key = new CounterKey("DOC", "ORG001", null, null, null);
        var canonicalized = key.Canonicalize();

        canonicalized.Should().BeSameAs(key);
        canonicalized.NivelCod.Should().Be("");
        canonicalized.TipoCod.Should().Be(0);
    }

    [Fact]
    public void Equals_WithSameValues_ShouldBeTrue()
    {
        var key1 = new CounterKey("DOC", "ORG001", "N1", 1, "E");
        var key2 = new CounterKey("DOC", "ORG001", "N1", 1, "E");

        key1.Equals(key2).Should().BeTrue();
        (key1 == key2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValues_ShouldBeFalse()
    {
        var key1 = new CounterKey("DOC", "ORG001", "N1", 1, "E");
        var key2 = new CounterKey("DOC", "ORG001", "N2", 2, "F");

        key1.Equals(key2).Should().BeFalse();
        (key1 == key2).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_SameValues_ShouldBeEqual()
    {
        var key1 = new CounterKey("DOC", "ORG001", "N1", 1, "E");
        var key2 = new CounterKey("DOC", "ORG001", "N1", 1, "E");

        key1.GetHashCode().Should().Be(key2.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DifferentValues_ShouldNotBeEqual()
    {
        var key1 = new CounterKey("DOC", "ORG001", "N1", 1, "E");
        var key2 = new CounterKey("DOC", "ORG001", "N2", 2, "F");

        key1.GetHashCode().Should().NotBe(key2.GetHashCode());
    }

    [Fact]
    public void Equals_Null_ShouldReturnFalse()
    {
        var key = new CounterKey("DOC", "ORG001");
        key.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void InequalityOperator_WithDifferentValues_ShouldBeTrue()
    {
        var key1 = new CounterKey("DOC", "ORG001", "N1", 1, "E");
        var key2 = new CounterKey("DOC", "ORG001", "N2", 2, "F");

        (key1 != key2).Should().BeTrue();
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        var key = new CounterKey("DOC", "ORG001", "N1", 1, "E");

        key.ToString().Should().Be("DOC/ORG001/N1/1/E");
    }
}
