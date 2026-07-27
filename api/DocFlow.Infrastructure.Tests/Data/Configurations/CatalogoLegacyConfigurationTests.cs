using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Data.Configurations;

public class CatalogoLegacyConfigurationTests
{
    private static DbContextOptions<DocFlowDbContext> CreateInMemoryOptions()
        => new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"CatalogoLegacyConfigTest_{Guid.NewGuid()}")
            .Options;

    [Fact]
    public void DbContext_ExposesCatalogoEntities()
    {
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        context.Set<CatalogoCategoria>().EntityType.ClrType.Should().Be(typeof(CatalogoCategoria));
        context.Set<CatalogoSubcategoria>().EntityType.ClrType.Should().Be(typeof(CatalogoSubcategoria));
        context.Set<SeClaseg>().EntityType.ClrType.Should().Be(typeof(SeClaseg));
        context.Set<SeFormaEnvio>().EntityType.ClrType.Should().Be(typeof(SeFormaEnvio));
        context.Set<SeTiptar>().EntityType.ClrType.Should().Be(typeof(SeTiptar));
        context.Set<SeFordoc>().EntityType.ClrType.Should().Be(typeof(SeFordoc));
        context.Set<SeForpla>().EntityType.ClrType.Should().Be(typeof(SeForpla));
        context.Set<SeCorfor>().EntityType.ClrType.Should().Be(typeof(SeCorfor));
    }

    [Fact]
    public void CatalogoCategoria_HasSubcategoriasNavigation()
    {
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        var entityType = context.Model.FindEntityType(typeof(CatalogoCategoria));
        var navigation = entityType!.FindNavigation(nameof(CatalogoCategoria.Subcategorias));

        navigation.Should().NotBeNull();
        navigation!.IsCollection.Should().BeTrue();
        navigation.TargetEntityType.ClrType.Should().Be(typeof(CatalogoSubcategoria));
    }

    [Fact]
    public void CatalogoSubcategoria_UsesCompositeKeyAndCategoriaForeignKey()
    {
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        var entityType = context.Model.FindEntityType(typeof(CatalogoSubcategoria));
        var primaryKey = entityType!.FindPrimaryKey();
        var navigation = entityType.FindNavigation(nameof(CatalogoSubcategoria.Categoria));

        primaryKey!.Properties.Should().Contain(p => p.Name == nameof(CatalogoSubcategoria.CatCod));
        primaryKey.Properties.Should().Contain(p => p.Name == nameof(CatalogoSubcategoria.IdSubcategoria));
        navigation.Should().NotBeNull();
        navigation!.ForeignKey.Properties.Should().ContainSingle(p => p.Name == nameof(CatalogoSubcategoria.CatCod));
    }

    [Fact]
    public void LegacyLookupCatalogs_UseExpectedPrimaryKeys()
    {
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        context.Model.FindEntityType(typeof(SeClaseg))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeClaseg.DFClasif));
        context.Model.FindEntityType(typeof(SeFormaEnvio))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeFormaEnvio.IdFormaEnvio));
        context.Model.FindEntityType(typeof(SeTiptar))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeTiptar.DFTACCION));
        context.Model.FindEntityType(typeof(SeFordoc))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeFordoc.TipoCod));
        context.Model.FindEntityType(typeof(SeForpla))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeForpla.CodForm));
        context.Model.FindEntityType(typeof(SeCorfor))!.FindPrimaryKey()!.Properties.Should().ContainSingle(p => p.Name == nameof(SeCorfor.CorrTip));
    }

    [Fact]
    public void SeForpla_Should_Not_Have_FK_To_SeFordoc()
    {
        using var context = new DocFlowDbContext(CreateInMemoryOptions());

        var seForpla = context.Model.FindEntityType(typeof(SeForpla));
        var seFordoc = context.Model.FindEntityType(typeof(SeFordoc));

        seForpla!.GetNavigations().Should().BeEmpty();
        seFordoc!.GetNavigations().Should().BeEmpty();
    }
}
