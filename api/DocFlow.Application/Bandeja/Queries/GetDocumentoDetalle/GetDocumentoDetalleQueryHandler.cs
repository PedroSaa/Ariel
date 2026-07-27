using DocFlow.Application.Bandeja.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.Bandeja.Queries.GetDocumentoDetalle;

public class GetDocumentoDetalleQueryHandler : IRequestHandler<GetDocumentoDetalleQuery, DocumentoDetalleDto>
{
    private readonly IBandejaRepository _repo;
    private readonly ICatalogosRepository _catalogos;
    private readonly IFirmaTicketRepository _firmaTicketRepo;

    public GetDocumentoDetalleQueryHandler(
        IBandejaRepository repo,
        ICatalogosRepository catalogos,
        IFirmaTicketRepository firmaTicketRepo)
    {
        _repo = repo;
        _catalogos = catalogos;
        _firmaTicketRepo = firmaTicketRepo;
    }

    public async Task<DocumentoDetalleDto> Handle(GetDocumentoDetalleQuery q, CancellationToken ct)
    {
        var doc = await _repo.GetDetalleAsync(q.Id, ct)
            ?? throw new KeyNotFoundException($"Documento {q.Id} no encontrado.");

        var tieneFirma = await _firmaTicketRepo.ExistePendienteAsync(doc.Id, ct)
            || (await _firmaTicketRepo.GetByDocumentoIdAsync(doc.Id, ct))?.Estado == Domain.Enums.EstadoFirma.Firmado;

        var usuarioIds = doc.Movimientos
            .SelectMany(m => new[] { m.UsuarioId }.Concat(m.DestinatarioId.HasValue ? [m.DestinatarioId.Value] : Array.Empty<Guid>()))
            .Concat(doc.Observaciones.Select(o => o.UsuarioId))
            .Distinct()
            .ToHashSet();

        var usuarios = await _catalogos.GetUsuariosActivosAsync(ct);
        var mapaUsuarios = usuarios.ToDictionary(u => u.Id, u => u.NombreCompleto);

        string ResolverNombre(Guid id) => mapaUsuarios.TryGetValue(id, out var nombre) ? nombre : "Usuario desconocido";

        var adjuntos = doc.Adjuntos
            .OrderBy(a => a.CreadoEn)
            .Select(a => new AdjuntoDetalleDto(a.Id, a.NombreArchivo, a.Url, a.Tamano, a.CreadoEn.ToString("o")))
            .ToList();

        var tareas = doc.Tareas
            .OrderBy(t => t.CreadoEn)
            .Select(t => new TareaDetalleDto(
                t.Id,
                t.Descripcion,
                t.AsignadoAId,
                t.AsignadoA?.NombreCompleto,
                t.MandanteId,
                t.Mandante?.NombreCompleto,
                t.Observacion,
                t.Respuesta,
                t.FechaRespuesta?.ToString("o"),
                t.FechaCumplimiento?.ToString("o"),
                t.Completada,
                t.Anulada,
                t.CreadoEn.ToString("o"),
                t.Respuestas.OrderBy(r => r.CreadoEn).Select(r => new TareaRespuestaDetalleDto(
                    r.Id,
                    r.UsuarioId,
                    r.Usuario?.NombreCompleto ?? ResolverNombre(r.UsuarioId),
                    r.Texto,
                    r.Completa,
                    r.CreadoEn.ToString("o"))).ToList()))
            .ToList();

        var historial = doc.Movimientos
            .OrderBy(m => m.FechaMovimiento)
            .Select(m => new MovimientoDetalleDto(
                m.Id,
                m.UsuarioId,
                ResolverNombre(m.UsuarioId),
                m.Accion,
                m.Observacion,
                m.DestinatarioId,
                m.DestinatarioId.HasValue ? ResolverNombre(m.DestinatarioId.Value) : null,
                m.FechaMovimiento.ToString("o")))
            .ToList();

        var observaciones = doc.Observaciones
            .OrderBy(o => o.CreadoEn)
            .Select(o => new ObservacionDetalleDto(o.Id, o.UsuarioId, ResolverNombre(o.UsuarioId), o.Texto, o.CreadoEn.ToString("o")))
            .ToList();

        var referencias = doc.Referencias
            .OrderBy(r => r.CreadoEn)
            .Select(r => new ReferenciaDetalleDto(r.Id, r.DocumentoReferenciadoId, r.CreadoEn.ToString("o")))
            .ToList();

        var destinosInternos = new List<string?>
        {
            doc.Creador?.NombreCompleto,
            doc.Destinatario?.NombreCompleto,
            doc.DepartamentoDestino?.Nombre,
        }.Where(x => !string.IsNullOrWhiteSpace(x)).Cast<string>().ToList();

        var departamentoOriginador = doc.DepartamentoOriginador?.Nombre ?? doc.Creador?.Departamento?.Nombre ?? doc.Remitente;

        return new DocumentoDetalleDto(
            Id: doc.Id,
            Correlativo: doc.Correlativo,
            Numero: doc.Numero,
            FechaDocumento: doc.FechaDocumento.ToString("yyyy-MM-dd"),
            Formato: doc.Formato.ToString(),
            Remitente: doc.Remitente,
            Materia: doc.Materia,
            Prioridad: doc.Prioridad,
            Estado: doc.Estado.ToString(),
            Destacado: doc.Destacado,
            EsExterno: doc.EsExterno,
            CreadoEn: doc.CreadoEn.ToString("o"),
            ActualizadoEn: doc.ActualizadoEn.ToString("o"),
            CreadoPor: doc.CreadoPor,
            NombreCreador: doc.Creador?.NombreCompleto,
            DestinatarioId: doc.DestinatarioId,
            NombreDestinatario: doc.Destinatario?.NombreCompleto,
            DepartamentoDestinoId: doc.DepartamentoDestinoId,
            NombreDepartamentoDestino: doc.DepartamentoDestino?.Nombre,
            Adjuntos: adjuntos,
            Tareas: tareas,
            Historial: historial,
            Observaciones: observaciones,
            Referencias: referencias,
            TieneFirma: tieneFirma,
            TipoDocumento: doc.EsExterno ? "Documento Externo" : "Documento Interno",
            Categoria: doc.Formato is Domain.Enums.TipoFormato.REC or Domain.Enums.TipoFormato.PAR ? "DocFlow" : "General",
            SubCategoria: doc.Formato == Domain.Enums.TipoFormato.REC ? "ACTUALIZACIÓN" : "GENERAL",
            Clasificacion: doc.EsExterno ? "ORDINARIO" : "INTERNO",
            DepartamentoOriginador: departamentoOriginador,
            Responsable: doc.Responsable?.NombreCompleto ?? doc.Creador?.NombreCompleto,
            FechaIngreso: doc.FechaIngreso?.ToString("o") ?? doc.CreadoEn.ToString("o"),
            FechaRecepcion: doc.FechaRecepcion?.ToString("o"),
            FechaEnvio: doc.FechaEnvio?.ToString("o"),
            FechaExpiracion: doc.FechaExpiracion?.ToString("o"),
            MedioEnvio: doc.FormaEnvio,
            NombreMedioEnvio: doc.FormaEnvio,
            RutMedioEnvio: doc.Responsable?.Rut,
            Tema: doc.Tema,
            DestinosInternos: destinosInternos,
            OrigenDestinos: doc.Destinatario?.NombreCompleto ?? doc.DepartamentoDestino?.Nombre ?? doc.Remitente);
    }
}
