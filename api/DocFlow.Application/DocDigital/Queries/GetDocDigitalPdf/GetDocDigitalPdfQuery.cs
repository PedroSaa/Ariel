using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using MediatR;

namespace DocFlow.Application.DocDigital.Queries.GetDocDigitalPdf;

/// <summary>
/// Downloads the official PDF from DocDigital for a registered document.
/// Caches the result as an Adjunto on the Documento for subsequent requests.
/// </summary>
public record GetDocDigitalPdfQuery(Guid DocumentoId) : IRequest<Stream?>;

public class GetDocDigitalPdfHandler : IRequestHandler<GetDocDigitalPdfQuery, Stream?>
{
    private readonly IDocDigitalService _docDigital;
    private readonly IDocDigitalDocumentoRepository _docDigitalRepo;
    private readonly IBandejaRepository _bandejaRepo;

    public GetDocDigitalPdfHandler(
        IDocDigitalService docDigital,
        IDocDigitalDocumentoRepository docDigitalRepo,
        IBandejaRepository bandejaRepo)
    {
        _docDigital = docDigital;
        _docDigitalRepo = docDigitalRepo;
        _bandejaRepo = bandejaRepo;
    }

    public async Task<Stream?> Handle(GetDocDigitalPdfQuery query, CancellationToken ct)
    {
        // Get the DocDigitalDocumento to find the external ID
        var dd = await _docDigitalRepo.GetByDocumentoIdAsync(query.DocumentoId, ct);
        if (dd is null)
            return null;

        // Check if we already have the PDF cached as an Adjunto
        var documento = await _bandejaRepo.GetByIdAsync(query.DocumentoId, ct);
        if (documento is not null)
        {
            var cachedPdf = documento.Adjuntos
                .FirstOrDefault(a => a.NombreArchivo == $"docdigital-{dd.DocDigitalId}.pdf");
            if (cachedPdf?.ContenidoBytes is not null)
                return new MemoryStream(cachedPdf.ContenidoBytes);
        }

        // Download from DocDigital API
        var pdfStream = await _docDigital.DescargarPdfAsync(dd.DocDigitalId, ct);
        if (pdfStream is null)
            return null;

        // Store as Adjunto for caching
        var bytes = await ReadFullyAsync(pdfStream, ct);

        if (documento is not null)
        {
            var adjunto = Adjunto.Crear(
                query.DocumentoId,
                $"docdigital-{dd.DocDigitalId}.pdf",
                $"docdigital://{dd.DocDigitalId}",
                bytes.Length,
                bytes);

            documento.Adjuntos.Add(adjunto);
            await _bandejaRepo.SaveAsync(documento, ct);
        }

        return new MemoryStream(bytes);
    }

    private static async Task<byte[]> ReadFullyAsync(Stream input, CancellationToken ct)
    {
        using var ms = new MemoryStream();
        await input.CopyToAsync(ms, ct);
        return ms.ToArray();
    }
}
