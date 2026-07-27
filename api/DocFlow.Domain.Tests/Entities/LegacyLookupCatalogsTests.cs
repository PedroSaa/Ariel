using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class LegacyLookupCatalogsTests
{
    [Fact]
    public void SeClaseg_Constructor_ShouldTrimValues()
    {
        var entity = new SeClaseg(1, " AB ", " General ");

        entity.DFClasif.Should().Be(1);
        entity.DFNCLASIF.Should().Be("AB");
        entity.DFDClasif.Should().Be("General");
    }

    [Fact]
    public void SeFormaEnvio_Constructor_ShouldTrimValues()
    {
        var entity = new SeFormaEnvio(2, " Correo ");

        entity.IdFormaEnvio.Should().Be(2);
        entity.FormaEnvio.Should().Be("Correo");
    }

    [Fact]
    public void SeTiptar_Constructor_ShouldTrimAndNullBlankValues()
    {
        var entity = new SeTiptar(" A01 ", " ", " Descripción ");

        entity.DFTACCION.Should().Be("A01");
        entity.DFTACOBSV.Should().BeNull();
        entity.DFTACDESC.Should().Be("Descripción");
    }

    [Fact]
    public void UpdateMethods_ShouldReplaceValues()
    {
        var claseg = new SeClaseg(1, "AB", "Inicial");
        var formaEnvio = new SeFormaEnvio(2, "Inicial");
        var tiptar = new SeTiptar("A01", "Obs", "Desc");
        var seFordoc = new SeFordoc(10, 11, 12, "Inicial", 13, new DateTime(2026, 5, 20), 14, 1, 0, 1, "FMT-1");
        var seForpla = new SeForpla("PLA-01", "USR01", 10, "Inicial", new byte[] { 1, 2 }, "Sistema", "Obs", ".docx", 8.5, 11.0);
        var seCorfor = new SeCorfor("COR-01", 1, "Inicial", new DateTime(2026, 5, 20));

        claseg.Actualizar("CD", "Actualizada");
        formaEnvio.Actualizar("Actualizada");
        tiptar.Actualizar(" Nueva obs ", " Nueva desc ");
        seFordoc.Actualizar(20, 21, "Actualizado", 22, new DateTime(2026, 6, 1), 23, 0, 1, 0, "FMT-2");
        seForpla.Actualizar(20, "Actualizada", new byte[] { 3, 4 }, "Sistema 2", " Nueva obs ", ".pdf", 9.5, 12.0);
        seCorfor.Actualizar(2, "Actualizado", new DateTime(2026, 6, 1));

        claseg.DFNCLASIF.Should().Be("CD");
        claseg.DFDClasif.Should().Be("Actualizada");
        formaEnvio.FormaEnvio.Should().Be("Actualizada");
        tiptar.DFTACOBSV.Should().Be("Nueva obs");
        tiptar.DFTACDESC.Should().Be("Nueva desc");
        seFordoc.TipoRec.Should().Be(20);
        seFordoc.TipoInt.Should().Be(21);
        seFordoc.TipoDesc.Should().Be("Actualizado");
        seForpla.TipoCod.Should().Be(20);
        seForpla.NomForm.Should().Be("Actualizada");
        seCorfor.CorrNro.Should().Be(2);
        seCorfor.CorrDes.Should().Be("Actualizado");
    }

    [Fact]
    public void SeFordoc_Constructor_ShouldSetValues_AndTrimDescription()
    {
        var entity = new SeFordoc(1, 2, 3, " Documento ", 4, new DateTime(2026, 5, 20), 5, 1, 0, 1, " FMT ");

        entity.TipoCod.Should().Be(1);
        entity.CorrFecha.Should().Be(DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc));
        entity.TipoDesc.Should().Be("Documento");
        entity.SeFordocFormatoNum.Should().Be("FMT");
    }

    [Fact]
    public void SeForpla_Constructor_ShouldSetValues_AndTrimText()
    {
        var entity = new SeForpla(" PLA-01 ", " USR01 ", 7, " Plantilla ", new byte[] { 1, 2, 3 }, " Sistema ", " Observación ", " .docx ", 8.5, 11.0);

        entity.CodForm.Should().Be("PLA-01");
        entity.Usucod.Should().Be("USR01");
        entity.TipoCod.Should().Be(7);
        entity.NomForm.Should().Be("Plantilla");
        entity.SisForm.Should().Be("Sistema");
        entity.ObsForm.Should().Be("Observación");
        entity.ExtForm.Should().Be(".docx");
        entity.BlobForm.Should().ContainInOrder(1, 2, 3);
    }

    [Fact]
    public void SeCorfor_Constructor_ShouldSetValues_AndTrimText()
    {
        var entity = new SeCorfor(" COR-01 ", 9, " Correlativo ", new DateTime(2026, 5, 20));

        entity.CorrTip.Should().Be("COR-01");
        entity.CorrNro.Should().Be(9);
        entity.CorrDes.Should().Be("Correlativo");
    }
}
