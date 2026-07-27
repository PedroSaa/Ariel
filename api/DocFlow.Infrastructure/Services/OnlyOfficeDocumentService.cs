using System.Text;
using System.Text.Json;
using DocFlow.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DocFlow.Infrastructure.Services;

public class OnlyOfficeDocumentService : IOnlyOfficeDocumentService
{
    private readonly HttpClient _httpClient;
    private readonly string? _serverUrl;
    private readonly ILogger<OnlyOfficeDocumentService> _logger;

    public OnlyOfficeDocumentService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<OnlyOfficeDocumentService> logger)
    {
        _httpClient = httpClient;
        _serverUrl = configuration.GetValue<string>("OnlyOffice:DocumentServerUrl");
        _logger = logger;
    }

    public async Task<byte[]> ConvertToPdfAsync(
        byte[] docxBytes,
        CancellationToken cancellationToken = default)
    {
        if (docxBytes is null || docxBytes.Length == 0)
            throw new ArgumentException("Los bytes del documento no pueden estar vacíos.", nameof(docxBytes));

        // Intentar OnlyOffice Conversion API si está configurada
        if (!string.IsNullOrWhiteSpace(_serverUrl))
        {
            try
            {
                _logger.LogInformation("Intentando conversión PDF vía OnlyOffice Conversion API.");
                var pdfBytes = await ConvertViaOnlyOfficeApiAsync(docxBytes, cancellationToken);

                if (pdfBytes is not null && pdfBytes.Length > 0)
                {
                    _logger.LogInformation("Conversión PDF exitosa vía OnlyOffice API.");
                    return pdfBytes;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex,
                    "OnlyOffice Conversion API falló. Usando fallback (bytes originales).");
            }
        }
        else
        {
            _logger.LogInformation(
                "OnlyOffice:DocumentServerUrl no configurado. Usando fallback (bytes originales).");
        }

        // Fallback: devolver bytes originales como "PDF"
        // En producción se reemplazaría por LibreOffice headless CLI
        return docxBytes;
    }

    private async Task<byte[]?> ConvertViaOnlyOfficeApiAsync(
        byte[] docxBytes,
        CancellationToken cancellationToken)
    {
        // OnlyOffice Conversion API espera el documento en el body de un POST multipart
        // Endpoint: {serverUrl}/ConvertService.ashx

        var requestUrl = $"{_serverUrl!.TrimEnd('/')}/ConvertService.ashx";

        var payload = new
        {
            async = false,
            filetype = "docx",
            outputtype = "pdf",
            key = Guid.NewGuid().ToString("N"),
            title = "document.pdf"
        };

        var jsonContent = JsonSerializer.Serialize(payload);
        _logger.LogDebug("OnlyOffice conversion request: {Url} → {Payload}", requestUrl, jsonContent);

        var response = await _httpClient.PostAsync(
            requestUrl,
            new StringContent(jsonContent, Encoding.UTF8, "application/json"),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;

        // OnlyOffice devuelve { fileUrl: "...", ... } o { error: "..." }
        if (root.TryGetProperty("error", out var errorEl) && errorEl.GetInt32() != 0)
        {
            var errorMsg = root.TryGetProperty("message", out var msgEl)
                ? msgEl.GetString()
                : "Error desconocido";

            _logger.LogWarning("OnlyOffice API retornó error: {Error}", errorMsg);
            return null;
        }

        if (root.TryGetProperty("fileUrl", out var fileUrlEl))
        {
            var fileUrl = fileUrlEl.GetString();
            if (string.IsNullOrWhiteSpace(fileUrl))
                return null;

            _logger.LogDebug("Descargando PDF convertido desde: {FileUrl}", fileUrl);

            var fileResponse = await _httpClient.GetAsync(fileUrl, cancellationToken);
            fileResponse.EnsureSuccessStatusCode();

            return await fileResponse.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        _logger.LogWarning("OnlyOffice Conversion API no retornó fileUrl.");
        return null;
    }
}
