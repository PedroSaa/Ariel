using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class LegacyLookupCatalogRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"LegacyLookupRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task SeClasegRepository_ShouldPersistAndList()
    {
        using var db = CreateDbContext();
        var repo = new SeClasegRepository(db);
        var entity = new SeClaseg(1, "AB", "General");

        await repo.CreateAsync(entity);

        (await repo.GetAllAsync()).Should().ContainSingle();
        (await repo.GetByIdAsync(1))!.DFDClasif.Should().Be("General");
    }

    [Fact]
    public async Task SeFormaEnvioRepository_ShouldPersistAndFindById()
    {
        using var db = CreateDbContext();
        var repo = new SeFormaEnvioRepository(db);
        var entity = new SeFormaEnvio(2, "Correo");

        await repo.CreateAsync(entity);

        (await repo.GetAllAsync()).Should().ContainSingle();
        (await repo.GetByIdAsync(2))!.FormaEnvio.Should().Be("Correo");
    }

    [Fact]
    public async Task SeFordocRepository_ShouldPersistAndList()
    {
        using var db = CreateDbContext();
        var repo = new SeFordocRepository(db);
        var entity = new SeFordoc(1, 2, 3, "Documento", 4, new DateTime(2026, 5, 20), 5, 1, 0, 1, "FMT");

        await repo.CreateAsync(entity);

        (await repo.GetAllAsync()).Should().ContainSingle();
        var saved = (await repo.GetByIdAsync(1))!;
        saved.TipoDesc.Should().Be("Documento");
        saved.CorrFecha.Should().Be(DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc));
    }

    [Fact]
    public async Task SeForplaRepository_ShouldPersistAndFindById()
    {
        using var db = CreateDbContext();
        var repo = new SeForplaRepository(db);
        var entity = new SeForpla("PLA-01", "USR01", 2, "Plantilla", new byte[] { 1, 2 }, "Sistema", null, ".docx", 8.5, 11.0);

        await repo.CreateAsync(entity);

        (await repo.GetAllAsync()).Should().ContainSingle();
        (await repo.GetByIdAsync("PLA-01"))!.NomForm.Should().Be("Plantilla");
    }

    [Fact]
    public async Task SeCorforRepository_ShouldPersistAndDelete()
    {
        using var db = CreateDbContext();
        var repo = new SeCorforRepository(db);
        var entity = new SeCorfor("COR-01", 7, "Correlativo", new DateTime(2026, 5, 20));

        await repo.CreateAsync(entity);
        await repo.DeleteAsync(entity);

        (await repo.GetByIdAsync("COR-01")).Should().BeNull();
    }

    [Fact]
    public async Task SeTiptarRepository_ShouldPersistAndDelete()
    {
        using var db = CreateDbContext();
        var repo = new SeTiptarRepository(db);
        var entity = new SeTiptar("A01", "Obs", "Desc");

        await repo.CreateAsync(entity);
        await repo.DeleteAsync(entity);

        (await repo.GetByIdAsync("A01")).Should().BeNull();
    }
}
