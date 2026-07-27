using DocFlow.Application.Email.Commands.CreateEmailCuenta;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Commands.CreateEmailCuenta;

public class CreateEmailCuentaHandlerTests
{
    private readonly Mock<IEmailRepository> _repoMock = new();
    private readonly CreateEmailCuentaHandler _handler;

    public CreateEmailCuentaHandlerTests()
    {
        _handler = new CreateEmailCuentaHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Should_Create_Account_And_Return_Dto()
    {
        EmailCuenta? savedCuenta = null;

        _repoMock.Setup(r => r.AddCuentaAsync(
                It.IsAny<EmailCuenta>(), It.IsAny<CancellationToken>()))
            .Callback<EmailCuenta, CancellationToken>((c, _) => savedCuenta = c)
            .Returns(Task.CompletedTask);

        var cmd = new CreateEmailCuentaCommand(
            "Correo Institucional",
            ProtocoloEmail.Imap,
            "mail.institucion.cl",
            993,
            true,
            "user@institucion.cl",
            "P@ssw0rd!");

        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Should().NotBeNull();
        result.Nombre.Should().Be("Correo Institucional");
        result.Protocolo.Should().Be(ProtocoloEmail.Imap);
        result.Host.Should().Be("mail.institucion.cl");
        result.Puerto.Should().Be(993);
        result.UsarSsl.Should().BeTrue();
        result.Usuario.Should().Be("user@institucion.cl");
        result.Estado.Should().Be(EstadoEmailCuenta.Activa);
        result.Id.Should().NotBe(Guid.Empty);

        savedCuenta.Should().NotBeNull();
        savedCuenta!.Nombre.Should().Be("Correo Institucional");
        savedCuenta.PuedeImportar().Should().BeTrue();

        _repoMock.Verify(r => r.AddCuentaAsync(
            It.IsAny<EmailCuenta>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
