using System.Net.Http.Headers;
using System.Net.Http.Json;
using DocFlow.Domain.Authorization;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DocFlow.Api.Tests.Integration;

public class MandatoryMfaByRoleIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public MandatoryMfaByRoleIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WhenAdminPolicyRequiresMfa_ReturnsSetupStateWithoutCookies()
    {
        var (email, userId, password, token) = await SeedUserAsync(RoleCodes.Administrador, mfaEnabled: false);
        await SeedSecurityPolicyAsync(requireAdmins: true, requireOtherUsers: false);

        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password })
        };
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var response = await client.SendAsync(request);

        response.IsSuccessStatusCode.Should().BeTrue();
        GetCookieValue(response, "access_token").Should().BeEmpty();
        GetCookieValue(response, "refresh_token").Should().BeEmpty();

        var json = await response.Content.ReadAsStringAsync();
        json.Should().Contain("mfa_setup_required");
        json.Should().Contain("setupToken");
        json.Should().Contain(email);
    }

    [Fact]
    public async Task Refresh_WhenPolicyChangesMidSession_ReturnsSetupState()
    {
        var (email, userId, password, token) = await SeedUserAsync(RoleCodes.Administrador, mfaEnabled: false);
        await SeedSecurityPolicyAsync(requireAdmins: false, requireOtherUsers: false);

        var client = _factory.CreateClient();
        await SeedSecurityPolicyAsync(requireAdmins: true, requireOtherUsers: false);

        var refreshToken = await SeedRefreshTokenAsync(userId);
        var refreshRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh")
        {
            Content = JsonContent.Create(new { refreshToken })
        };
        refreshRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var refreshResponse = await client.SendAsync(refreshRequest);

        refreshResponse.IsSuccessStatusCode.Should().BeTrue();
        var body = await refreshResponse.Content.ReadAsStringAsync();
        body.Should().Contain("mfa_setup_required");
    }

    [Fact]
    public async Task Me_WhenPolicyRequiresMfa_ReflectsSetupState()
    {
        var (email, userId, password, token) = await SeedUserAsync(RoleCodes.Administrador, mfaEnabled: false);
        await SeedSecurityPolicyAsync(requireAdmins: true, requireOtherUsers: false);

        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.SendAsync(request);

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadAsStringAsync();
        body.Should().Contain("mfa_setup_required");
        body.Should().Contain(email);
    }

    [Fact]
    public async Task Logout_WhenPolicyRequiresMfa_StillAllowsSignOut()
    {
        var (_, userId, _, accessToken) = await SeedUserAsync(RoleCodes.Administrador, mfaEnabled: false);
        await SeedSecurityPolicyAsync(requireAdmins: true, requireOtherUsers: false);
        var refreshToken = await SeedRefreshTokenAsync(userId);

        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/auth/logout")
        {
            Content = JsonContent.Create(new { refreshToken })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var response = await client.SendAsync(request);

        response.IsSuccessStatusCode.Should().BeTrue();
    }

    private async Task SeedSecurityPolicyAsync(bool requireAdmins, bool requireOtherUsers)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        UpsertConfig(db, "RequireMfaAdministradores", requireAdmins ? "true" : "false");
        UpsertConfig(db, "RequireMfaOtrosUsuarios", requireOtherUsers ? "true" : "false");
        await db.SaveChangesAsync();
    }

    private static void UpsertConfig(DocFlowDbContext db, string key, string value)
    {
        var existing = db.ConfiguracionesSistema.SingleOrDefault(x => x.Clave == key);
        if (existing is null)
        {
            db.ConfiguracionesSistema.Add(ConfiguracionSistema.Crear(Guid.NewGuid(), key, value, key));
            return;
        }

        existing.Actualizar(value, key);
    }

    private async Task<(string Email, Guid UserId, string Password, string AccessToken)> SeedUserAsync(string codigoSistema, bool mfaEnabled)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var roleId = Guid.NewGuid();
        var roleName = codigoSistema == RoleCodes.Administrador ? "Administrador" : "Usuario";
        var role = new Rol(roleId, roleName, $"Role {roleName}", true, codigoSistema);
        db.Roles.Add(role);

        var email = $"mandatory{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"mandatory{Guid.NewGuid():N}"[..25];
        var password = "TestPass123!";
        var personal = SePersonal.Crear(usucod, "Mandatory MFA User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, password, roleId);
        usuario.VincularPersonal(personal);
        if (mfaEnabled)
            usuario.EstablecerMfa("JBSWY3DPEHPK3PXP");

        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        var jwtProvider = scope.ServiceProvider.GetRequiredService<IJwtProvider>();
        var tokens = jwtProvider.GenerateTokens(usuario, personal, mfaCompleted: false);
        return (email, usuario.UsuarioId, password, tokens.accessToken);
    }

    private async Task<string> SeedRefreshTokenAsync(Guid userId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();
        var usuario = await db.SeUsuaris.Include(x => x.Personal).Include(x => x.Rol).FirstAsync(x => x.UsuarioId == userId);
        var jwtProvider = scope.ServiceProvider.GetRequiredService<IJwtProvider>();
        var tokens = jwtProvider.GenerateTokens(usuario, usuario.Personal!, mfaCompleted: false);
        usuario.SetRefreshToken(tokens.refreshToken, DateTime.UtcNow.AddHours(1));
        await db.SaveChangesAsync();
        return tokens.refreshToken;
    }

    private static string GetCookieValue(HttpResponseMessage response, string cookieName)
    {
        response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders);
        var header = setCookieHeaders?.FirstOrDefault(value => value.StartsWith($"{cookieName}=", StringComparison.OrdinalIgnoreCase));
        return header is null
            ? string.Empty
            : header.Split(';', 2)[0].Split('=', 2)[1];
    }
}
