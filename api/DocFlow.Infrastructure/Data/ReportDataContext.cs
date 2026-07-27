using DocFlow.Application.Reportes.Interfaces;
using DocFlow.Domain.Entities;

namespace DocFlow.Infrastructure.Data;

/// <summary>
/// Infrastructure implementation of <see cref="IReportDataContext"/>.
/// Wraps <see cref="DocFlowDbContext"/> to expose IQueryable access to Application layer
/// without depending on EF Core types directly.
/// </summary>
public class ReportDataContext : IReportDataContext
{
    private readonly DocFlowDbContext _context;

    public ReportDataContext(DocFlowDbContext context) => _context = context;

    public IQueryable<Documento> Documentos => _context.Documentos;
    public IQueryable<Movimiento> Movimientos => _context.Movimientos;
}
