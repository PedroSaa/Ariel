using System.Security.Claims;
using DocFlow.Application.Email.Commands.CreateEmailCuenta;
using DocFlow.Application.Email.Commands.PollEmailCuenta;
using DocFlow.Application.Email.Commands.ProcessEmailMensaje;
using DocFlow.Application.Email.Commands.TestEmailCuentaConnection;
using DocFlow.Application.Email.Commands.ToggleEmailCuenta;
using DocFlow.Application.Email.Commands.UpdateEmailCuenta;
using DocFlow.Application.Email.DTOs;
using DocFlow.Application.Email.Queries.GetBandejaEmail;
using DocFlow.Application.Email.Queries.GetEmailCuenta;
using DocFlow.Application.Email.Queries.ListEmailCuentas;
using DocFlow.Application.Email.Queries.ListEmailMensajes;
using DocFlow.Application.Email.Queries.ListEmailPollingLogs;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/email")]
[Authorize]
public class EmailController : ControllerBase
{
    private readonly IMediator _mediator;

    public EmailController(IMediator mediator) => _mediator = mediator;

    /// <summary>
    /// Returns a list of email accounts, optionally including inactive ones.
    /// </summary>
    [HttpGet("cuentas")]
    [ProducesResponseType(typeof(IReadOnlyList<EmailCuentaListItemDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCuentas(
        [FromQuery] bool incluirInactivas = false,
        CancellationToken ct = default)
    {
        var result = await _mediator.Send(new ListEmailCuentasQuery(incluirInactivas), ct);
        return Ok(result);
    }

    /// <summary>
    /// Returns a single email account by id.
    /// </summary>
    [HttpGet("cuentas/{id:guid}")]
    [ProducesResponseType(typeof(EmailCuentaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCuenta(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetEmailCuentaQuery(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Creates a new email account. Password is required.
    /// </summary>
    [HttpPost("cuentas")]
    [ProducesResponseType(typeof(EmailCuentaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateCuenta(
        [FromBody] CreateEmailCuentaRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new CreateEmailCuentaCommand(
                req.Nombre,
                req.Protocolo,
                req.Host,
                req.Puerto,
                req.UsarSsl,
                req.Usuario,
                req.Password);

            var result = await _mediator.Send(cmd, ct);
            return CreatedAtAction(nameof(GetCuenta), new { id = result.Id }, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Updates an existing email account. Password is optional — omit to keep current credential.
    /// </summary>
    [HttpPut("cuentas/{id:guid}")]
    [ProducesResponseType(typeof(EmailCuentaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateCuenta(
        Guid id,
        [FromBody] UpdateEmailCuentaRequest req,
        CancellationToken ct)
    {
        try
        {
            var cmd = new UpdateEmailCuentaCommand(
                id,
                req.Nombre,
                req.Protocolo,
                req.Host,
                req.Puerto,
                req.UsarSsl,
                req.Usuario,
                req.Password);

            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Activates or deactivates an email account.
    /// </summary>
    [HttpPost("cuentas/{id:guid}/toggle")]
    [ProducesResponseType(typeof(EmailCuentaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ToggleCuenta(
        Guid id,
        [FromBody] ToggleEmailCuentaRequest req,
        CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new ToggleEmailCuentaCommand(id, req.Activar), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Tests the connection to an email account.
    /// </summary>
    [HttpPost("cuentas/{id:guid}/test")]
    [ProducesResponseType(typeof(EmailConnectionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestCuentaConnection(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new TestEmailCuentaConnectionCommand(id), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Lists unread messages from the email server for a given account.
    /// Returns 400 if the account is inactive or unreachable.
    /// </summary>
    [HttpGet("cuentas/{id:guid}/bandeja")]
    [ProducesResponseType(typeof(IReadOnlyList<EmailInboxItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetBandeja(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetBandejaEmailQuery(id), ct);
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
    /// Downloads unread messages from an email account and persists them.
    /// Returns 400 if the account is inactive or unreachable.
    /// </summary>
    [HttpPost("cuentas/{id:guid}/poll")]
    [ProducesResponseType(typeof(EmailPollingLogDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PollCuenta(Guid id, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new PollEmailCuentaCommand(id), ct);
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
    /// Returns a paginated list of email messages with optional filters.
    /// </summary>
    [HttpGet("mensajes")]
    [ProducesResponseType(typeof(PaginatedEmailResponse<EmailMensajeDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListMensajes(
        [FromQuery] Guid? cuentaId = null,
        [FromQuery] string? estado = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        EstadoEmailMensaje? estadoEnum = null;
        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoEmailMensaje>(estado, ignoreCase: true, out var parsed))
            estadoEnum = parsed;

        var query = new ListEmailMensajesQuery(cuentaId, estadoEnum, pagina, tamanoPagina);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    /// <summary>
    /// Converts an EmailMensaje to a Documento + Observacion + Adjuntos.
    /// Uses IEmailClassificationService for format detection and MEMO fallback.
    /// </summary>
    [HttpPost("mensajes/{id:guid}/process")]
    [ProducesResponseType(typeof(EmailMensajeDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessMensaje(Guid id, CancellationToken ct)
    {
        try
        {
            var usuarioId = GetCurrentUserId();
            var cmd = new ProcessEmailMensajeCommand(
                MensajeId: id,
                UsuarioId: usuarioId);

            var result = await _mediator.Send(cmd, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Returns a paginated list of polling logs with optional cuentaId filter.
    /// </summary>
    [HttpGet("polling-logs")]
    [ProducesResponseType(typeof(PaginatedEmailResponse<EmailPollingLogDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPollingLogs(
        [FromQuery] Guid? cuentaId = null,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanoPagina = 20,
        CancellationToken ct = default)
    {
        var query = new ListEmailPollingLogsQuery(cuentaId, pagina, tamanoPagina);
        var result = await _mediator.Send(query, ct);
        return Ok(result);
    }

    // ── Helpers ──

    private Guid GetCurrentUserId()
    {
        var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return userIdStr is not null ? Guid.Parse(userIdStr) : Guid.Empty;
    }
}

// ── Request DTOs (controller-level) ──

public record CreateEmailCuentaRequest(
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    int Puerto,
    bool UsarSsl,
    string Usuario,
    string Password);

public record UpdateEmailCuentaRequest(
    string Nombre,
    ProtocoloEmail Protocolo,
    string Host,
    int Puerto,
    bool UsarSsl,
    string Usuario,
    string? Password = null);

public record ToggleEmailCuentaRequest(bool Activar);
