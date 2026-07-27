using System.Security.Claims;
using DocFlow.Application.Documentos.Online.Commands.ExportDocumentoOnlinePdf;
using DocFlow.Application.Documentos.Online.Commands.RestoreVersion;
using DocFlow.Application.Documentos.Online.Commands.SaveDocumentoOnline;
using DocFlow.Application.Documentos.Online.DTOs;
using DocFlow.Application.Documentos.Online.Queries.GetCurrentDocumentoOnline;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineConfig;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineFields;
using DocFlow.Application.Documentos.Online.Queries.GetDocumentoOnlineVersions;
using DocFlow.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/documentos/{documentoId:guid}/online")]
[Authorize]
public class DocumentoOnlineController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IOnlyOfficeJwtService _jwtService;
    private readonly IDocumentoOnlineRepository _documentoOnlineRepo;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public DocumentoOnlineController(
        IMediator mediator,
        IOnlyOfficeJwtService jwtService,
        IDocumentoOnlineRepository documentoOnlineRepo,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _mediator = mediator;
        _jwtService = jwtService;
        _documentoOnlineRepo = documentoOnlineRepo;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    /// <summary>
    /// GET /api/documentos/{documentoId}/online — Current online state.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(DocumentoOnlineResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCurrent(Guid documentoId, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(
                new GetCurrentDocumentoOnlineQuery(documentoId), ct);

            // Wire up editor URL from configuration
            result.EditorUrl = _configuration["OnlyOffice:DocumentServerUrl"] ?? string.Empty;

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/documentos/{documentoId}/online/config — OnlyOffice editor configuration.
    /// </summary>
    [HttpGet("config")]
    [ProducesResponseType(typeof(DocumentoOnlineConfigDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConfig(Guid documentoId, CancellationToken ct)
    {
        try
        {
            var config = await _mediator.Send(
                new GetDocumentoOnlineConfigQuery(documentoId, UsuarioActualId), ct);

            // Wire up absolute URLs using IUrlHelper
            config.EditorUrl = _configuration["OnlyOffice:DocumentServerUrl"] ?? string.Empty;
            config.DocumentUrl = Url.Action("GetConfig", new { documentoId },
                Request.Scheme, Request.Host.Value) ?? string.Empty;
            config.CallbackUrl = Url.Action("Callback", new { documentoId },
                Request.Scheme, Request.Host.Value) ?? string.Empty;

            return Ok(config);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/documentos/{documentoId}/online/callback — OnlyOffice save callback.
    /// Validates JWT token via IOnlyOfficeJwtService, then dispatches SaveDocumentoOnlineCommand.
    /// Returns { error: 0 } for OnlyOffice compatibility.
    /// </summary>
    [HttpPost("callback")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Callback(
        Guid documentoId,
        [FromBody] OnlyOfficeCallbackRequest callback,
        CancellationToken ct)
    {
        // 1. Validate JWT token if present
        if (!string.IsNullOrEmpty(callback.Token))
        {
            var isValid = _jwtService.ValidateToken(callback.Token);
            if (!isValid)
                return Unauthorized(new { error = 1, mensaje = "Token JWT inválido." });
        }

        // 2. Extract DocumentoOnlineKey from the key field (format: {documentoOnlineId}_{versionActual})
        if (string.IsNullOrEmpty(callback.Key))
            return BadRequest(new { error = 1, mensaje = "El campo 'key' es obligatorio." });

        var keyParts = callback.Key.Split('_');
        if (keyParts.Length < 1 || !Guid.TryParse(keyParts[0], out var documentoOnlineId))
            return BadRequest(new { error = 1, mensaje = "Formato de 'key' inválido. Se espera {documentoOnlineId}_{versionActual}." });

        // 3. Load DocumentoOnline to get next version number and validate existence
        var documentoOnline = await _documentoOnlineRepo.GetByDocumentoIdAsync(documentoId, ct);
        if (documentoOnline is null)
            return NotFound(new { error = 1, mensaje = $"No existe DocumentoOnline para el Documento {documentoId}." });

        // 4. Download the .docx file if a URL is provided, otherwise read from request body
        string contenidoRuta;
        long tamanoBytes;

        if (!string.IsNullOrEmpty(callback.Url))
        {
            using var client = _httpClientFactory.CreateClient();
            var docxBytes = await client.GetByteArrayAsync(callback.Url, ct);
            tamanoBytes = docxBytes.Length;

            var nextVersion = documentoOnline.VersionActual + 1;
            var versionDir = Path.Combine(
                Path.GetDirectoryName(documentoOnline.PlantillaRuta) ?? "Versiones",
                documentoOnline.Id.ToString());
            Directory.CreateDirectory(versionDir);

            contenidoRuta = Path.Combine(versionDir, $"v{nextVersion}.docx");
            await System.IO.File.WriteAllBytesAsync(contenidoRuta, docxBytes, ct);
        }
        else
        {
            // Fallback: attempt to read the raw request body as file bytes
            Request.Body.Position = 0;
            using var ms = new MemoryStream();
            await Request.Body.CopyToAsync(ms, ct);
            var rawBytes = ms.ToArray();

            if (rawBytes.Length == 0)
                return BadRequest(new { error = 1, mensaje = "No se recibió contenido del documento. Proporcione 'url' o envíe el archivo en el body." });

            tamanoBytes = rawBytes.Length;
            var nextVersion = documentoOnline.VersionActual + 1;
            var versionDir = Path.Combine(
                Path.GetDirectoryName(documentoOnline.PlantillaRuta) ?? "Versiones",
                documentoOnline.Id.ToString());
            Directory.CreateDirectory(versionDir);

            contenidoRuta = Path.Combine(versionDir, $"v{nextVersion}.docx");
            await System.IO.File.WriteAllBytesAsync(contenidoRuta, rawBytes, ct);
        }

        // 5. Dispatch SaveDocumentoOnlineCommand
        try
        {
            await _mediator.Send(new SaveDocumentoOnlineCommand(
                documentoId,
                documentoOnline.Id,
                documentoOnline.EditadoPor?.Id ?? UsuarioActualId,
                contenidoRuta,
                tamanoBytes), ct);

            return Ok(new { error = 0 });
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = 1, mensaje = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/documentos/{documentoId}/online/versions — Version history list.
    /// </summary>
    [HttpGet("versions")]
    [ProducesResponseType(typeof(IReadOnlyList<VersionDocumentoOnlineDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetVersions(Guid documentoId, CancellationToken ct)
    {
        try
        {
            var documentoOnline = await _documentoOnlineRepo
                .GetByDocumentoIdAsync(documentoId, ct);

            if (documentoOnline is null)
                return NotFound(new { mensaje = $"No existe DocumentoOnline para el Documento {documentoId}." });

            var versions = await _mediator.Send(
                new GetDocumentoOnlineVersionsQuery(documentoOnline.Id), ct);

            return Ok(versions);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/documentos/{documentoId}/online/versions/{version}/restore — Restore specific version (admin only).
    /// </summary>
    [HttpPost("versions/{version:int}/restore")]
    [Authorize(Roles = "Administrador")]
    [ProducesResponseType(typeof(RestoreResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RestoreVersion(
        Guid documentoId, int version, CancellationToken ct)
    {
        try
        {
            var documentoOnline = await _documentoOnlineRepo
                .GetByDocumentoIdAsync(documentoId, ct);

            if (documentoOnline is null)
                return NotFound(new { mensaje = $"No existe DocumentoOnline para el Documento {documentoId}." });

            var result = await _mediator.Send(
                new RestoreVersionCommand(documentoOnline.Id, version, UsuarioActualId), ct);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// POST /api/documentos/{documentoId}/online/export — Trigger PDF export, returns PDF file.
    /// </summary>
    [HttpPost("export")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportPdf(Guid documentoId, CancellationToken ct)
    {
        try
        {
            var documentoOnline = await _documentoOnlineRepo
                .GetByDocumentoIdAsync(documentoId, ct);

            if (documentoOnline is null)
                return NotFound(new { mensaje = $"No existe DocumentoOnline para el Documento {documentoId}." });

            var (fileBytes, fileName) = await _mediator.Send(
                new ExportDocumentoOnlinePdfCommand(documentoId, documentoOnline.Id), ct);

            return File(fileBytes, "application/pdf", fileName);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// GET /api/documentos/{documentoId}/online/fields — Dynamic fields for Mail Merge.
    /// </summary>
    [HttpGet("fields")]
    [ProducesResponseType(typeof(IReadOnlyList<CampoDinamicoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetFields(Guid documentoId, CancellationToken ct)
    {
        try
        {
            var fields = await _mediator.Send(
                new GetDocumentoOnlineFieldsQuery(documentoId), ct);

            return Ok(fields);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}

public record OnlyOfficeCallbackRequest(
    string Key,
    int Status,
    string? Url = null,
    string? Token = null);
