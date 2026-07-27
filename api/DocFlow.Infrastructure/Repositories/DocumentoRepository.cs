using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Infrastructure.Repositories;

public class DocumentoRepository : IDocumentoRepository
{
    private readonly DocFlowDbContext _db;

    public DocumentoRepository(DocFlowDbContext db) => _db = db;

    public async Task AddAsync(Documento documento, CancellationToken ct = default)
    {
        _db.Documentos.Add(documento);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<int> GetNextCorrelativoAsync(CancellationToken ct = default)
    {
        var lastCorrelativo = await _db.Documentos
            .IgnoreQueryFilters()
            .Select(d => (int?)d.Correlativo)
            .MaxAsync(ct);

        return (lastCorrelativo ?? 0) + 1;
    }

    public async Task<(IReadOnlyList<Documento> Items, int Total)> SearchAsync(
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
        CancellationToken ct)
    {
        var query = _db.Documentos
            .Include(d => d.Destinatario)
            .Include(d => d.Creador).ThenInclude(u => u.Departamento)
            .Include(d => d.Responsable).ThenInclude(u => u.Departamento)
            .Include(d => d.DepartamentoOriginador)
            .Include(d => d.Tareas)
            .Include(d => d.Adjuntos)
            .Include(d => d.Referencias)
            .Include(d => d.Observaciones)
            .AsQueryable();

        // Apply filters — all optional, AND-match
        if (!string.IsNullOrWhiteSpace(remitente))
            query = query.Where(d => d.Remitente.Contains(remitente));

        if (!string.IsNullOrWhiteSpace(destinatario))
            query = query.Where(d => d.Destinatario != null
                && d.Destinatario.NombreCompleto.Contains(destinatario));

        if (!string.IsNullOrWhiteSpace(estado) && Enum.TryParse<EstadoDocumento>(estado, true, out var estadoEnum))
            query = query.Where(d => d.Estado == estadoEnum);

        if (departamentoId.HasValue)
            query = query.Where(d => d.DepartamentoDestinoId == departamentoId.Value);

        if (fechaDesde.HasValue)
            query = query.Where(d => d.FechaDocumento >= fechaDesde.Value);

        if (fechaHasta.HasValue)
            query = query.Where(d => d.FechaDocumento <= fechaHasta.Value);

        if (!string.IsNullOrWhiteSpace(formato))
            query = query.Where(d => d.Formato.ToString() == formato);

        if (!string.IsNullOrWhiteSpace(materia))
            query = query.Where(d => d.Materia.Contains(materia));

        if (!string.IsNullOrWhiteSpace(numero))
            query = query.Where(d => d.Numero.Contains(numero));

        if (correlativo.HasValue)
            query = query.Where(d => d.Correlativo == correlativo.Value);

        var total = await query.CountAsync(ct);

        // Dynamic sorting
        bool desc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = (sortColumn?.ToLowerInvariant()) switch
        {
            "correlativo" => desc ? query.OrderByDescending(d => d.Correlativo) : query.OrderBy(d => d.Correlativo),
            "numero" => desc ? query.OrderByDescending(d => d.Numero) : query.OrderBy(d => d.Numero),
            "remitente" => desc ? query.OrderByDescending(d => d.Remitente) : query.OrderBy(d => d.Remitente),
            "destinatario" => desc
                ? query.OrderByDescending(d => d.Destinatario != null ? d.Destinatario.NombreCompleto : "")
                : query.OrderBy(d => d.Destinatario != null ? d.Destinatario.NombreCompleto : ""),
            "estado" => desc ? query.OrderByDescending(d => d.Estado) : query.OrderBy(d => d.Estado),
            "formato" => desc ? query.OrderByDescending(d => d.Formato) : query.OrderBy(d => d.Formato),
            "materia" => desc ? query.OrderByDescending(d => d.Materia) : query.OrderBy(d => d.Materia),
            _ => query.OrderByDescending(d => d.FechaDocumento) // "fecha" or default
        };

        var items = await query
            .Skip((pagina - 1) * tamanoPagina)
            .Take(tamanoPagina)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<Documento?> GetDetalleAsync(Guid id, CancellationToken ct)
        => await _db.Documentos
            .Include(d => d.Destinatario)
            .Include(d => d.Creador).ThenInclude(u => u.Departamento)
            .Include(d => d.Responsable).ThenInclude(u => u.Departamento)
            .Include(d => d.DepartamentoOriginador)
            .Include(d => d.DepartamentoDestino)
            .Include(d => d.Movimientos)
            .Include(d => d.Tareas)
                .ThenInclude(t => t.AsignadoA)
            .Include(d => d.Tareas)
                .ThenInclude(t => t.Mandante)
            .Include(d => d.Tareas)
                .ThenInclude(t => t.Respuestas)
                    .ThenInclude(r => r.Usuario)
            .Include(d => d.Adjuntos)
            .Include(d => d.Referencias)
            .Include(d => d.Observaciones)
            .FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<Tarea?> GetTareaAsync(Guid documentoId, Guid tareaId, CancellationToken ct)
        => await _db.Tareas
            .Include(t => t.Respuestas)
                .ThenInclude(r => r.Usuario)
            .Include(t => t.AsignadoA)
            .Include(t => t.Mandante)
            .FirstOrDefaultAsync(t => t.DocumentoId == documentoId && t.Id == tareaId, ct);

    public async Task AddTareaAsync(Tarea tarea, CancellationToken ct)
    {
        _db.Tareas.Add(tarea);
        await _db.SaveChangesAsync(ct);
    }

    public async Task SaveAsync(Documento documento, CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await _db.SaveChangesAsync(ct);
    }

    public async Task RegistrarRespuestaTareaAsync(
        Guid documentoId,
        Guid tareaId,
        Guid usuarioId,
        string respuesta,
        bool completar,
        CancellationToken ct)
    {
        var tarea = await _db.Tareas
            .AsNoTracking()
            .Where(t => t.DocumentoId == documentoId && t.Id == tareaId)
            .Select(t => new { t.Id, t.AsignadoAId, t.Anulada })
            .FirstOrDefaultAsync(ct)
            ?? throw new KeyNotFoundException($"Tarea {tareaId} no encontrada.");

        if (tarea.Anulada)
            throw new InvalidOperationException("La tarea está anulada.");

        if (!tarea.AsignadoAId.HasValue || tarea.AsignadoAId.Value != usuarioId)
            throw new InvalidOperationException("Solo el usuario responsable puede registrar avances en la tarea.");

        var now = DateTime.UtcNow;
        await using var tx = await _db.Database.BeginTransactionAsync(ct);

        var affected = completar
            ? await _db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE docflow.tareas
                SET respuesta = {respuesta},
                    fecha_respuesta = {now},
                    completada = TRUE,
                    fecha_cumplimiento = {now},
                    actualizado_en = {now}
                WHERE id = {tareaId} AND documento_id = {documentoId};", ct)
            : await _db.Database.ExecuteSqlInterpolatedAsync($@"
                UPDATE docflow.tareas
                SET respuesta = {respuesta},
                    fecha_respuesta = {now},
                    actualizado_en = {now}
                WHERE id = {tareaId} AND documento_id = {documentoId};", ct);

        if (affected == 0)
        {
            await tx.RollbackAsync(ct);
            throw new KeyNotFoundException($"Tarea {tareaId} no encontrada.");
        }

        var responseId = Guid.NewGuid();
        await _db.Database.ExecuteSqlInterpolatedAsync($@"
            INSERT INTO docflow.tarea_respuestas (id, tarea_id, usuario_id, texto, completa, creado_en)
            VALUES ({responseId}, {tareaId}, {usuarioId}, {respuesta}, {completar}, {now});", ct);
        await tx.CommitAsync(ct);
    }

    public async Task<Usuario?> GetUsuarioByIdAsync(Guid id, CancellationToken ct)
    {
        var usuario = await _db.SeUsuaris
            .Include(x => x.Personal)
            .Include(x => x.Rol)
            .Include(x => x.Departamento)
            .FirstOrDefaultAsync(u => u.UsuarioId == id, ct);

        if (usuario is null)
            return null;

        var legacy = Usuario.Crear(
            usuario.Id,
            usuario.NombreCompleto,
            usuario.Email,
            usuario.DepartamentoId,
            usuario.PasswordHash,
            usuario.RolId);

        if (!usuario.Activo)
            legacy.Desactivar();

        if (!string.IsNullOrWhiteSpace(usuario.Rut))
            legacy.SetRut(usuario.Rut);

        return legacy;
    }
}
