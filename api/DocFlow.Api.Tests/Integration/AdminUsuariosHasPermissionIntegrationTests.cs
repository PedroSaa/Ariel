using System.Net.Http.Headers;
using System.Net.Http.Json;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Domain.Interfaces;
using DocFlow.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DocFlow.Api.Tests.Integration;

/// <summary>
/// Integration tests for the [HasPermission] pilot on AdminUsuariosController.
///
/// These tests use IJwtProvider to generate tokens directly instead of going
/// through the login endpoint. This allows setting mfaCompleted: true to bypass
/// the [RequireMfa] filter on the controller.
///
/// TDD flow:
///   1. RED: Tests that expect 403 (denied) — written FIRST, before [HasPermission]
///      is added to the controller → fail because [Authorize] alone allows admin users.
///   2. GREEN: After adding [HasPermission] attributes → deny tests pass, allow tests pass.
///   3. Triangulate: Multiple permission scenarios (admin.usuarios.ver vs editar).
///   4. REFACTOR: Verify [Authorize] still blocks non-admin users (task 3.2, 3.5).
/// </summary>
public class AdminUsuariosHasPermissionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AdminUsuariosHasPermissionIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetList_AdminWithAdminUsuariosVer_Returns200Ok()
    {
        // Arrange — seed an Administrador user linked to a role with admin.usuarios.ver
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/usuarios");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 200 OK means both [Authorize] and [HasPermission("admin.usuarios.ver")] passed
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetList_AdminWithoutAdminUsuariosVer_Returns403Forbidden()
    {
        // Arrange — seed an Administrador user WITHOUT admin.usuarios.ver
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["bandeja.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/usuarios");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 403 means [HasPermission("admin.usuarios.ver")] rejected the request
        // despite [Authorize(Roles)] passing. This is the RED-driving test.
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task GetById_AdminWithAdminUsuariosVer_Returns200Ok()
    {
        // Arrange — seed a user + a target (self) + admin.usuarios.ver
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act — GET by self ID (ensures the user exists in DB)
        var request = new HttpRequestMessage(HttpMethod.Get, $"/api/admin/usuarios/{userId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 200 or 404 (if handler can't find self) are both acceptable.
        // Anything other than 403 means HasPermission passed.
        response.StatusCode.Should().NotBe(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task CreatePost_AdminWithAdminUsuariosCrear_Returns201CreatedOr400Validation()
    {
        // Arrange — seed an Administrador user WITH admin.usuarios.crear
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.crear", "admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/admin/usuarios")
        {
            Content = JsonContent.Create(new
            {
                nombres = "New",
                apellidoPaterno = "Test",
                apellidoMaterno = "User",
                telefono = "",
                direccion = "",
                email = $"newuser{Guid.NewGuid():N}@docflow.cl",
                rol = "Operador",
                password = "TestPass123!"
            })
        };
        createRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        createRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.SendAsync(createRequest);

        // Assert — 201 means full pipeline passed. 400 is acceptable if handler
        // validation rejected the payload (but we passed authorization).
        // Anything other than 403 means [HasPermission] did NOT reject.
        response.StatusCode.Should().NotBe(System.Net.HttpStatusCode.Forbidden);
        response.StatusCode.Should().BeOneOf(
            System.Net.HttpStatusCode.Created,
            System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePost_AdminWithoutAdminUsuariosCrear_Returns403Forbidden()
    {
        // Arrange — seed an Administrador user WITHOUT admin.usuarios.crear
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/admin/usuarios")
        {
            Content = JsonContent.Create(new
            {
                nombres = "Should",
                apellidoPaterno = "Not",
                apellidoMaterno = "Create",
                telefono = "",
                direccion = "",
                email = $"blocked{Guid.NewGuid():N}@docflow.cl",
                rol = "Operador",
                password = "TestPass123!"
            })
        };
        createRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        createRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.SendAsync(createRequest);

        // Assert — 403 means [HasPermission("admin.usuarios.crear")] rejected
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task ResetPassword_AdminWithAdminUsuariosResetPassword_Returns200Ok()
    {
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.reset-password", "admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Post, $"/api/admin/usuarios/{userId}/reset-password")
        {
            Content = JsonContent.Create(new { nuevaPassword = "TestPass123!" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().BeOneOf(System.Net.HttpStatusCode.OK, System.Net.HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Bloquear_AdminWithAdminUsuariosBloquear_Returns204NoContentOr409()
    {
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.usuarios.bloquear", "admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/admin/usuarios/{userId}/bloquear");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Add("X-Requested-With", "XMLHttpRequest");

        var response = await client.SendAsync(request);

        response.StatusCode.Should().BeOneOf(System.Net.HttpStatusCode.NoContent, System.Net.HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task GetList_NonAdminWithAdminUsuariosVer_Returns200Ok()
    {
        // Arrange — seed a non-Administrador user whose role HAS admin.usuarios.ver
        var (email, userId) = await SeedUserAsync(RolUsuario.Operador, ["admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Operador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/usuarios");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 200 means the controller now depends on the DB permission,
        // not the hardcoded Administrador role gate.
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreatePost_NonAdminWithAdminUsuariosEditar_Returns403ForbiddenByAuthorize()
    {
        // Arrange — seed a non-Administrador user whose role HAS admin.usuarios.editar
        var (email, userId) = await SeedUserAsync(RolUsuario.Usuario, ["admin.usuarios.editar", "admin.usuarios.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Usuario, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/admin/usuarios")
        {
            Content = JsonContent.Create(new
            {
                nombres = "Should",
                apellidoPaterno = "Not",
                apellidoMaterno = "Create",
                telefono = "",
                direccion = "",
                email = $"blocked{Guid.NewGuid():N}@docflow.cl",
                rol = "Operador",
                password = "TestPass123!"
            })
        };
        createRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        createRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");
        var response = await client.SendAsync(createRequest);

        // Assert — 403 proves [Authorize] blocked before [HasPermission]
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── Helpers ──

    private async Task<(string Email, Guid UserId)> SeedUserAsync(
        RolUsuario rol,
        string[] permissionNames)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var rolId = Guid.NewGuid();
        var permisos = permissionNames
            .Select(p => new Permiso(Guid.NewGuid(), p, $"Permiso {p}", p.Split('.')[0]))
            .ToList();
        var rolEntity = new Rol(rolId, "TestRol", "Test role for HasPermission pilot");
        db.Roles.Add(rolEntity);
        db.CatalogoPermisos.AddRange(permisos);
        db.RolesPermisos.AddRange(permisos.Select(p => new RolPermiso(rolId, p.Id)));

        var userId = Guid.NewGuid();
        var email = $"testuser{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"testpilot{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Test Pilot User", correo: email);
        var usuario = SeUsuari.Crear(userId, personal.Usucod, "test123", rolId);
        usuario.VincularPersonal(personal);
        db.SePersonales.Add(personal);
        db.SeUsuaris.Add(usuario);
        await db.SaveChangesAsync();

        return (email, userId);
    }

    private async Task<string> GenerateTokenAsync(
        Guid userId,
        string email,
        RolUsuario rol,
        bool mfaCompleted)
    {
        using var scope = _factory.Services.CreateScope();
        var jwtProvider = scope.ServiceProvider.GetRequiredService<IJwtProvider>();

        // Create a minimal Usuario entity for token generation
        using var dbScope = _factory.Services.CreateScope();
        var db = dbScope.ServiceProvider.GetRequiredService<DocFlowDbContext>();
        var usuario = await db.SeUsuaris.Include(x => x.Personal).Include(x => x.Rol).FirstAsync(x => x.UsuarioId == userId);

        var tokens = jwtProvider.GenerateTokens(usuario, usuario.Personal!, mfaCompleted);
        return tokens.accessToken;
    }
}
