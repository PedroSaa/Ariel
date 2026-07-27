using DocFlow.Application.Common.Authorization;
using FluentAssertions;
using Xunit;

namespace DocFlow.Application.Tests.Common.Authorization;

public class PermissionCatalogTests
{
    [Fact]
    public void Export_ReturnsCanonicalPermissionsWithAliasMetadata()
    {
        var catalog = PermissionCatalog.Export();

        catalog.Should().HaveCount(53);
        catalog.Should().ContainSingle(p =>
            p.Name == "admin.config.ver" &&
            p.Group == "admin" &&
            p.Label == "Ver configuración" &&
            p.Aliases.Contains("admin.configuracion"));
        catalog.Should().ContainSingle(p =>
            p.Name == "admin.catalogos.ver" &&
            p.Group == "admin" &&
            p.Label == "Ver catálogos" &&
            p.Aliases.Contains("admin.catalogos"));
    }

    [Fact]
    public void Seed_ReturnsCanonicalAndLegacyDefinitionsForBackendSeeding()
    {
        var catalog = PermissionCatalog.Seed();

        catalog.Should().HaveCount(58);
        catalog.Should().ContainSingle(p => p.Name == "admin.configuracion" && p.IsLegacyAlias && p.CanonicalName == "admin.config.ver");
        catalog.Should().ContainSingle(p => p.Name == "admin.respaldos" && p.IsLegacyAlias && p.CanonicalName == "admin.respaldos.ver");
    }

    [Theory]
    [InlineData("admin.configuracion", "admin.config.ver")]
    [InlineData("admin.respaldos", "admin.respaldos.ver")]
    [InlineData("admin.catalogos", "admin.catalogos.ver")]
    public void TryNormalize_MapsLegacyAliasesToCanonicalPermissionNames(string legacyName, string canonicalName)
    {
        var result = PermissionCatalog.TryNormalize(legacyName, out var normalized);

        result.Should().BeTrue();
        normalized.Should().Be(canonicalName);
    }
}
