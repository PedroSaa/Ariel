using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class CatalogoSubcategoriaRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"CatalogoSubcategoriaRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_WithCatCodFilter_ReturnsOnlyRequestedCategory()
    {
        using var db = CreateDbContext();
        db.Add(new CatalogoCategoria(1, "A"));
        db.Add(new CatalogoCategoria(2, "B"));
        db.Add(new CatalogoSubcategoria(1, 1, "Sub A", null));
        db.Add(new CatalogoSubcategoria(2, 1, "Sub B", null));
        await db.SaveChangesAsync();
        var repo = new CatalogoSubcategoriaRepository(db);

        var result = await repo.GetAllAsync(1);

        result.Should().HaveCount(1);
        result.Single().CatCod.Should().Be(1);
    }

    [Fact]
    public async Task CreateAndGetByIdAsync_PersistsCompositeKey()
    {
        using var db = CreateDbContext();
        db.Add(new CatalogoCategoria(7, "General"));
        await db.SaveChangesAsync();
        var repo = new CatalogoSubcategoriaRepository(db);
        var subcategoria = new CatalogoSubcategoria(7, 2, "Mesa", "Descripción");

        await repo.CreateAsync(subcategoria);

        var saved = await repo.GetByIdAsync(7, 2);
        saved.Should().NotBeNull();
        saved!.SubcatNombre.Should().Be("Mesa");
    }

    [Fact]
    public async Task DeleteAsync_RemovesSubcategoria()
    {
        using var db = CreateDbContext();
        db.Add(new CatalogoCategoria(9, "General"));
        var subcategoria = new CatalogoSubcategoria(9, 3, "Mesa", null);
        db.Add(subcategoria);
        await db.SaveChangesAsync();
        var repo = new CatalogoSubcategoriaRepository(db);

        await repo.DeleteAsync(subcategoria);

        (await repo.GetByIdAsync(9, 3)).Should().BeNull();
    }
}
