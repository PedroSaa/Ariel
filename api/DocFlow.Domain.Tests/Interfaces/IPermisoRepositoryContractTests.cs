using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Interfaces;

/// <summary>
/// Contract tests verifying IPermisoRepository interface defines expected methods.
/// These tests ensure the interface compiles and has the correct signatures.
/// The actual behavioral testing is done in Infrastructure tests with InMemory DB.
/// </summary>
public class IPermisoRepositoryContractTests
{
    [Fact]
    public void Interface_DefinesGetAllAsync()
    {
        // Act
        var method = typeof(IPermisoRepository).GetMethod("GetAllAsync");

        // Assert
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task<IReadOnlyList<Domain.Entities.Permiso>>));
    }

    [Fact]
    public void Interface_DefinesGetByIdAsync()
    {
        // Act
        var method = typeof(IPermisoRepository).GetMethod("GetByIdAsync");

        // Assert
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task<Domain.Entities.Permiso?>));
        method.GetParameters().Should().ContainSingle(p => p.ParameterType == typeof(Guid));
    }

    [Fact]
    public void Interface_DefinesGetByRolIdAsync()
    {
        // Act
        var method = typeof(IPermisoRepository).GetMethod("GetByRolIdAsync");

        // Assert
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task<IReadOnlyList<Domain.Entities.Permiso>>));
        method.GetParameters().Should().ContainSingle(p => p.ParameterType == typeof(Guid));
    }

    [Fact]
    public void Interface_DefinesUpdateRolPermisosAsync()
    {
        // Act
        var method = typeof(IPermisoRepository).GetMethod("UpdateRolPermisosAsync");

        // Assert
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task));
        var parameters = method.GetParameters();
        parameters.Should().Contain(p => p.ParameterType == typeof(Guid));
        parameters.Should().Contain(p => p.ParameterType == typeof(IEnumerable<Guid>));
    }
}
