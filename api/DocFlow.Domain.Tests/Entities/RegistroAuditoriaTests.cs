using DocFlow.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class RegistroAuditoriaTests
{
    [Fact]
    public void Crear_WithIpAndUserAgent_Should_SetNewProperties()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();
        var ip = "192.168.1.1";
        var userAgent = "Mozilla/5.0";

        // Act
        var registro = RegistroAuditoria.Crear(
            usuarioId, "Login", "Usuario", "usr-1", "Inicio de sesión", ip, userAgent);

        // Assert
        registro.DireccionIp.Should().Be(ip);
        registro.UserAgent.Should().Be(userAgent);
        registro.UsuarioId.Should().Be(usuarioId);
        registro.Accion.Should().Be("Login");
        registro.Entidad.Should().Be("Usuario");
        registro.EntidadId.Should().Be("usr-1");
        registro.Detalle.Should().Be("Inicio de sesión");
        registro.CreadoEn.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        registro.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Crear_WithNullIpAndUserAgent_Should_SetNull()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();

        // Act
        var registro = RegistroAuditoria.Crear(
            usuarioId, "Logout", "Usuario", "usr-2", "Cierre de sesión", null, null);

        // Assert
        registro.DireccionIp.Should().BeNull();
        registro.UserAgent.Should().BeNull();
    }

    [Fact]
    public void Crear_OldOverload_Should_LeaveNewPropertiesNull()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();

        // Act
        var registro = RegistroAuditoria.Crear(
            usuarioId, "Login", "Usuario", "usr-3", "Acceso");

        // Assert — backward compat
        registro.DireccionIp.Should().BeNull();
        registro.UserAgent.Should().BeNull();
        registro.UsuarioId.Should().Be(usuarioId);
        registro.Accion.Should().Be("Login");
    }

    [Fact]
    public void Crear_WithIPv6_Should_SetCorrectly()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();
        var ipv6 = "2001:db8::1";

        // Act
        var registro = RegistroAuditoria.Crear(
            usuarioId, "Update", "Config", "cfg-1", "Actualizado", ipv6, null);

        // Assert
        registro.DireccionIp.Should().Be(ipv6);
        registro.UserAgent.Should().BeNull();
    }

    [Fact]
    public void Crear_WithLongUserAgent_Should_SetCorrectly()
    {
        // Arrange
        var usuarioId = Guid.NewGuid();
        var longUa = new string('A', 500);

        // Act
        var registro = RegistroAuditoria.Crear(
            usuarioId, "Export", "Reporte", "rpt-1", "Exportado", null, longUa);

        // Assert
        registro.UserAgent.Should().Be(longUa);
        registro.DireccionIp.Should().BeNull();
    }
}
