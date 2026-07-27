using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class SeremTipoRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"SeremTipoRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task CreateAndGetByIdAsync_ShouldPersistAndIncludeChildren()
    {
        using var db = CreateDbContext();
        var tipo = new SeremTipo("A01", "Remitentes");
        db.Add(tipo);
        db.Add(new Serem("REM-001", "A01", "Municipalidad"));
        await db.SaveChangesAsync();

        var repo = new SeremTipoRepository(db);

        var result = await repo.GetByIdAsync("A01");

        result.Should().NotBeNull();
        result!.Serems.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveTipo()
    {
        using var db = CreateDbContext();
        var tipo = new SeremTipo("A01", "Remitentes");
        db.Add(tipo);
        await db.SaveChangesAsync();
        var repo = new SeremTipoRepository(db);

        await repo.DeleteAsync(tipo);

        (await repo.GetByIdAsync("A01")).Should().BeNull();
    }
}
