using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace DocFlow.Domain.Tests.Entities;

public class EmailCuentaTests
{
    [Fact]
    public void Crear_ShouldSetConnectionFields_AndEstadoActiva()
    {
        var id = Guid.NewGuid();

        var cuenta = EmailCuenta.Crear(
            id,
            "Mesa de Partes",
            ProtocoloEmail.Imap,
            "imap.municipalidad.cl",
            993,
            usarSsl: true,
            "mesa@municipalidad.cl",
            "secret-ref:email/mesa");

        cuenta.Id.Should().Be(id);
        cuenta.Nombre.Should().Be("Mesa de Partes");
        cuenta.Protocolo.Should().Be(ProtocoloEmail.Imap);
        cuenta.Host.Should().Be("imap.municipalidad.cl");
        cuenta.Puerto.Should().Be(993);
        cuenta.UsarSsl.Should().BeTrue();
        cuenta.Usuario.Should().Be("mesa@municipalidad.cl");
        cuenta.CredencialProtegida.Should().Be("secret-ref:email/mesa");
        cuenta.Estado.Should().Be(EstadoEmailCuenta.Activa);
        cuenta.PuedeImportar().Should().BeTrue();
    }

    [Fact]
    public void Desactivar_ShouldBlockImports()
    {
        var cuenta = CreateCuenta();

        cuenta.Desactivar();

        cuenta.Estado.Should().Be(EstadoEmailCuenta.Inactiva);
        cuenta.PuedeImportar().Should().BeFalse();
    }

    [Fact]
    public void Activar_ShouldRecoverFromInactiveOrError()
    {
        var cuenta = CreateCuenta();
        cuenta.Desactivar();

        cuenta.Activar();

        cuenta.Estado.Should().Be(EstadoEmailCuenta.Activa);
        cuenta.PuedeImportar().Should().BeTrue();
    }

    [Fact]
    public void MarcarError_ShouldBlockImports()
    {
        var cuenta = CreateCuenta();

        cuenta.MarcarError();

        cuenta.Estado.Should().Be(EstadoEmailCuenta.Error);
        cuenta.PuedeImportar().Should().BeFalse();
    }

    private static EmailCuenta CreateCuenta() => EmailCuenta.Crear(
        Guid.NewGuid(),
        "Mesa de Partes",
        ProtocoloEmail.Imap,
        "imap.municipalidad.cl",
        993,
        usarSsl: true,
        "mesa@municipalidad.cl",
        "secret-ref:email/mesa");
}
