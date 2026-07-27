using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class SeremTests
{
    [Fact]
    public void Constructor_ShouldSetCoreValues_AndTrimOptionalStrings()
    {
        var serem = new Serem(
            "REM-001",
            "A01",
            " Municipalidad ",
            remSector: " Sector ",
            remComuna: " Comuna ",
            remEmail: " correo@demo.cl ",
            remRut: " 12345678-5 ",
            remDirec: " Calle 1 ",
            remTelef: " 1234 ",
            remZip: " 1111 ",
            remRegion: " Region ",
            remBlock: " Bloque ",
            remCalle: " Principal ");

        serem.RemCod.Should().Be("REM-001");
        serem.RemTipo.Should().Be("A01");
        serem.RemNomb.Should().Be("Municipalidad");
        serem.RemSector.Should().Be("Sector");
        serem.RemComuna.Should().Be("Comuna");
        serem.RemEmail.Should().Be("correo@demo.cl");
        serem.RemRut.Should().Be("12345678-5");
        serem.RemDirec.Should().Be("Calle 1");
        serem.RemTelef.Should().Be("1234");
        serem.RemZip.Should().Be("1111");
        serem.RemRegion.Should().Be("Region");
        serem.RemBlock.Should().Be("Bloque");
        serem.RemCalle.Should().Be("Principal");
    }

    [Fact]
    public void Actualizar_ShouldReplaceValues()
    {
        var serem = new Serem("REM-001", "A01", "Inicial");

        serem.Actualizar("A02", "Actualizada", remNro: 77);

        serem.RemTipo.Should().Be("A02");
        serem.RemNomb.Should().Be("Actualizada");
        serem.RemNro.Should().Be(77);
    }
}
