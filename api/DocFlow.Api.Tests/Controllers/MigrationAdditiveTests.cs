using System.Reflection;
using DocFlow.Infrastructure.Data.Migrations;
using FluentAssertions;
using Xunit;

namespace DocFlow.Api.Tests.Controllers;

/// <summary>
/// Verifies that the InitialCreate migration properly creates all tables
/// including the claveunica_id column on usuarios.
/// </summary>
public class MigrationAdditiveTests
{
    [Fact]
    public void InitialCreate_Migration_Class_Exists()
    {
        // Verify the migration class exists in the consolidated namespace
        var migrationType = typeof(InitialCreate);
        migrationType.Should().NotBeNull();
        migrationType.Name.Should().Be("InitialCreate");
    }

    [Fact]
    public void InitialCreate_Should_Have_ClaveUnicaId_In_Usuarios_Table()
    {
        var migrationCode = GetMigrationSource();

        // The usuarios table creation should contain claveunica_id
        migrationCode.Should().Contain("claveunica_id");
        migrationCode.Should().Contain("nullable: true");

        // Extract only the Up() method (text before first occurrence of "Down(")
        var downIdx = migrationCode.IndexOf("Down(", StringComparison.Ordinal);
        downIdx.Should().BeGreaterThan(0, "Should find Down() method");
        var upBody = migrationCode[..downIdx];

        // Up() should only CreateTable — never drop anything
        upBody.Should().NotContain("DropColumn");
        upBody.Should().NotContain("DropTable");
        upBody.Should().NotContain("DropForeignKey");
        upBody.Should().NotContain("DropIndex");
        upBody.Should().NotContain("DropPrimaryKey");
    }

    [Fact]
    public void InitialCreate_Should_Create_All_Required_Tables()
    {
        var migrationCode = GetMigrationSource();

        // Core domain tables
        migrationCode.Should().Contain("CreateTable");
        migrationCode.Should().Contain("usuarios");
        migrationCode.Should().Contain("documentos");
        migrationCode.Should().Contain("expedientes");
        migrationCode.Should().Contain("departamentos");
        migrationCode.Should().Contain("roles");

        // RBAC tables
        migrationCode.Should().Contain("permisos");
        migrationCode.Should().Contain("roles_permisos");
    }

    private static string GetMigrationSource()
    {
        // Read the migration file directly from disk
        var projectDir = AppDomain.CurrentDomain.BaseDirectory;
        // Navigate up to solution root to find the migration file
        var dir = new DirectoryInfo(projectDir);
        while (dir != null && !dir.GetFiles("*.sln").Any())
            dir = dir.Parent;

        dir.Should().NotBeNull("Should find solution root");

        var migrationPath = Path.Combine(
            dir!.FullName, "DocFlow.Infrastructure",
            "Migrations", "20260518034506_InitialCreate.cs");

        File.Exists(migrationPath).Should().BeTrue($"Migration file should exist at {migrationPath}");

        return File.ReadAllText(migrationPath);
    }
}
