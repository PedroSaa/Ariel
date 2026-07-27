using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class CatalogoCategoriaRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"CatalogoCategoriaRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        using var db = CreateDbContext();
        var repo = new CatalogoCategoriaRepository(db);

        var result = await repo.GetAllAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_PersistsCategoria()
    {
        using var db = CreateDbContext();
        var repo = new CatalogoCategoriaRepository(db);
        var categoria = new CatalogoCategoria(10, "General");

        await repo.CreateAsync(categoria);

        var saved = await db.Set<CatalogoCategoria>().FindAsync(10);
        saved.Should().NotBeNull();
        saved!.CatDesc.Should().Be("General");
    }

    [Fact]
    public async Task GetByIdAsync_WithSubcategorias_ReturnsIncludedChildren()
    {
        using var db = CreateDbContext();
        var categoria = new CatalogoCategoria(11, "Soporte");
        var subcategoria = new CatalogoSubcategoria(11, 1, "Mesa", null);
        db.Add(categoria);
        db.Add(subcategoria);
        await db.SaveChangesAsync();
        var repo = new CatalogoCategoriaRepository(db);

        var result = await repo.GetByIdAsync(11);

        result.Should().NotBeNull();
        result!.Subcategorias.Should().ContainSingle();
    }
}
