using System.Threading.Channels;
using DocFlow.Application.Admin.Respaldos.Commands.TriggerRespaldo;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace DocFlow.Application.Tests.Admin.Respaldos.Commands.TriggerRespaldo;

public class TriggerRespaldoCommandHandlerTests
{
    private readonly Mock<IRespaldoRepository> _repoMock = new(MockBehavior.Strict);
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();
    private readonly TriggerRespaldoCommandHandler _handler;

    public TriggerRespaldoCommandHandlerTests()
    {
        var writer = _channel.Writer;
        _repoMock
            .Setup(r => r.GetRespaldoConfigAsync())
            .ReturnsAsync((RespaldoConfig?)null);
        _handler = new TriggerRespaldoCommandHandler(_repoMock.Object, writer);
    }

    [Fact]
    public async Task Should_Create_Pendiente_Respaldo_And_Enqueue()
    {
        Respaldo? savedRespaldo = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Respaldo>()))
            .Callback<Respaldo>(r => savedRespaldo = r)
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(new TriggerRespaldoCommand(), CancellationToken.None);

        // Assert handler result is Pendiente
        result.Should().NotBeNull();
        result.Estado.Should().Be(EstadoRespaldo.Pendiente);
        result.Nombre.Should().StartWith("Respaldo-");
        result.TamanioBytes.Should().Be(0);

        // Assert the entity was saved as Pendiente
        savedRespaldo.Should().NotBeNull();
        savedRespaldo!.Estado.Should().Be(EstadoRespaldo.Pendiente);

        // Assert the ID was enqueued
        var enqueuedId = await _channel.Reader.ReadAsync(CancellationToken.None);
        enqueuedId.Should().Be(result.Id);
    }

    [Fact]
    public async Task Should_Return_Dto_With_All_Fields()
    {
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Respaldo>()))
            .Returns(Task.CompletedTask);

        var result = await _handler.Handle(new TriggerRespaldoCommand(), CancellationToken.None);

        result.Should().NotBeNull();
        result.Id.Should().NotBe(Guid.Empty);
        result.Nombre.Should().NotBeNullOrEmpty();
        result.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        result.TamanioBytes.Should().Be(0);
        result.Estado.Should().Be(EstadoRespaldo.Pendiente);
        result.Ruta.Should().NotBeNullOrEmpty();
    }
}
