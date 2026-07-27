using DocFlow.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.ValueObjects;

public class RutTests
{
    [Theory]
    [InlineData("12345678-5", 12345678, "5")]         // Standard valid RUT
    [InlineData("60803000-K", 60803000, "K")]          // K verifier digit (10 case)
    [InlineData("11111111-1", 11111111, "1")]          // Known valid from SII examples
    [InlineData("12.345.678-5", 12345678, "5")]        // With dots
    [InlineData("60803000-k", 60803000, "K")]          // Lowercase k → uppercased
    [InlineData(" 12345678-5 ", 12345678, "5")]        // With surrounding whitespace
    [InlineData("123456785", 12345678, "5")]           // No hyphen — last char is verifier
    [InlineData("12.345.6785", 12345678, "5")]         // Dots, no hyphen
    public void Create_ShouldReturnValidRut_WhenInputIsValid(
        string raw, int expectedNumero, string expectedDigito)
    {
        var rut = Rut.Create(raw);

        rut.Numero.Should().Be(expectedNumero);
        rut.DigitoVerificador.Should().Be(expectedDigito);
        rut.Formatted.Should().Be($"{expectedNumero}-{expectedDigito}");
    }

    [Theory]
    [InlineData("12345678-9")]           // Wrong verifier digit
    [InlineData("60803000-5")]           // Should be K, got 5
    [InlineData("11111111-2")]           // Wrong verifier for known RUT
    public void Create_ShouldThrow_WhenChecksumInvalid(string raw)
    {
        var act = () => Rut.Create(raw);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*no es válido*");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_ShouldThrow_WhenNullOrWhiteSpace(string raw)
    {
        var act = () => Rut.Create(raw);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*no puede ser vacío*");
    }

    [Fact]
    public void Create_ShouldThrow_WhenBodyIsNotNumeric()
    {
        var act = () => Rut.Create("ABC-K");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*cuerpo del RUT debe ser un número entero positivo*");
    }

    [Fact]
    public void Create_ShouldThrow_WhenVerifierIsInvalidCharacter()
    {
        var act = () => Rut.Create("12345678-X");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*dígito verificador*no es válido*");
    }

    [Fact]
    public void Create_ShouldThrow_WhenTooShort()
    {
        var act = () => Rut.Create("1");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*al menos 2 caracteres*");
    }

    [Fact]
    public void Create_ShouldThrow_WhenBodyIsZeroOrNegative()
    {
        var act = () => Rut.Create("0-K");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*debe ser un número entero positivo*");
    }

    [Fact]
    public void Formatted_ShouldIncludeHyphen()
    {
        var rut = Rut.Create("12345678-5");

        rut.Formatted.Should().Be("12345678-5");
        rut.Formatted.Should().Contain("-");
    }

    [Fact]
    public void Create_ShouldTreatKAsValidVerifier()
    {
        // 60803000-K is a known valid Chilean RUT (SII)
        var rut = Rut.Create("60803000-K");

        rut.DigitoVerificador.Should().Be("K");
        rut.Numero.Should().Be(60803000);
    }

    [Fact]
    public void Create_ShouldPreserveZeroDigit_WhenValid()
    {
        // RUT ending in 0 where modulo-11 yields 11→"0"
        // 14: 4*2 + 1*3 = 11, 11%11=0, 11-0=11→"0"
        var rut = Rut.Create("14-0");

        rut.DigitoVerificador.Should().Be("0");
        rut.Numero.Should().Be(14);
    }
}
