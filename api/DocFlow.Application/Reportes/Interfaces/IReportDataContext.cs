using DocFlow.Domain.Entities;

namespace DocFlow.Application.Reportes.Interfaces;

/// <summary>
/// Minimal data access abstraction for report query services.
/// Exposes IQueryable access to Documentos and Movimientos
/// so the Application layer can build dynamic aggregation queries.
/// </summary>
public interface IReportDataContext
{
    IQueryable<Documento> Documentos { get; }
    IQueryable<Movimiento> Movimientos { get; }
}
