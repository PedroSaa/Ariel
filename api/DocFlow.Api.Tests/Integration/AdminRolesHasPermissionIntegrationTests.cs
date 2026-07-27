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
/// Integration tests for [HasPermission] on RolesController and PermisosController.
///
/// TDD flow:
///   1. RED: Tests that expect 403 (denied) — admin without specific permission.
///   2. GREEN: After adding [HasPermission] attributes to both controllers.
///   3. Triangulate: Multiple permission scenarios (admin.roles.ver vs crear vs editar).
/// </summary>
public class AdminRolesHasPermissionIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public AdminRolesHasPermissionIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    // ── AdminRolesController: GetAll (admin.roles.ver) ──

    [Fact]
    public async Task RolesGetAll_AdminWithRolesVer_Returns200Ok()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/roles");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task RolesGetAll_AdminWithoutRolesVer_Returns403Forbidden()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.departamentos.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/roles");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── AdminRolesController: Create (admin.roles.crear) ──

    [Fact]
    public async Task RolesCreate_AdminWithRolesCrear_Returns201CreatedOr400Validation()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.crear", "admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/admin/roles")
        {
            Content = JsonContent.Create(new { nombre = "NewRole", descripcion = "Test role" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 201 or 400 (validation) both mean HasPermission passed
        response.StatusCode.Should().NotBe(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RolesCreate_AdminWithoutRolesCrear_Returns403Forbidden()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Post, "/api/admin/roles")
        {
            Content = JsonContent.Create(new { nombre = "ShouldNotCreate", descripcion = "Blocked" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── AdminRolesController: Update (admin.roles.editar) ──

    [Fact]
    public async Task RolesUpdate_AdminWithoutRolesEditar_Returns403Forbidden()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var updateId = Guid.NewGuid();
        var request = new HttpRequestMessage(HttpMethod.Put, $"/api/admin/roles/{updateId}")
        {
            Content = JsonContent.Create(new { id = updateId, nombre = "Hacked", descripcion = "Should fail" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 403 means [HasPermission("admin.roles.editar")] rejected
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── AdminRolesController: Delete (admin.roles.eliminar) ──

    [Fact]
    public async Task RolesDelete_AdminWithoutRolesEliminar_Returns403Forbidden()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Delete, $"/api/admin/roles/{Guid.NewGuid()}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 403 means [HasPermission("admin.roles.eliminar")] rejected
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── PermisosController: GetAll (admin.roles.ver) ──

    [Fact]
    public async Task PermisosGetAll_AdminWithRolesVer_Returns200Ok()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.roles.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/permisos");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
    }

    [Fact]
    public async Task PermisosGetAll_AdminWithoutRolesVer_Returns403Forbidden()
    {
        // Arrange
        var (email, userId) = await SeedUserAsync(RolUsuario.Administrador, ["admin.departamentos.ver"]);
        var token = await GenerateTokenAsync(userId, email, RolUsuario.Administrador, mfaCompleted: true);
        var client = _factory.CreateClient();

        // Act
        var request = new HttpRequestMessage(HttpMethod.Get, "/api/admin/permisos");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await client.SendAsync(request);

        // Assert — 403 means [HasPermission("admin.roles.ver")] rejected despite Administrador role
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    // ── Helpers (mirror AdminUsuariosHasPermissionIntegrationTests) ──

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
        var rolEntity = new Rol(rolId, "TestRol", "Test role for HasPermission integration");
        db.Roles.Add(rolEntity);
        db.CatalogoPermisos.AddRange(permisos);
        db.RolesPermisos.AddRange(permisos.Select(p => new RolPermiso(rolId, p.Id)));

        var userId = Guid.NewGuid();
        var email = $"testuser{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"testintegration{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Test Integration User", correo: email);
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

        using var dbScope = _factory.Services.CreateScope();
        var db = dbScope.ServiceProvider.GetRequiredService<DocFlowDbContext>();
        var loaded = await db.SeUsuaris.Include(x => x.Personal).Include(x => x.Rol).FirstAsync(x => x.UsuarioId == userId);

        var tokens = jwtProvider.GenerateTokens(loaded, loaded.Personal!, mfaCompleted);
        return tokens.accessToken;
    }
}
