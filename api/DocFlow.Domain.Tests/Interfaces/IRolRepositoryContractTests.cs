using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Interfaces;

/// <summary>
/// Contract tests verifying the extended IRolRepository interface.
/// </summary>
public class IRolRepositoryContractTests
{
    [Fact]
    public void Interface_DefinesGetByIdWithPermisosAsync()
    {
        // Act
        var method = typeof(IRolRepository).GetMethod("GetByIdWithPermisosAsync");

        // Assert
        method.Should().NotBeNull();
        method!.ReturnType.Should().Be(typeof(Task<Domain.Entities.Rol?>));
        method.GetParameters().Should().ContainSingle(p => p.ParameterType == typeof(Guid));
    }
}
