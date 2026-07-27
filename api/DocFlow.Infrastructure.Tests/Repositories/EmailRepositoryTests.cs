using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using DocFlow.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

namespace DocFlow.Infrastructure.Tests.Repositories;

public class EmailRepositoryTests : IDisposable
{
    private readonly DocFlowDbContext _db;
    private readonly EmailRepository _repo;

    public EmailRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<DocFlowDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _db = new DocFlowDbContext(options);
        _repo = new EmailRepository(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddMensajeAsync_Should_Ignore_Duplicate_MessageId_For_Same_Account()
    {
        var cuenta = CreateCuenta();
        await _repo.AddCuentaAsync(cuenta);
        var first = CreateMensaje(cuenta.Id, "msg-1");
        var duplicate = CreateMensaje(cuenta.Id, "msg-1");

        await _repo.AddMensajeAsync(first);
        await _repo.AddMensajeAsync(duplicate);

        _db.EmailMensajes.Should().ContainSingle(m => m.CuentaId == cuenta.Id && m.MessageId == "msg-1");
    }

    [Fact]
    public async Task GetReglasActivasAsync_Should_Return_Only_Active_Rules_In_Order()
    {
        var cuenta = CreateCuenta();
        await _repo.AddCuentaAsync(cuenta);
        var first = EmailClassificationRule.Crear(Guid.NewGuid(), cuenta.Id, "First", TipoReglaEmail.AsuntoContiene, "a", TipoFormato.MEM, 1);
        var second = EmailClassificationRule.Crear(Guid.NewGuid(), cuenta.Id, "Second", TipoReglaEmail.AsuntoContiene, "b", TipoFormato.OFI, 2);
        var inactive = EmailClassificationRule.Crear(Guid.NewGuid(), cuenta.Id, "Inactive", TipoReglaEmail.AsuntoContiene, "c", TipoFormato.RES, 0);
        inactive.Desactivar();

        await _repo.AddReglaAsync(second);
        await _repo.AddReglaAsync(inactive);
        await _repo.AddReglaAsync(first);

        var result = await _repo.GetReglasActivasAsync(cuenta.Id);

        result.Should().HaveCount(2);
        result.Select(r => r.Id).Should().Equal(first.Id, second.Id);
    }

    [Fact]
    public async Task GetPollingLogsAsync_Should_Filter_And_Page_By_Account()
    {
        var cuenta = CreateCuenta();
        var other = CreateCuenta();
        await _repo.AddCuentaAsync(cuenta);
        await _repo.AddCuentaAsync(other);
        await _repo.AddPollingLogAsync(CompletedLog(cuenta.Id, 2, 2, 0));
        await _repo.AddPollingLogAsync(CompletedLog(other.Id, 1, 1, 0));

        var result = await _repo.GetPollingLogsAsync(cuenta.Id);

        result.Total.Should().Be(1);
        result.Items.Should().ContainSingle(l => l.CuentaId == cuenta.Id);
    }

    private static EmailCuenta CreateCuenta()
    {
        return EmailCuenta.Crear(
            Guid.NewGuid(), "Mesa de partes", ProtocoloEmail.Imap, "imap.example.com",
            993, true, $"mesa-{Guid.NewGuid()}@example.com", "secret-ref");
    }

    private static EmailMensaje CreateMensaje(Guid cuentaId, string messageId)
    {
        return EmailMensaje.Crear(
            Guid.NewGuid(), cuentaId, messageId, "a@example.com", "Asunto", "Preview",
            DateTime.UtcNow, false);
    }

    private static EmailPollingLog CompletedLog(Guid cuentaId, int recibidos, int procesados, int errores)
    {
        var log = EmailPollingLog.Iniciar(Guid.NewGuid(), cuentaId);
        log.Completar(recibidos, procesados, errores);
        return log;
    }
}
