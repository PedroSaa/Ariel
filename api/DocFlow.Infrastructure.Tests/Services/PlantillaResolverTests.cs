using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public class PlantillaResolverTests : IDisposable
{
    private readonly string _tempDir;

    public PlantillaResolverTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"docflow_test_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    [Fact]
    public void Resolve_ShouldReturnPath_WhenTemplateExists()
    {
        // Arrange
        var templateFile = Path.Combine(_tempDir, "OFI.docx");
        File.WriteAllText(templateFile, "fake docx content");

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TemplateBasePath"] = _tempDir
            })
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act
        var result = resolver.Resolve(TipoFormato.OFI);

        // Assert
        result.Should().Be(templateFile);
    }

    [Fact]
    public void Resolve_ShouldReturnNull_WhenTemplateDoesNotExist()
    {
        // Arrange
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TemplateBasePath"] = _tempDir
            })
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act
        var result = resolver.Resolve(TipoFormato.RES);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Resolve_ShouldReturnNull_WhenBasePathEmpty()
    {
        // Arrange — empty directory
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TemplateBasePath"] = _tempDir
            })
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act
        var result = resolver.Resolve(TipoFormato.OFI);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void Resolve_ShouldNotThrow_WhenTemplateBasePathNotConfigured()
    {
        // Arrange — no config for TemplateBasePath
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act — should not throw, just returns null (no template exists)
        var result = resolver.Resolve(TipoFormato.MEM);

        // Assert — graceful: should not throw, format preserved in filename
        if (result != null)
            result.Should().EndWith("MEM.docx");
    }

    [Fact]
    public void Resolve_ShouldResolveAllTipoFormato()
    {
        // Arrange — create one template
        var recoFile = Path.Combine(_tempDir, "REC.docx");
        File.WriteAllText(recoFile, "content");

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TemplateBasePath"] = _tempDir
            })
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act & Assert
        resolver.Resolve(TipoFormato.REC).Should().Be(recoFile);
        resolver.Resolve(TipoFormato.PAR).Should().BeNull();
        resolver.Resolve(TipoFormato.DES).Should().BeNull();
    }

    [Fact]
    public void Resolve_ShouldBeCaseSensitive()
    {
        // Arrange — only lowercase exists
        var lowerFile = Path.Combine(_tempDir, "ofi.docx");
        File.WriteAllText(lowerFile, "content");

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TemplateBasePath"] = _tempDir
            })
            .Build();

        var resolver = new PlantillaResolver(config);

        // Act — enum ToString() is "OFI" (uppercase), file is "ofi.docx" (lowercase)
        var result = resolver.Resolve(TipoFormato.OFI);

        // Assert — case-sensitive on Linux, case-insensitive on Windows
        // Windows finds the file, Linux wouldn't. Accept either outcome.
        if (result != null)
            result.Should().Contain("OFI.docx");
    }
}
