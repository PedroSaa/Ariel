using DocFlow.Domain.DomainEvents;
using FluentAssertions;
using MediatR;
using Xunit;

namespace DocFlow.Domain.Tests.DomainEvents;

public class DomainEventRecordsTests
{
    [Fact]
    public void UsuarioAutenticadoEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var ip = "192.168.1.1";
        var metodo = "password";

        var evt = new UsuarioAutenticadoEvent(usuarioId, ip, metodo);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.Ip.Should().Be(ip);
        evt.Metodo.Should().Be(metodo);
    }

    [Fact]
    public void UsuarioAutenticadoEvent_ShouldImplementINotification()
    {
        var evt = new UsuarioAutenticadoEvent(Guid.NewGuid(), "::1", "claveunica");

        evt.Should().BeAssignableTo<INotification>();
    }

    [Fact]
    public void UsuarioBloqueadoEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var duracion = 30;
        var intentos = 5;
        var origen = "manual";

        var evt = new UsuarioBloqueadoEvent(usuarioId, duracion, intentos, origen);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.DuracionMinutos.Should().Be(duracion);
        evt.IntentosFallidos.Should().Be(intentos);
        evt.Origen.Should().Be(origen);
    }

    [Fact]
    public void UsuarioBloqueadoEvent_OriginCanBeAutoOrManual()
    {
        var auto = new UsuarioBloqueadoEvent(Guid.NewGuid(), 30, 5, "auto");
        var manual = new UsuarioBloqueadoEvent(Guid.NewGuid(), 30, 5, "manual");

        auto.Origen.Should().Be("auto");
        manual.Origen.Should().Be("manual");
    }

    [Fact]
    public void UsuarioBloqueadoEvent_ShouldImplementINotification()
    {
        var evt = new UsuarioBloqueadoEvent(Guid.NewGuid(), 30, 5, "auto");

        evt.Should().BeAssignableTo<INotification>();
    }

    [Fact]
    public void MFAActivadoEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var accion = "activar";

        var evt = new MFAActivadoEvent(usuarioId, accion);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.Accion.Should().Be(accion);
    }

    [Fact]
    public void MFAActivadoEvent_ShouldImplementINotification()
    {
        var evt = new MFAActivadoEvent(Guid.NewGuid(), "desactivar");

        evt.Should().BeAssignableTo<INotification>();
    }

    [Fact]
    public void SesionCerradaEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var ip = "10.0.0.1";

        var evt = new SesionCerradaEvent(usuarioId, ip);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.Ip.Should().Be(ip);
    }

    [Fact]
    public void SesionCerradaEvent_ShouldImplementINotification()
    {
        var evt = new SesionCerradaEvent(Guid.NewGuid(), "10.0.0.1");

        evt.Should().BeAssignableTo<INotification>();
    }

    [Fact]
    public void RefreshTokenRotadoEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var expirado = true;

        var evt = new RefreshTokenRotadoEvent(usuarioId, expirado);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.TokenExpirado.Should().Be(expirado);
    }

    [Fact]
    public void RefreshTokenRotadoEvent_ShouldImplementINotification()
    {
        var evt = new RefreshTokenRotadoEvent(Guid.NewGuid(), false);

        evt.Should().BeAssignableTo<INotification>();
    }

    [Fact]
    public void PasswordCambiadoEvent_ShouldBeRecordWithCorrectProperties()
    {
        var usuarioId = Guid.NewGuid();
        var adminId = Guid.NewGuid();

        var evt = new PasswordCambiadoEvent(usuarioId, "admin", adminId);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.IniciadoPor.Should().Be("admin");
        evt.AdminId.Should().Be(adminId);
    }

    [Fact]
    public void PasswordCambiadoEvent_AdminIdIsNullWhenSelfChange()
    {
        var usuarioId = Guid.NewGuid();

        var evt = new PasswordCambiadoEvent(usuarioId, "usuario", null);

        evt.UsuarioId.Should().Be(usuarioId);
        evt.IniciadoPor.Should().Be("usuario");
        evt.AdminId.Should().BeNull();
    }

    [Fact]
    public void PasswordCambiadoEvent_ShouldImplementINotification()
    {
        var evt = new PasswordCambiadoEvent(Guid.NewGuid(), "usuario", null);

        evt.Should().BeAssignableTo<INotification>();
    }
}
