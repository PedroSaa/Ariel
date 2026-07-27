using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

/// <summary>
/// Stub implementation of DocDigital external API service.
/// Returns consistent sample data for all operations in development mode.
/// Reserved for future HTTP implementation via <see cref="System.Net.Http.IHttpClientFactory"/>.
/// Follows the same pattern as <see cref="ChileProveedorService"/>.
/// </summary>
public class DocDigitalService : IDocDigitalService
{
    private readonly IDocDigitalAuthService _authService;
    private readonly ILogger<DocDigitalService> _logger;

    public DocDigitalService(IDocDigitalAuthService authService, ILogger<DocDigitalService> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Stub: returns sample inbox items simulating pending government documents.
    /// Authenticates via <see cref="IDocDigitalAuthService"/> before returning data.
    /// </summary>
    public async Task<IReadOnlyList<DocDigitalBandejaItem>> ObtenerBandejaAsync(
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.ObtenerTokenAsync(cancellationToken);
        _logger.LogDebug("DocDigital bandeja requested. Stub token: {TokenPrefix}...", token[..10]);

        return new List<DocDigitalBandejaItem>
        {
            new("DD-SAMPLE-001", "Cite N° 123/2026 - Solicitud de Informe", "Ministerio de Hacienda",
                new DateTime(2026, 5, 10)),
            new("DD-SAMPLE-002", "Cite N° 456/2026 - Oficio de Respuesta", "Subsecretaría General",
                new DateTime(2026, 5, 12)),
        };
    }

    /// <summary>
    /// Stub: returns a simulated registration result with a new Guid.
    /// </summary>
    public async Task<DocDigitalRegistroResult> RegistrarAsync(
        DocDigitalRegistroRequest request,
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.ObtenerTokenAsync(cancellationToken);
        _logger.LogInformation("DocDigital stub registrar: DocDigitalId={DocDigitalId}, Cite={Cite}",
            request.DocDigitalId, request.Cite);

        return new DocDigitalRegistroResult(Guid.NewGuid(), request.DocDigitalId);
    }

    /// <summary>
    /// Stub: logs the send attempt and returns successfully.
    /// </summary>
    public async Task EnviarAsync(
        Guid documentoId,
        byte[] pdfContent,
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.ObtenerTokenAsync(cancellationToken);
        _logger.LogInformation(
            "DocDigital stub enviar: DocumentoId={DocumentoId}, PdfSize={Size} bytes",
            documentoId, pdfContent.Length);

        // No-op stub — always succeeds
        await Task.CompletedTask;
    }

    /// <summary>
    /// Stub: returns <see cref="EstadoSeguimiento.Entregado"/> for known sample IDs, null for unknowns.
    /// </summary>
    public async Task<EstadoSeguimiento?> ObtenerEstadoAsync(
        string docDigitalId,
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.ObtenerTokenAsync(cancellationToken);
        _logger.LogDebug("DocDigital stub obtener estado: DocDigitalId={DocDigitalId}", docDigitalId);

        // Stub: sample IDs are "entregado"
        if (docDigitalId.StartsWith("DD-SAMPLE-"))
            return EstadoSeguimiento.Entregado;

        return null;
    }

    /// <summary>
    /// Stub: returns a small fake PDF stream for sample IDs, null for unknowns.
    /// </summary>
    public async Task<Stream?> DescargarPdfAsync(
        string docDigitalId,
        CancellationToken cancellationToken = default)
    {
        var token = await _authService.ObtenerTokenAsync(cancellationToken);
        _logger.LogDebug("DocDigital stub descargar PDF: DocDigitalId={DocDigitalId}", docDigitalId);

        if (!docDigitalId.StartsWith("DD-SAMPLE-"))
            return null;

        // Generate a minimal fake PDF for testing
        var pdfContent = "%PDF-1.4\n1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n"u8.ToArray();
        return new MemoryStream(pdfContent);
    }
}
