using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class SeremRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"SeremRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_WithTipoFilter_ShouldReturnOnlyMatchingRemitentes()
    {
        using var db = CreateDbContext();
        db.Add(new SeremTipo("A01", "Municipales"));
        db.Add(new SeremTipo("B01", "Externos"));
        db.Add(new Serem("REM-001", "A01", "Municipalidad"));
        db.Add(new Serem("REM-002", "B01", "Privado"));
        await db.SaveChangesAsync();

        var repo = new SeremRepository(db);

        var result = await repo.GetAllAsync("A01");

        result.Should().ContainSingle();
        result.Single().RemTipo.Should().Be("A01");
    }

    [Fact]
    public async Task CreateAndGetByIdAsync_ShouldIncludeTipoNavigation()
    {
        using var db = CreateDbContext();
        db.Add(new SeremTipo("A01", "Municipales"));
        await db.SaveChangesAsync();
        var repo = new SeremRepository(db);
        var serem = new Serem("REM-001", "A01", "Municipalidad");

        await repo.CreateAsync(serem);

        var saved = await repo.GetByIdAsync("REM-001");
        saved.Should().NotBeNull();
        saved!.Tipo.RemDesc.Should().Be("Municipales");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveRemitente()
    {
        using var db = CreateDbContext();
        db.Add(new SeremTipo("A01", "Municipales"));
        var serem = new Serem("REM-001", "A01", "Municipalidad");
        db.Add(serem);
        await db.SaveChangesAsync();
        var repo = new SeremRepository(db);

        await repo.DeleteAsync(serem);

        (await repo.GetByIdAsync("REM-001")).Should().BeNull();
    }
}
