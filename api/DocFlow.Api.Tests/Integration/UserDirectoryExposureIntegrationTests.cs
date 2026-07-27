using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using DocFlow.Domain.Entities;
using DocFlow.Domain.Enums;
using DocFlow.Infrastructure.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace DocFlow.Api.Tests.Integration;

public class UserDirectoryExposureIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public UserDirectoryExposureIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task UsuariosAlias_WithoutPermission_ReturnsForbidden()
    {
        var (client, _) = await LoginAsync(RolUsuario.Usuario, []);

        var response = await client.GetAsync("/api/usuarios");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task RolesAlias_WithoutPermission_ReturnsForbidden()
    {
        var (client, _) = await LoginAsync(RolUsuario.Usuario, []);

        var response = await client.GetAsync("/api/roles");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task UsuariosAlias_WithPermission_ReturnsMinimizedUserSummary()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var targetRoleId = Guid.NewGuid();
        var targetRole = new Rol(targetRoleId, "SummaryRole", "Rol de prueba");
        db.Roles.Add(targetRole);

        var targetUserId = Guid.NewGuid();
        var targetEmail = $"target{Guid.NewGuid():N}@docflow.cl";
        var targetUsucod = $"targetuser{Guid.NewGuid():N}"[..25];
        var targetPersonal = SePersonal.Crear(targetUsucod, "Target User", correo: targetEmail);
        var targetUser = SeUsuari.Crear(targetUserId, targetPersonal.Usucod, "test123", rolId: targetRoleId);
        targetUser.VincularPersonal(targetPersonal);
        db.SePersonales.Add(targetPersonal);
        db.SeUsuaris.Add(targetUser);

        await db.SaveChangesAsync();

        var (client, _) = await LoginAsync(RolUsuario.Administrador, ["admin.usuarios.ver"]);

        var response = await client.GetAsync($"/api/usuarios/{targetUserId}");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);

        document.RootElement.GetProperty("nombreCompleto").GetString().Should().Be("Target User");
        document.RootElement.GetProperty("email").GetString().Should().Be(targetEmail);
        document.RootElement.TryGetProperty("esCuentaPropia", out _).Should().BeFalse();
        document.RootElement.TryGetProperty("esUltimoAdminActivo", out _).Should().BeFalse();
    }

    [Fact]
    public async Task RolesAlias_WithPermission_ReturnsMinimizedRoleSummary()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var customRoleId = Guid.NewGuid();
        var customRole = new Rol(customRoleId, "DirectoryRole", "Rol de directorio");
        db.Roles.Add(customRole);
        await db.SaveChangesAsync();

        var (client, _) = await LoginAsync(RolUsuario.Administrador, ["admin.roles.ver"]);

        var response = await client.GetAsync("/api/roles");
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);

        var customRoleJson = document.RootElement.EnumerateArray().FirstOrDefault(x => x.GetProperty("nombre").GetString() == "DirectoryRole");
        customRoleJson.Should().NotBe(default);
        customRoleJson.TryGetProperty("permisos", out _).Should().BeFalse();
    }

    private async Task<(HttpClient Client, string Email)> LoginAsync(RolUsuario role, string[] permissionNames)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

        var rolId = Guid.NewGuid();
        var roleEntity = new Rol(rolId, $"{role}Test", $"Rol de prueba {role}");
        db.Roles.Add(roleEntity);

        var permissions = permissionNames
            .Select(name => new Permiso(Guid.NewGuid(), name, name, name.Split('.')[0]))
            .ToList();
        db.CatalogoPermisos.AddRange(permissions);
        db.RolesPermisos.AddRange(permissions.Select(permission => new RolPermiso(rolId, permission.Id)));

        var email = $"user{Guid.NewGuid():N}@docflow.cl";
        var usucod = $"directoryuser{Guid.NewGuid():N}"[..25];
        var personal = SePersonal.Crear(usucod, "Directory Test User", correo: email);
        var usuario = SeUsuari.Crear(Guid.NewGuid(), personal.Usucod, "test123", rolId);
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

        client.DefaultRequestHeaders.Add("Cookie", accessCookie);
        return (client, email);
    }
}
