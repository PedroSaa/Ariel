using DocFlow.Api.Helpers;
using DocFlow.Application.Integraciones;
using DocFlow.Domain.DomainEvents;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Interfaces;
using DocFlow.Application.Common.Interfaces;
using DocFlow.Domain.ValueObjects;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace DocFlow.Api.Controllers;

[ApiController]
[Route("api/auth/claveunica")]
public class ClaveUnicaController : ControllerBase
{
    private static readonly Guid RolReceptorId = Guid.Parse("30000000-0000-0000-0000-000000000005");

    private readonly IClaveUnicaService _claveUnicaService;
    private readonly IJwtProvider _jwtProvider;
    private readonly ISePersonalRepository _personalRepository;
    private readonly ISeUsuariRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;
    private readonly IMediator _mediator;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ClaveUnicaController(
        IClaveUnicaService claveUnicaService,
        IJwtProvider jwtProvider,
        ISePersonalRepository personalRepository,
        ISeUsuariRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IConfiguration configuration,
        IMediator mediator,
        IHttpContextAccessor httpContextAccessor)
    {
        _claveUnicaService = claveUnicaService;
        _jwtProvider = jwtProvider;
        _personalRepository = personalRepository;
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
        _mediator = mediator;
        _httpContextAccessor = httpContextAccessor;
    }

    [HttpGet]
    public IActionResult Start([FromQuery] string? returnUrl)
    {
        var result = _claveUnicaService.CreateStart(returnUrl);
        if (!result.Success)
            return Ok(new { success = false, message = result.Message });

        return Redirect(result.RedirectUrl!);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback(
        [FromQuery] string? code,
        [FromQuery] string? state,
        CancellationToken ct)
    {
        var callbackResult = _claveUnicaService.CompleteCallback(code, state);
        if (!callbackResult.Success)
            return BadRequest(new { success = false, message = callbackResult.Message });

        // Exchange authorization code for user data
        var userData = await _claveUnicaService.ExchangeCodeAsync(code!);
        if (userData is null)
            return BadRequest(new { success = false, message = "No se pudo autenticar con ClaveÚnica." });

        var rut = NormalizeRut(userData.Rut);
        var personal = await _personalRepository.GetByRutAsync(rut, ct);
        if (personal is null)
        {
            var usucod = BuildUsucod(rut, userData.Email, userData.Nombre);
            personal = SePersonal.Crear(
                usucod,
                userData.Nombre,
                rut: rut,
                correo: userData.Email ?? $"{rut}@claveunica.cl",
                estado: true);
            await _personalRepository.CreateAsync(personal, ct);
        }
        else
        {
            personal.Actualizar(userData.Nombre, apellidoPaterno: null, apellidoMaterno: null, rut: rut, correo: userData.Email);
            await _personalRepository.UpdateAsync(personal, ct);
        }

        var usuario = await _usuarioRepository.GetByUsucodAsync(personal.Usucod, ct);
        if (usuario is null)
        {
            usuario = SeUsuari.Crear(
                Guid.NewGuid(),
                personal.Usucod,
                _passwordHasher.Hash(Guid.NewGuid().ToString("N")),
                RolReceptorId,
                null,
                estadoCuenta: true,
                claveUnicaId: userData.Sub);
            await _usuarioRepository.CreateAsync(usuario, ct);
        }
        else
        {
            usuario.ActualizarAcceso(rolId: usuario.RolId ?? RolReceptorId, departamentoId: usuario.DepartamentoId, estadoCuenta: true);
            usuario.EstablecerClaveUnicaId(userData.Sub);
            await _usuarioRepository.UpdateAsync(usuario, ct);
        }

        // Resolve real IP from HttpContext
        var ip = _httpContextAccessor.HttpContext?.Connection?.RemoteIpAddress?.ToString() ?? "unknown";

        // Publish authentication event regardless of MFA path
        await _mediator.Publish(new UsuarioAutenticadoEvent(usuario.UsuarioId, ip, "claveunica"), ct);

        var frontendUrl = _configuration["ClaveUnica:FrontendRedirectUrl"] ?? "http://localhost:5173";
        var returnUrl = callbackResult.ReturnUrl ?? "/portal";

        if (usuario.MfaEnabled)
        {
            // MFA flow: issue challenge token, do NOT issue full JWT
            var mfaToken = _jwtProvider.GenerateMfaToken(usuario.UsuarioId);
            var redirectUrl = $"{frontendUrl}/claveunica/callback" +
                $"?requiresMfa=true" +
                $"&mfaToken={Uri.EscapeDataString(mfaToken)}" +
                $"&returnUrl={Uri.EscapeDataString(returnUrl)}";

            return Redirect(redirectUrl);
        }

        // Non-MFA flow: issue real JWT tokens
        var (accessToken, refreshToken, _) = _jwtProvider.GenerateTokens(usuario, personal);
        usuario.SetRefreshToken(refreshToken, DateTime.UtcNow.AddDays(_jwtProvider.RefreshTokenExpirationDays));
        await _usuarioRepository.UpdateAsync(usuario, ct);

        // Set access_token as HttpOnly cookie (inaccessible to JavaScript)
        Response.SetAccessTokenCookie(accessToken);
        Response.SetRefreshTokenCookie(refreshToken);

        // Redirect WITHOUT tokens in URL (tokens are in cookie)
        var noMfaRedirectUrl = $"{frontendUrl}/claveunica/callback" +
            $"?returnUrl={Uri.EscapeDataString(returnUrl)}";

        return Redirect(noMfaRedirectUrl);
    }

    private static string NormalizeRut(string rut)
        => Rut.Create(rut).Formatted;

    private static string BuildUsucod(string rut, string? email, string nombre)
    {
        var source = !string.IsNullOrWhiteSpace(email)
            ? email.Split('@', 2)[0]
            : rut;

        var normalized = new string(source.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalized))
            normalized = new string(nombre.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        return normalized.Length <= 25 ? normalized : normalized[..25];
    }
}
