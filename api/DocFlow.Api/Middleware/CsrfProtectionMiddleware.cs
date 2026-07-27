using System.Security.Cryptography;
using Microsoft.AspNetCore.Http;

namespace DocFlow.Api.Middleware;

/// <summary>
/// CSRF protection via Double Submit Cookie pattern.
///
/// - Safe methods (GET, HEAD, OPTIONS, TRACE): set the XSRF-TOKEN cookie if missing, then pass.
/// - Mutations: validate that the X-CSRF-TOKEN header matches the XSRF-TOKEN cookie value.
/// - Backward-compat fallback: if no cookie exists yet, accept X-Requested-With presence.
/// </summary>
public class CsrfProtectionMiddleware
{
    private readonly RequestDelegate _next;
    private const string CsrfCookieName = "XSRF-TOKEN";
    private const string CsrfHeaderName = "X-CSRF-TOKEN";
    private const string RequestedWithHeader = "X-Requested-With";

    public CsrfProtectionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // ── Exempt safe HTTP methods ───────────────────────────────────────
        if (HttpMethods.IsGet(context.Request.Method) ||
            HttpMethods.IsHead(context.Request.Method) ||
            HttpMethods.IsOptions(context.Request.Method) ||
            HttpMethods.IsTrace(context.Request.Method))
        {
            SetCsrfCookieIfMissing(context);
            await _next(context);
            return;
        }

        // ── Exempt auth bootstrap endpoints and OIDC callback ──────────────
        if (context.Request.Path.StartsWithSegments("/api/auth/login") ||
            context.Request.Path.StartsWithSegments("/api/auth/refresh") ||
            context.Request.Path.StartsWithSegments("/api/auth/claveunica/callback"))
        {
            await _next(context);
            return;
        }

        // ── Validate Double Submit Cookie ──────────────────────────────────
        var csrfCookie = context.Request.Cookies[CsrfCookieName];
        var csrfHeader = context.Request.Headers[CsrfHeaderName].FirstOrDefault();

        if (!string.IsNullOrEmpty(csrfCookie))
        {
            // Cookie exists → header MUST match (constant-time comparison)
            if (string.IsNullOrEmpty(csrfHeader) ||
                !CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(csrfCookie),
                    System.Text.Encoding.UTF8.GetBytes(csrfHeader)))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    mensaje = "Error de seguridad: el token de protección no es válido."
                });
                return;
            }
        }
        else
        {
            // No cookie yet → backward-compat: accept X-Requested-With presence
            // Also set the cookie so future requests get full protection
            SetCsrfCookieIfMissing(context);

            if (!context.Request.Headers.ContainsKey(RequestedWithHeader))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsJsonAsync(new
                {
                    mensaje = "Error de seguridad: faltan cabeceras de seguridad requeridas."
                });
                return;
            }
        }

        await _next(context);
    }

    private static void SetCsrfCookieIfMissing(HttpContext context)
    {
        if (context.Request.Cookies.ContainsKey(CsrfCookieName))
            return;

        var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

        context.Response.Cookies.Append(CsrfCookieName, token, new CookieOptions
        {
            HttpOnly = false,    // JS reads it → sends as X-CSRF-TOKEN header
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/",
            MaxAge = TimeSpan.FromHours(8) // matches access_token cookie TTL
        });
    }
}
