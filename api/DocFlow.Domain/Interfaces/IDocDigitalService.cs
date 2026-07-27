using DocFlow.Domain.Enums;

namespace DocFlow.Domain.Interfaces;

/// <summary>
/// Result from DocDigital inbox query.
/// </summary>
/// <param name="DocDigitalId">External DocDigital identifier.</param>
/// <param name="Cite">Document citation string.</param>
/// <param name="Remitente">Sender institution name.</param>
/// <param name="FechaRecepcion">When the document was received at DocDigital.</param>
public sealed record DocDigitalBandejaItem(
    string DocDigitalId,
    string Cite,
    string Remitente,
    DateTime FechaRecepcion);

/// <summary>
/// Request payload for registering a DocDigital document into DocFlow.
/// </summary>
/// <param name="DocDigitalId">External DocDigital identifier.</param>
/// <param name="Cite">Document citation string.</param>
public sealed record DocDigitalRegistroRequest(string DocDigitalId, string Cite);

/// <summary>
/// Result from registering a DocDigital document in DocFlow.
/// </summary>
/// <param name="DocumentoId">The newly created Documento ID in DocFlow.</param>
/// <param name="DocDigitalId">The DocDigital external identifier.</param>
public sealed record DocDigitalRegistroResult(Guid DocumentoId, string DocDigitalId);

/// <summary>
/// Contract for DocDigital external API operations.
/// The infrastructure layer provides the concrete implementation
/// (stub for development, HTTP client for production).
/// </summary>
public interface IDocDigitalService
{
    /// <summary>
    /// Retrieves pending documents from the DocDigital inbox.
    /// </summary>
    Task<IReadOnlyList<DocDigitalBandejaItem>> ObtenerBandejaAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Registers a DocDigital document into DocFlow.
    /// </summary>
    /// <returns>The DocDigital registration result.</returns>
    Task<DocDigitalRegistroResult> RegistrarAsync(DocDigitalRegistroRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a signed PDF document to DocDigital.
    /// </summary>
    /// <param name="documentoId">The DocFlow Documento ID.</param>
    /// <param name="pdfContent">The signed PDF bytes.</param>
    Task EnviarAsync(Guid documentoId, byte[] pdfContent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Queries DocDigital for the current tracking status of a document.
    /// </summary>
    /// <param name="docDigitalId">The DocDigital external identifier.</param>
    /// <returns>The current <see cref="EstadoSeguimiento"/> or null if not found.</returns>
    Task<EstadoSeguimiento?> ObtenerEstadoAsync(string docDigitalId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Downloads the official PDF from DocDigital for a given document.
    /// </summary>
    /// <param name="docDigitalId">The DocDigital external identifier.</param>
    /// <returns>A <see cref="Stream"/> of the PDF content, or null if not available.</returns>
    Task<Stream?> DescargarPdfAsync(string docDigitalId, CancellationToken cancellationToken = default);
}
