using DocFlow.Domain.Entities;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class RolRepositoryTests
{
    private static DocFlowDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase($"RolTestDb_{Guid.NewGuid()}")
            .Options;
        return new DocFlowDbContext(options);
    }

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        using var db = CreateDbContext();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetAllAsync();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetAllAsync_WithRoles_ReturnsAllRoles()
    {
        // Arrange
        using var db = CreateDbContext();
        db.Set<Rol>().AddRange(
            new Rol(Guid.NewGuid(), "Admin", "Administrador"),
            new Rol(Guid.NewGuid(), "User", "Usuario regular"));
        await db.SaveChangesAsync();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateAsync_PersistsRol()
    {
        // Arrange
        using var db = CreateDbContext();
        var repo = new RolRepository(db);
        var rol = new Rol(Guid.NewGuid(), "Operador", "Operador del sistema");

        // Act
        await repo.CreateAsync(rol);
        var saved = await db.Set<Rol>().FindAsync(rol.Id);

        // Assert
        saved.Should().NotBeNull();
        saved!.Nombre.Should().Be("Operador");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsRol()
    {
        // Arrange
        using var db = CreateDbContext();
        var id = Guid.NewGuid();
        db.Set<Rol>().Add(new Rol(id, "Admin", "Admin role"));
        await db.SaveChangesAsync();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetByIdAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.Nombre.Should().Be("Admin");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
    {
        // Arrange
        using var db = CreateDbContext();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_ModifiesRol()
    {
        // Arrange
        using var db = CreateDbContext();
        var id = Guid.NewGuid();
        var rol = new Rol(id, "Admin", "Original");
        db.Set<Rol>().Add(rol);
        await db.SaveChangesAsync();
        var repo = new RolRepository(db);

        // Act
        rol.Update("SuperAdmin", "Updated");
        await repo.UpdateAsync(rol);
        var saved = await db.Set<Rol>().FindAsync(id);

        // Assert
        saved!.Nombre.Should().Be("SuperAdmin");
        saved.Descripcion.Should().Be("Updated");
    }

    [Fact]
    public async Task GetByNombreAsync_WithExistingName_ReturnsRol()
    {
        // Arrange
        using var db = CreateDbContext();
        db.Set<Rol>().Add(new Rol(Guid.NewGuid(), "Admin", "Admin role"));
        await db.SaveChangesAsync();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetByNombreAsync("Admin");

        // Assert
        result.Should().NotBeNull();
        result!.Nombre.Should().Be("Admin");
    }

    [Fact]
    public async Task GetByNombreAsync_WithNonExistingName_ReturnsNull()
    {
        // Arrange
        using var db = CreateDbContext();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.GetByNombreAsync("NonExistent");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsByNombreAsync_WithExistingName_ReturnsTrue()
    {
        // Arrange
        using var db = CreateDbContext();
        db.Set<Rol>().Add(new Rol(Guid.NewGuid(), "Admin", ""));
        await db.SaveChangesAsync();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.ExistsByNombreAsync("Admin");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByNombreAsync_WithNonExistingName_ReturnsFalse()
    {
        // Arrange
        using var db = CreateDbContext();
        var repo = new RolRepository(db);

        // Act
        var result = await repo.ExistsByNombreAsync("NonExistent");

        // Assert
        result.Should().BeFalse();
    }
}
