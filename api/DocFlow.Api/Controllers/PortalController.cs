using DocFlow.Application.Portal.Commands.CrearOirsPortal;
using DocFlow.Application.Portal.Queries.GetOirsSeguimientoPublico;
using DocFlow.Application.Integraciones;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/portal")]
public class PortalController : ControllerBase
{
    private static readonly PortalHomeSectionResponse[] HomeSections =
    [
        new("tramites", "Trámites", "/portal/tramites"),
        new("oirs", "OIRS", "/portal/oirs"),
        new("acceso", "Acceso", "/portal/acceso"),
    ];

    private static readonly PortalTramiteResponse[] Tramites =
    [
        new(
            "consulta-estado-solicitud",
            "Consulta de estado de solicitud",
            "Seguimiento público de una solicitud ingresada en el portal.",
            "Seguimiento",
            "Permite revisar el avance de una solicitud ciudadana sin iniciar sesión.",
            ["Código de seguimiento"],
            true,
            true,
            null,
            "/portal/oirs"),
        new(
            "ingreso-oirs",
            "Ingreso de OIRS",
            "Ingreso simple de solicitudes ciudadanas.",
            "Atención ciudadana",
            "Formulario público para reclamos, sugerencias y consultas formales.",
            ["Nombre", "Materia"],
            true,
            true,
            2,
            "/portal/oirs"),
        new(
            "acceso-claveunica",
            "Acceso con ClaveÚnica",
            "Entrada segura al área autenticada.",
            "Autenticación",
            "Redirige al flujo de ClaveÚnica para continuar hacia el portal interno.",
            ["ClaveÚnica habilitada", "Retorno válido"],
            true,
            true,
            null,
            "/portal/acceso"),
    ];

    private readonly IMediator _mediator;
    private readonly IClaveUnicaService _claveUnicaService;

    public PortalController(IMediator mediator, IClaveUnicaService claveUnicaService)
    {
        _mediator = mediator;
        _claveUnicaService = claveUnicaService;
    }

    [HttpGet("home")]
    [ProducesResponseType(typeof(PortalHomeResponse), StatusCodes.Status200OK)]
    public ActionResult<PortalHomeResponse> GetHome()
        => Ok(new PortalHomeResponse(
            "Portal Ciudadano",
            "Portal público para trámites y OIRS.",
            HomeSections));

    [HttpGet("tramites")]
    [ProducesResponseType(typeof(PortalTramitesResponse), StatusCodes.Status200OK)]
    public ActionResult<PortalTramitesResponse> ListTramites([FromQuery] string? q, [FromQuery] int? page, [FromQuery] int? pageSize)
    {
        var normalizedPage = Math.Max(1, page.GetValueOrDefault(1));
        var normalizedPageSize = Math.Max(1, pageSize.GetValueOrDefault(6));

        var filtered = Tramites.Where(tramite => MatchesQuery(tramite, q)).ToArray();
        var totalCount = filtered.Length;
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)normalizedPageSize));
        var currentPage = Math.Min(normalizedPage, totalPages);

        var items = filtered
            .Skip((currentPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .ToArray();

        return Ok(new PortalTramitesResponse(items, totalCount, currentPage, normalizedPageSize, totalPages));
    }

    [HttpGet("tramites/{id}")]
    [ProducesResponseType(typeof(PortalTramiteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<PortalTramiteResponse> GetTramite([FromRoute] string id)
    {
        var tramite = Tramites.FirstOrDefault(item => string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase));
        return tramite is null
            ? NotFound(new { mensaje = "El trámite público no existe." })
            : Ok(tramite);
    }

    [HttpGet("acceso")]
    [ProducesResponseType(typeof(PortalAccesoResponse), StatusCodes.Status200OK)]
    public ActionResult<PortalAccesoResponse> GetAcceso()
        => Ok(new PortalAccesoResponse(
            _claveUnicaService.IsConfigured,
            _claveUnicaService.IsConfigured
                ? "ClaveÚnica está disponible para iniciar sesión."
                : "ClaveÚnica todavía no está configurada."));

    [HttpGet("auth/claveunica/start")]
    [HttpGet("/api/auth/claveunica")]
    public IActionResult StartClaveUnica([FromQuery] string? returnUrl)
    {
        var result = _claveUnicaService.CreateStart(returnUrl);
        if (!result.Success || string.IsNullOrWhiteSpace(result.RedirectUrl))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { mensaje = result.Message });
        }

        return Redirect(result.RedirectUrl);
    }

    [HttpGet("auth/claveunica/callback")]
    [HttpGet("/api/auth/claveunica/callback")]
    public IActionResult CompleteClaveUnica([FromQuery] string? code, [FromQuery] string? state)
    {
        var result = _claveUnicaService.CompleteCallback(code, state);
        if (!result.Success)
        {
            return BadRequest(new { mensaje = result.Message });
        }

        return LocalRedirect(result.ReturnUrl ?? "/portal");
    }

    /// <summary>
    /// Citizen-facing OIRS submission endpoint.
    /// Creates a new solicitud and returns a tracking code.
    /// </summary>
    [HttpPost("oirs")]
    [ProducesResponseType(typeof(CrearOirsPortalResult), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CrearOirs(
        [FromBody] CrearOirsPortalRequest request,
        CancellationToken ct)
    {
        try
        {
            var cmd = new CrearOirsPortalCommand(request);
            var result = await _mediator.Send(cmd, ct);
            return StatusCode(StatusCodes.Status201Created, result);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return UnprocessableEntity(new { mensaje = ex.Message });
        }
    }

    /// <summary>
    /// Public tracking of a citizen OIRS solicitude by its tracking code (no login required).
    /// Returns a limited view without internal routing data.
    /// </summary>
    [HttpGet("oirs/{codigo}")]
    [ProducesResponseType(typeof(OirsSeguimientoPublicoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOirsSeguimiento([FromRoute] string codigo, CancellationToken ct)
    {
        try
        {
            var result = await _mediator.Send(new GetOirsSeguimientoPublicoQuery(codigo), ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    private static bool MatchesQuery(PortalTramiteResponse tramite, string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        return Contains(tramite.Titulo, query)
            || Contains(tramite.Resumen, query)
            || Contains(tramite.Categoria, query)
            || Contains(tramite.Descripcion, query)
            || tramite.Requisitos.Any(requisito => Contains(requisito, query));
    }

    private static bool Contains(string? value, string query)
        => !string.IsNullOrWhiteSpace(value)
           && value.Contains(query, StringComparison.OrdinalIgnoreCase);
}

public sealed record PortalHomeResponse(string Title, string Subtitle, IReadOnlyCollection<PortalHomeSectionResponse> Sections);

public sealed record PortalHomeSectionResponse(string Id, string Label, string Href);

public sealed record PortalTramitesResponse(
    IReadOnlyCollection<PortalTramiteResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages);

public sealed record PortalTramiteResponse(
    string Id,
    string Titulo,
    string Resumen,
    string Categoria,
    string Descripcion,
    IReadOnlyCollection<string> Requisitos,
    bool Publicado,
    bool EnLinea,
    int? PlazoDias,
    string? UrlAtencion);

public sealed record PortalAccesoResponse(bool Available, string Message);
