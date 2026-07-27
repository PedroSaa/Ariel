using DocFlow.Domain.Entities;

namespace DocFlow.Domain.Interfaces;

public interface IDocumentoRepository
{
    Task<(IReadOnlyList<Documento> Items, int Total)> SearchAsync(
        string? remitente,
        string? destinatario,
        string? estado,
        Guid? departamentoId,
        DateOnly? fechaDesde,
        DateOnly? fechaHasta,
        string? formato,
        string? materia,
        string? numero,
        int? correlativo,
        string? sortColumn,
        string? sortDirection,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);

    Task<Documento?> GetDetalleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Tarea?> GetTareaAsync(Guid documentoId, Guid tareaId, CancellationToken cancellationToken = default);
    Task AddTareaAsync(Tarea tarea, CancellationToken cancellationToken = default);
    Task SaveAsync(Documento documento, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    Task RegistrarRespuestaTareaAsync(
        Guid documentoId,
        Guid tareaId,
        Guid usuarioId,
        string respuesta,
        bool completar,
        CancellationToken cancellationToken = default);
    Task<Usuario?> GetUsuarioByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
