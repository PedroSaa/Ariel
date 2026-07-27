using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class UsuarioTests
{
    [Fact]
    public void Crear_WithDefaultValues_SetsFailedLoginAttemptsToZero()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.FailedLoginAttempts.Should().Be(0);
    }

    [Fact]
    public void Crear_WithDefaultValues_HasRutNull()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.Rut.Should().BeNull();
    }

    [Fact]
    public void Crear_WithDefaultValues_HasLockedUntilNull()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.LockedUntil.Should().BeNull();
    }

    [Fact]
    public void Crear_WithDefaultValues_HasLastLoginNull()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.LastLogin.Should().BeNull();
    }

    [Fact]
    public void Crear_WithDefaultValues_HasRefreshTokenHashNull()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.RefreshTokenHash.Should().BeNull();
    }

    [Fact]
    public void IncrementFailedLogin_IncreasesAttemptsByOne()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.IncrementFailedLogin();
        usuario.FailedLoginAttempts.Should().Be(1);

        usuario.IncrementFailedLogin();
        usuario.FailedLoginAttempts.Should().Be(2);
    }

    [Fact]
    public void ResetFailedLogin_SetsAttemptsToZeroAndClearsLockedUntil()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);
        usuario.IncrementFailedLogin();
        usuario.IncrementFailedLogin();
        usuario.Bloquear();

        usuario.ResetFailedLogin();

        usuario.FailedLoginAttempts.Should().Be(0);
        usuario.LockedUntil.Should().BeNull();
    }

    [Fact]
    public void Bloquear_SetsLockedUntilToUtcPlus30Minutes()
    {
        var before = DateTime.UtcNow;
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.Bloquear();

        usuario.LockedUntil.Should().NotBeNull();
        usuario.LockedUntil!.Value.Should().BeAfter(before.AddMinutes(29));
        usuario.LockedUntil!.Value.Should().BeBefore(before.AddMinutes(31));
    }

    [Fact]
    public void SetLastLogin_UpdatesLastLoginToUtcNow()
    {
        var before = DateTime.UtcNow;
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.SetLastLogin();

        usuario.LastLogin.Should().NotBeNull();
        usuario.LastLogin!.Value.Should().BeAfter(before.AddSeconds(-1));
        usuario.LastLogin!.Value.Should().BeBefore(before.AddSeconds(1));
    }

    [Fact]
    public void SetRefreshToken_WithPlainToken_StoresSha256Hash()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);
        var plainToken = "my-plain-refresh-token-value";
        var expiry = DateTime.UtcNow.AddDays(7);

        usuario.SetRefreshToken(plainToken, expiry);

        // Should NOT store plaintext
        usuario.RefreshTokenHash.Should().NotBe(plainToken);
        // Should be a SHA256 hash (64 hex chars = 32 bytes)
        usuario.RefreshTokenHash.Should().MatchRegex("^[A-Fa-f0-9]{64}$");
        usuario.RefreshTokenExpiry.Should().BeCloseTo(expiry, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void ClearRefreshToken_ClearsHashAndExpiry()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);
        usuario.SetRefreshToken("some-token", DateTime.UtcNow.AddDays(7));

        usuario.ClearRefreshToken();

        usuario.RefreshTokenHash.Should().BeNull();
        usuario.RefreshTokenExpiry.Should().BeNull();
    }

    [Fact]
    public void Crear_WithDefaultValues_HasAuthSessionVersionZero()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.AuthSessionVersion.Should().Be(0);
    }

    [Fact]
    public void RevokeAuthSessions_IncrementsVersionAndClearsRefreshToken()
    {
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);
        usuario.SetRefreshToken("some-token", DateTime.UtcNow.AddDays(7));

        usuario.RevokeAuthSessions();

        usuario.AuthSessionVersion.Should().Be(1);
        usuario.RefreshTokenHash.Should().BeNull();
        usuario.RefreshTokenExpiry.Should().BeNull();
    }

    [Theory]
    [InlineData(15)]
    [InlineData(45)]
    [InlineData(120)]
    public void Bloquear_WithDurationInMinutes_SetsLockedUntilToUtcPlusDuration(int durationMinutes)
    {
        var before = DateTime.UtcNow;
        var usuario = Usuario.Crear(Guid.NewGuid(), "Test User", "test@docflow.cl", RolUsuario.Usuario);

        usuario.Bloquear(durationMinutes);

        usuario.LockedUntil.Should().NotBeNull();
        usuario.LockedUntil!.Value.Should().BeAfter(before.AddMinutes(durationMinutes - 1));
        usuario.LockedUntil!.Value.Should().BeBefore(before.AddMinutes(durationMinutes + 1));
        usuario.ActualizadoEn.Should().BeAfter(before.AddSeconds(-1));
    }
}
