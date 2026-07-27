using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public interface IEmailRepository
{
    Task AddCuentaAsync(EmailCuenta cuenta, CancellationToken cancellationToken = default);
    Task<EmailCuenta?> GetCuentaByIdAsync(Guid cuentaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailCuenta>> GetCuentasAsync(
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default);
    Task UpdateCuentaAsync(EmailCuenta cuenta, CancellationToken cancellationToken = default);

    Task AddMensajeAsync(EmailMensaje mensaje, CancellationToken cancellationToken = default);
    Task<EmailMensaje?> GetMensajeByIdAsync(Guid mensajeId, CancellationToken cancellationToken = default);
    Task<EmailMensaje?> GetMensajeByMessageIdAsync(
        Guid cuentaId,
        string messageId,
        CancellationToken cancellationToken = default);
    Task<bool> ExistsMensajeAsync(Guid cuentaId, string messageId, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<EmailMensaje> Items, int Total)> GetMensajesAsync(
        Guid? cuentaId = null,
        EstadoEmailMensaje? estado = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default);
    Task UpdateMensajeAsync(EmailMensaje mensaje, CancellationToken cancellationToken = default);

    Task AddReglaAsync(EmailClassificationRule regla, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailClassificationRule>> GetReglasActivasAsync(
        Guid cuentaId,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EmailClassificationRule>> GetReglasAsync(
        Guid cuentaId,
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default);
    Task UpdateReglaAsync(EmailClassificationRule regla, CancellationToken cancellationToken = default);

    Task AddPollingLogAsync(EmailPollingLog log, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<EmailPollingLog> Items, int Total)> GetPollingLogsAsync(
        Guid? cuentaId = null,
        int pagina = 1,
        int tamanoPagina = 20,
        CancellationToken cancellationToken = default);
}
