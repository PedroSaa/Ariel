using DocFlow.Infrastructure.Services;
using FluentAssertions;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Services;

public sealed class SmtpOptionsTests
{
    [Fact]
    public void IsUsable_False_WhenDisabled()
    {
        new SmtpOptions { Enabled = false, Host = "smtp.example.cl" }.IsUsable.Should().BeFalse();
    }

    [Fact]
    public void IsUsable_False_WhenEnabledButNoHost()
    {
        new SmtpOptions { Enabled = true, Host = "" }.IsUsable.Should().BeFalse();
    }

    [Fact]
    public void IsUsable_True_WhenEnabledWithHost()
    {
        new SmtpOptions { Enabled = true, Host = "smtp.example.cl" }.IsUsable.Should().BeTrue();
    }

    [Fact]
    public void Defaults_AreSafe()
    {
        var options = new SmtpOptions();
        options.Enabled.Should().BeFalse();
        options.IsUsable.Should().BeFalse();
        options.Port.Should().Be(587);
        options.UseStartTls.Should().BeTrue();
    }
}
