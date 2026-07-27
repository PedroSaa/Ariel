using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class DepartamentoRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"DepartamentoRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task ExistsByNombreAsync_Should_Be_CaseInsensitive_And_Trimmed()
    {
        using var db = CreateDbContext();
        db.Departamentos.Add(Departamento.Crear(Guid.NewGuid(), "Oficina de Partes", "OFP"));
        await db.SaveChangesAsync();

        var repo = new DepartamentoRepository(db);

        (await repo.ExistsByNombreAsync(" oficina de partes ")).Should().BeTrue();
        (await repo.ExistsByNombreAsync("OFICINA DE PARTES")).Should().BeTrue();
        (await repo.ExistsByNombreAsync("Finanzas")).Should().BeFalse();
    }

    [Fact]
    public async Task ExistsByCodigoAsync_Should_Be_CaseInsensitive_And_Trimmed()
    {
        using var db = CreateDbContext();
        db.Departamentos.Add(Departamento.Crear(Guid.NewGuid(), "Operaciones", "OFP"));
        await db.SaveChangesAsync();

        var repo = new DepartamentoRepository(db);

        (await repo.ExistsByCodigoAsync(" ofp ")).Should().BeTrue();
        (await repo.ExistsByCodigoAsync("OFP")).Should().BeTrue();
        (await repo.ExistsByCodigoAsync("FIN")).Should().BeFalse();
    }
}
