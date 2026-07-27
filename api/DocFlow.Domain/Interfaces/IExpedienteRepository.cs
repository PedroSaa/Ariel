using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IExpedienteRepository
{
    Task<Expediente?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task SaveAsync(Expediente expediente, CancellationToken ct = default);
    Task AddBitacoraAsync(BitacoraExpediente entrada, CancellationToken ct = default);
    Task AddTareaAsync(TareaExpediente tarea, CancellationToken ct = default);
    Task<TareaExpediente?> GetTareaByIdAsync(Guid tareaId, CancellationToken ct = default);
    Task AddHitoAsync(Hito hito, CancellationToken ct = default);
    Task<Hito?> GetHitoByIdAsync(Guid hitoId, CancellationToken ct = default);
    Task<ExpedienteDocumento?> GetDocumentoLinkAsync(Guid expedienteId, Guid documentoId, CancellationToken ct = default);
    Task AddDocumentoAsync(ExpedienteDocumento link, CancellationToken ct = default);
    Task RemoveDocumentoAsync(ExpedienteDocumento link, CancellationToken ct = default);
}
