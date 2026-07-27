using DocFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/archivos")]
[Authorize]
public class ArchivosController : ControllerBase
{
    private readonly DocFlowDbContext _db;

    public ArchivosController(DocFlowDbContext db) => _db = db;

    /// <summary>
    /// Devuelve el archivo de un adjunto específico.
    /// </summary>
    [HttpGet("adjunto/{id:guid}")]
    public async Task<IActionResult> GetAdjunto(Guid id, CancellationToken ct)
    {
        var adjunto = await _db.Adjuntos.FindAsync([id], ct);

        if (adjunto?.ContenidoBytes is not { Length: > 0 })
            return NotFound(new { mensaje = "Adjunto sin contenido." });

        var contentType = ResolverContentType(adjunto.NombreArchivo);
        return File(adjunto.ContenidoBytes, contentType, adjunto.NombreArchivo);
    }

    /// <summary>
    /// Devuelve el documento principal asociado a un documento.
    /// Primero busca en la tabla contenidos (borradores/en edición),
    /// luego en adjuntos (documentos recibidos del exterior o internos).
    /// </summary>
    [HttpGet("documento/{documentoId:guid}")]
    public async Task<IActionResult> GetDocumento(Guid documentoId, CancellationToken ct)
    {
        var contenido = await _db.Contenidos
            .Where(c => c.DocumentoId == documentoId)
            .OrderByDescending(c => c.ActualizadoEn)
            .FirstOrDefaultAsync(ct);

        if (contenido?.Bytes is { Length: > 0 })
            return File(contenido.Bytes, contenido.ContentType);

        var adjunto = await _db.Adjuntos
            .Where(a => a.DocumentoId == documentoId && a.ContenidoBytes != null)
            .OrderBy(a => a.CreadoEn)
            .FirstOrDefaultAsync(ct);

        if (adjunto?.ContenidoBytes is { Length: > 0 })
            return File(adjunto.ContenidoBytes, ResolverContentType(adjunto.NombreArchivo), adjunto.NombreArchivo);

        return NotFound(new { mensaje = "Sin documento disponible." });
    }

    private static string ResolverContentType(string nombreArchivo)
    {
        var ext = Path.GetExtension(nombreArchivo).ToLowerInvariant();
        return ext switch
        {
            ".pdf"  => "application/pdf",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png"  => "image/png",
            ".tiff" or ".tif" => "image/tiff",
            _       => "application/octet-stream",
        };
    }
}
