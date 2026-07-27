using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

public sealed record ResumenDepartamentoMarcaje(
    Guid EmpleadoId,
    Guid DepartamentoId,
    DateOnly FechaLocal,
    int TotalMarcajes,
    DateTime? PrimerMarcaje,
    DateTime? UltimoMarcaje,
    TipoMarcaje? UltimoTipo);

public interface IMarcajeRepository
{
    Task AddAsync(Marcaje marcaje, CancellationToken cancellationToken = default);
    Task<Marcaje?> GetUltimoPorEmpleadoAsync(Guid empleadoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Marcaje>> GetHoyPorEmpleadoAsync(Guid empleadoId, DateOnly fechaLocal, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Marcaje> Items, int Total)> GetHistorialPorEmpleadoAsync(
        Guid empleadoId,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<ResumenDepartamentoMarcaje> Items, int Total)> GetResumenDepartamentoAsync(
        Guid departamentoId,
        DateOnly fechaLocal,
        int pagina,
        int tamanoPagina,
        CancellationToken cancellationToken = default);
}
