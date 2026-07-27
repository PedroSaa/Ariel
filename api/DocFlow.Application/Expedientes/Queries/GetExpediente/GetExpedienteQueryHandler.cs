using DocFlow.Application.Expedientes.DTOs;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Expedientes.Queries.GetExpediente;

public class GetExpedienteQueryHandler : IRequestHandler<GetExpedienteQuery, ExpedienteDetalleDto>
{
    private readonly IExpedienteRepository _repo;

    public GetExpedienteQueryHandler(IExpedienteRepository repo) => _repo = repo;

    public async Task<ExpedienteDetalleDto> Handle(GetExpedienteQuery q, CancellationToken ct)
    {
        var exp = await _repo.GetWithDocumentsAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Expediente {q.Id} no encontrado.");

        var hitos = await _repo.GetHitosAsync(q.Id, ct);
        var tareas = await _repo.GetTareasByExpedienteIdAsync(q.Id, ct);

        var documentos = exp.Documentos?
            .Select(ed => new DocumentoEnExpedienteDto(
                ed.Documento?.Id ?? Guid.Empty,
                ed.Documento?.Correlativo ?? 0,
                ed.Documento?.Numero ?? "—",
                ed.Documento?.FechaDocumento.ToString("yyyy-MM-dd") ?? "—",
                ed.Documento?.Formato.ToString() ?? "—",
                ed.Documento?.Materia ?? "—",
                ed.Documento?.Estado.ToString() ?? "—",
                ed.Documento?.Remitente ?? "—",
                ed.FechaAgregado.ToString("o")))
            .OrderBy(d => d.FechaAgregado)
            .ToList() ?? [];

        var hitoDtos = hitos
            .OrderBy(h => h.Orden)
            .Select(h => new HitoDto(
                h.Id,
                h.Titulo,
                h.Descripcion,
                h.Fecha.ToString("o"),
                h.Tipo.ToString(),
                h.Orden,
                h.Completado,
                h.ParentHitoId))
            .ToList();

        var tareaDtos = tareas
            .OrderBy(t => t.CreadoEn)
            .Select(t => new TareaExpedienteDto(
                t.Id,
                t.Descripcion,
                t.AsignadoAId,
                t.AsignadoA?.NombreCompleto,
                t.FechaVencimiento,
                t.Completada,
                t.FechaCompletado,
                t.CreadoEn.ToString("o")))
            .ToList();

        return new ExpedienteDetalleDto(
            exp.Id,
            exp.NumeroExpediente,
            exp.Titulo,
            exp.Descripcion,
            exp.TipoExpediente,
            exp.Estado.ToString(),
            exp.FechaCreacion.ToString("yyyy-MM-dd"),
            exp.FechaCierre,
            exp.DepartamentoId,
            exp.Departamento?.Nombre,
            exp.ResponsableId,
            exp.Responsable?.NombreCompleto,
            exp.CreadoEn.ToString("o"),
            exp.ActualizadoEn.ToString("o"),
            exp.CreadoPor,
            documentos,
            hitoDtos,
            tareaDtos);
    }
}
