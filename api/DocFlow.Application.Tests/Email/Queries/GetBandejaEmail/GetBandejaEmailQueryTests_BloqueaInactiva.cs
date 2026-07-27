using DocFlow.Application.Email.Queries.GetBandejaEmail;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Email.Queries.GetBandejaEmail;

/// <summary>
/// Tests that the bandeja query blocks inactive or unreachable accounts.
/// </summary>
public class GetBandejaEmailQueryTests_BloqueaInactiva
{
    private readonly Mock<IEmailRepository> _repoMock = new();
    private readonly Mock<IEmailClientService> _clientMock = new();
    private readonly GetBandejaEmailHandler _handler;

    public GetBandejaEmailQueryTests_BloqueaInactiva()
    {
        _handler = new GetBandejaEmailHandler(_repoMock.Object, _clientMock.Object);
    }

    [Fact]
    public async Task Should_Throw_When_Account_NotFound()
    {
        var cuentaId = Guid.NewGuid();
        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EmailCuenta?)null);

        var query = new GetBandejaEmailQuery(cuentaId);
        var act = async () => await _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Should_Throw_When_Account_Is_Inactive()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Inactiva", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");
        cuenta.Desactivar();
        cuenta.PuedeImportar().Should().BeFalse();

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var query = new GetBandejaEmailQuery(cuentaId);
        var act = async () => await _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*no está activa*");
    }

    [Fact]
    public async Task Should_Throw_When_Account_Is_InError()
    {
        var cuentaId = Guid.NewGuid();
        var cuenta = EmailCuenta.Crear(
            cuentaId, "Error", ProtocoloEmail.Imap,
            "mail.cl", 993, true, "user@cl", "secret");
        cuenta.MarcarError();
        cuenta.PuedeImportar().Should().BeFalse();

        _repoMock.Setup(r => r.GetCuentaByIdAsync(cuentaId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(cuenta);

        var query = new GetBandejaEmailQuery(cuentaId);
        var act = async () => await _handler.Handle(query, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*no está activa*");
    }
}
