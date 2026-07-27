using DocFlow.Application.Auth.DTOs;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;

namespace DocFlow.Api.Tests.Integration;

public class AuthPermissionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AuthPermissionIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_WithRolId_ReturnsDbPermisosInsteadOfEnumFallback()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        // Seed a Rol with limited permissions (only bandeja.ver + documentos.firmar)
        var rolId = Guid.NewGuid();
        var permisoBandeja = new Permiso(Guid.NewGuid(), "bandeja.ver", "Ver bandeja", "bandeja");
        var permisoFirmar = new Permiso(Guid.NewGuid(), "documentos.firmar", "Firmar documentos", "documentos");
        var rol = new Rol(rolId, "AdminLimitado", "Admin con permisos limitados");
        db.Roles.Add(rol);
        db.CatalogoPermisos.AddRange(permisoBandeja, permisoFirmar);
        db.RolesPermisos.Add(new RolPermiso(rolId, permisoBandeja.Id));
        db.RolesPermisos.Add(new RolPermiso(rolId, permisoFirmar.Id));

        // Seed a user with RolId — password is plaintext legacy format "test123"
        var userId = Guid.NewGuid();
        var email = $"test{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"testadmin{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Test Admin", correo: email);
        var usuario = SeUsuari.Crear(userId, personal.Usucod, "test123", rolId: rolId);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();

        // Act — use SendAsync with explicit header to ensure CSRF middleware passes
        var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password = "test123" })
        };
        loginRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.SendAsync(loginRequest);

        // Assert
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Login failed with {response.StatusCode}: {errorBody}");
        }
        var json = await response.Content.ReadAsStringAsync();
        json.Should().NotContain("accessToken");
        json.Should().NotContain("refreshToken");

        var result = JsonSerializer.Deserialize<LoginResultDto>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web));

        result.Should().NotBeNull();
        result!.User.Should().NotBeNull();
        result.User.Permisos.Should().NotBeNull();

        // DB has only bandeja.ver + documentos.firmar — NOT the full admin enum fallback
        result.User.Permisos.Bandeja.Should().BeTrue();
        result.User.Permisos.CrearDocumento.Should().BeFalse();
        result.User.Permisos.Derivar.Should().BeFalse();  // bandeja.derivar not assigned
        result.User.Permisos.Firmar.Should().BeTrue();
        result.User.Permisos.Admin.Should().BeFalse();    // no admin.* permisos
        result.User.Permisos.Reportes.Should().Be("none"); // no reportes.generar
    }

    [Fact]
    public async Task Login_WithoutRolId_FallsBackToEnumPermissions()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        // Seed a user WITHOUT RolId (null) — should use enum fallback
        var email = $"norolid{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"enumfallback{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Enum Fallback User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, "test123", rolId: null);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();

        // Act — use SendAsync with explicit header to ensure CSRF middleware passes
        var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password = "test123" })
        };
        loginRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.SendAsync(loginRequest);

        // Assert
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Login failed with {response.StatusCode}: {errorBody}");
        }
        var result = await response.Content.ReadFromJsonAsync<LoginResultDto>();

        result.Should().NotBeNull();
        result!.User.Should().NotBeNull();

        // Without RolId/role nav, the new model does not infer enum fallback permissions.
        result.User.Permisos.Bandeja.Should().BeFalse();
        result.User.Permisos.CrearDocumento.Should().BeFalse();
        result.User.Permisos.Derivar.Should().BeFalse();
        result.User.Permisos.Firmar.Should().BeFalse();
        result.User.Permisos.Admin.Should().BeFalse();
        result.User.Permisos.Reportes.Should().Be("none");
    }

    [Fact]
    public async Task GetCurrentUser_WithRolId_ReturnsDbPermisos()
    {
        // Arrange
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        // Seed a Rol with limited permissions
        var rolId = Guid.NewGuid();
        var permiso = new Permiso(Guid.NewGuid(), "admin.usuarios.ver", "Ver usuarios", "admin");
        var rol = new Rol(rolId, "AdminOnly", "Solo admin.usuarios.ver");
        db.Roles.Add(rol);
        db.CatalogoPermisos.Add(permiso);
        db.RolesPermisos.Add(new RolPermiso(rolId, permiso.Id));

        // Seed user with RolId — password is plaintext legacy format
        var email = $"meuser{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"metest{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Me Test User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, "test123", rolId);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        // Login first to get a valid JWT
        var client = _factory.CreateClient();
        var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password = "test123" })
        };
        loginRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var loginResponse = await client.SendAsync(loginRequest);
        if (!loginResponse.IsSuccessStatusCode)
        {
            var errorBody = await loginResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Login failed with {loginResponse.StatusCode}: {errorBody}");
        }
        var loginJson = await loginResponse.Content.ReadAsStringAsync();
        loginJson.Should().NotContain("accessToken");
        loginJson.Should().NotContain("refreshToken");

        var loginResult = JsonSerializer.Deserialize<LoginResultDto>(loginJson, new JsonSerializerOptions(JsonSerializerDefaults.Web));
        loginResult.Should().NotBeNull();

        var accessCookie = loginResponse.Headers
            .GetValues("Set-Cookie")
            .First(value => value.StartsWith("access_token=", StringComparison.OrdinalIgnoreCase))
            .Split(';')[0];

        // Act — cookie-based auth should carry the session into /me
        var meRequest = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meRequest.Headers.Add("Cookie", accessCookie);
        var meResponse = await client.SendAsync(meRequest);

        // Assert
        meResponse.EnsureSuccessStatusCode();
        var meUser = await meResponse.Content.ReadFromJsonAsync<UsuarioDto>();

        meUser.Should().NotBeNull();
        meUser!.Permisos.Should().NotBeNull();

        // DB has only admin.usuarios.ver — Admin is true, others are false
        meUser.Permisos.Bandeja.Should().BeFalse();   // no bandeja.*
        meUser.Permisos.Admin.Should().BeTrue();       // admin.usuarios.ver
        meUser.Permisos.CrearDocumento.Should().BeFalse();
        meUser.Permisos.Firmar.Should().BeFalse();
        meUser.Permisos.Reportes.Should().Be("none");
    }

    [Fact]
    public async Task GetCurrentUser_AfterAuthVersionBump_ReturnsUnauthorized()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var email = $"stale{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"staletoken{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Stale Token User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, "test123", rolId: null);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();
        var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password = "test123" })
        };
        loginRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var loginResponse = await client.SendAsync(loginRequest);
        loginResponse.EnsureSuccessStatusCode();
        var loginJson = await loginResponse.Content.ReadAsStringAsync();
        loginJson.Should().NotContain("accessToken");

        var accessCookie = loginResponse.Headers
            .GetValues("Set-Cookie")
            .First(value => value.StartsWith("access_token=", StringComparison.OrdinalIgnoreCase))
            .Split(';')[0];

        var reloadedUser = await db.SeUsuaris.Include(x => x.Personal).FirstAsync(x => x.Personal!.Correo == email);
        reloadedUser.RevokeAuthSessions();
        await db.SaveChangesAsync();

        var meRequest = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meRequest.Headers.Add("Cookie", accessCookie);
        var meResponse = await client.SendAsync(meRequest);

        meResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCurrentUser_AfterRoleChange_ReturnsUnauthorized()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var email = $"rolechange{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"rolechange{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Role Change User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, "test123", rolId: null);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        var client = _factory.CreateClient();
        var loginRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/login")
        {
            Content = JsonContent.Create(new { identifier = email, password = "test123" })
        };
        loginRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var loginResponse = await client.SendAsync(loginRequest);
        loginResponse.EnsureSuccessStatusCode();
        var accessCookie = loginResponse.Headers
            .GetValues("Set-Cookie")
            .First(value => value.StartsWith("access_token=", StringComparison.OrdinalIgnoreCase))
            .Split(';')[0];

        // Simulate a role change that revokes the active session version.
        var user = await db.SeUsuaris.Include(x => x.Personal).FirstAsync(x => x.Personal!.Correo == email);
        user.ActualizarAcceso(Guid.NewGuid(), user.DepartamentoId);
        user.RevokeAuthSessions();
        await db.SaveChangesAsync();

        var meRequest = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        meRequest.Headers.Add("Cookie", accessCookie);
        var meResponse = await client.SendAsync(meRequest);

        meResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }
}
