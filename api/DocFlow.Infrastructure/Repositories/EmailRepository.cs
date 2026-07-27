using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class EmailRepository : IEmailRepository
{
    private readonly DocFlowDbContext _db;

    public EmailRepository(DocFlowDbContext db) => _db = db;

    public async Task AddCuentaAsync(EmailCuenta cuenta, CancellationToken cancellationToken = default)
    {
        _db.EmailCuentas.Add(cuenta);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<EmailCuenta?> GetCuentaByIdAsync(Guid cuentaId, CancellationToken cancellationToken = default)
    {
        return _db.EmailCuentas.FirstOrDefaultAsync(c => c.Id == cuentaId, cancellationToken);
    }

    public async Task<IReadOnlyList<EmailCuenta>> GetCuentasAsync(
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = _db.EmailCuentas.AsQueryable();

        if (!incluirInactivas)
            query = query.Where(c => c.Estado == EstadoEmailCuenta.Activa);

        return await query.OrderBy(c => c.Nombre).ToListAsync(cancellationToken);
    }

    public async Task UpdateCuentaAsync(EmailCuenta cuenta, CancellationToken cancellationToken = default)
    {
        _db.EmailCuentas.Update(cuenta);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddMensajeAsync(EmailMensaje mensaje, CancellationToken cancellationToken = default)
    {
        if (await ExistsMensajeAsync(mensaje.CuentaId, mensaje.MessageId, cancellationToken))
            return;

        _db.EmailMensajes.Add(mensaje);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<EmailMensaje?> GetMensajeByIdAsync(Guid mensajeId, CancellationToken cancellationToken = default)
    {
        return _db.EmailMensajes.FirstOrDefaultAsync(m => m.Id == mensajeId, cancellationToken);
    }

    public Task<EmailMensaje?> GetMensajeByMessageIdAsync(
        Guid cuentaId,
        string messageId,
        CancellationToken cancellationToken = default)
    {
        return _db.EmailMensajes.FirstOrDefaultAsync(
            m => m.CuentaId == cuentaId && m.MessageId.ToLower() == messageId.ToLower(),
            cancellationToken);
    }

    public Task<bool> ExistsMensajeAsync(Guid cuentaId, string messageId, CancellationToken cancellationToken = default)
    {
        return _db.EmailMensajes.AnyAsync(
            m => m.CuentaId == cuentaId && m.MessageId.ToLower() == messageId.ToLower(),
            cancellationToken);
    }

    public async Task<(IReadOnlyList<EmailMensaje> Items, int Total)> GetMensajesAsync(
        Guid? cuentaId = null,
        EstadoEmailMensaje? estado = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.EmailMensajes.AsQueryable();

        if (cuentaId.HasValue)
            query = query.Where(m => m.CuentaId == cuentaId.Value);

        if (estado.HasValue)
            query = query.Where(m => m.Estado == estado.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(m => m.RecibidoEn)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task UpdateMensajeAsync(EmailMensaje mensaje, CancellationToken cancellationToken = default)
    {
        _db.EmailMensajes.Update(mensaje);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddReglaAsync(EmailClassificationRule regla, CancellationToken cancellationToken = default)
    {
        _db.EmailClassificationRules.Add(regla);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EmailClassificationRule>> GetReglasActivasAsync(
        Guid cuentaId,
        CancellationToken cancellationToken = default)
    {
        return await _db.EmailClassificationRules
            .Where(r => r.CuentaId == cuentaId && r.Activa)
            .OrderBy(r => r.Orden)
            .ThenBy(r => r.CreadoEn)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<EmailClassificationRule>> GetReglasAsync(
        Guid cuentaId,
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default)
    {
        var query = _db.EmailClassificationRules.Where(r => r.CuentaId == cuentaId);

        if (!incluirInactivas)
            query = query.Where(r => r.Activa);

        return await query.OrderBy(r => r.Orden).ThenBy(r => r.CreadoEn).ToListAsync(cancellationToken);
    }

    public async Task UpdateReglaAsync(EmailClassificationRule regla, CancellationToken cancellationToken = default)
    {
        _db.EmailClassificationRules.Update(regla);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task AddPollingLogAsync(EmailPollingLog log, CancellationToken cancellationToken = default)
    {
        _db.EmailPollingLogs.Add(log);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<EmailPollingLog> Items, int Total)> GetPollingLogsAsync(
        Guid? cuentaId = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default)
    {
        var query = _db.EmailPollingLogs.AsQueryable();

        if (cuentaId.HasValue)
            query = query.Where(l => l.CuentaId == cuentaId.Value);
        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(l => l.IniciadoEn)
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
