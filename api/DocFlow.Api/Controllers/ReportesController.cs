using DocFlow.Application.Reportes.Commands.DescargarReporte;
using DocFlow.Application.Reportes.Commands.GenerarReporte;
using DocFlow.Application.Reportes.DTOs;
using DocFlow.Application.Reportes.Queries.GetReporte;
using DocFlow.Application.Common.Authorization;
using DocFlow.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/reportes")]
[Authorize]
[HasPermission("reportes.generar")]
public class ReportesController : ControllerBase
{
    private readonly IMediator _mediator;

    public ReportesController(IMediator mediator) => _mediator = mediator;

    private Guid UsuarioActualId =>
        Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException("Token inválido."));

    /// <summary>
    /// Generates a new report from filter criteria.
    /// Returns 201 with the ReporteDto (inline data when Formato is Pantalla).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ReporteDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Generar(
        [FromBody] GenerarReporteRequestDto request,
        CancellationToken ct)
    {
        try
        {
            var cmd = new GenerarReporteCommand(
                request.Tipo,
                request.Filtros,
                request.Formato,
                UsuarioActualId);

            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Retrieves a previously generated report by its id.
    /// Returns 404 if the report does not exist.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ReporteDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetReporteQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Downloads a report file in the requested format (excel or pdf).
    /// Re-queries data with the original filters and generates the file on demand.
    /// </summary>
    [HttpGet("{id:guid}/descargar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Descargar(
        Guid id,
        [FromQuery] string formato,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(formato))
            return BadRequest(new { mensaje = "El parámetro 'formato' es obligatorio (excel | pdf)." });

        var normalized = formato.Trim().ToLowerInvariant();

        if (!TryParseFormato(normalized, out var formatoEnum))
            return BadRequest(new { mensaje = "Formato no válido. Use 'excel' o 'pdf'." });

        try
        {
            var bytes = await _mediator.Send(
                new DescargarReporteCommand(id, formatoEnum), ct);

            var (contentType, extension) = formatoEnum switch
            {
                FormatoExportacion.Excel => ("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "xlsx"),
                FormatoExportacion.PDF => ("application/pdf", "pdf"),
                _ => ("application/octet-stream", "bin"),
            };

            return File(bytes, contentType, $"reporte_{id}.{extension}");
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    private static bool TryParseFormato(string normalized, out FormatoExportacion formato)
    {
        if (normalized == "excel")
        {
            formato = FormatoExportacion.Excel;
            return true;
        }

        if (normalized == "pdf")
        {
            formato = FormatoExportacion.PDF;
            return true;
        }

        formato = default;
        return false;
    }
}
