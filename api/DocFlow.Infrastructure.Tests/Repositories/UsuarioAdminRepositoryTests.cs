using System.Reflection;
using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class UsuarioAdminRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"UsuarioAdminRepoTest_{Guid.NewGuid()}")
            .Options;

        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task GetPaginatedAsync_WhenSearchProvided_FiltersByMatchingUserData()
    {
        using var db = CreateDbContext();
        SeedUser(db, "ada", "Ada", "Lovelace", "ada@docflow.cl", "12.345.678-9");
        var matchingId = SeedUser(db, "grace", "Grace", "Hopper", "grace@docflow.cl", "9.876.543-2");
        await db.SaveChangesAsync();

        var repo = new UsuarioAdminRepository(db);

        var (items, total) = await repo.GetPaginatedAsync(1, 20, null, null, null, "grace", CancellationToken.None);

        total.Should().Be(1);
        items.Should().ContainSingle(x => x.UsuarioId == matchingId);
    }

    private static Guid SeedUser(DocFlowDbContext db, string usucod, string nombres, string apellidoPaterno, string correo, string rut)
    {
        var id = Guid.NewGuid();
        var personal = SePersonal.Crear(usucod, $"{nombres} {apellidoPaterno}", rut: rut, correo: correo, estado: true);
        var usuario = SeUsuari.Crear(
            id,
            usucod,
            "hashed-password",
            null,
            null,
            estadoCuenta: true);

        usuario.VincularPersonal(personal);
        db.Add(personal);
        db.Add(usuario);

        return id;
    }
}
