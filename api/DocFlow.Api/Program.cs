using DocFlow.Application;
using DocFlow.Application.Common.Authorization;
using DocFlow.Infrastructure.Auth;
using DocFlow.Infrastructure;
using DocFlow.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using System.Security.Claims;
using System.Text.Json.Serialization;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog();

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // Database — configurable for integration tests (InMemory vs Npgsql)
    var useInMemory = builder.Configuration.GetValue<bool>("Database:UseInMemory");
    if (useInMemory)
    {
        builder.Services.AddDbContext<DocFlowDbContext>(options =>
            options.UseInMemoryDatabase("DocFlowTestDb")
                   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));
    }
    else
    {
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
        builder.Services.AddDbContext<DocFlowDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql => npgsql.MigrationsAssembly("DocFlow.Infrastructure"))
                   .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));
    }

    // JWT Auth
    var jwtSecret = builder.Configuration["Jwt:Secret"]!;
    var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
    var jwtAudience = builder.Configuration["Jwt:Audience"]!;

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtIssuer,
                ValidAudience = jwtAudience,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            };

            // Dual auth: cookie first, Bearer fallback (migration safety)
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    context.Token = context.Request.Cookies["access_token"]
                                ?? context.Request.Headers["Authorization"]
                                    .FirstOrDefault()?.Replace("Bearer ", "");
                    return Task.CompletedTask;
                },
                OnTokenValidated = async context =>
                {
                    var principal = context.Principal;
                    var userIdClaim = principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (principal is null || !Guid.TryParse(userIdClaim, out var userId))
                    {
                        context.Fail("Token de acceso inválido.");
                        return;
                    }

                    var db = context.HttpContext.RequestServices.GetRequiredService<DocFlowDbContext>();
                    var usuario = await db.SeUsuaris.AsNoTracking()
                        .Include(u => u.Personal)
                        .FirstOrDefaultAsync(u => u.UsuarioId == userId, context.HttpContext.RequestAborted);

                    if (usuario is null)
                    {
                        context.Fail("La cuenta de acceso no está disponible.");
                        return;
                    }

                    if (!usuario.Activo)
                    {
                        context.Fail("La cuenta de acceso no está activa.");
                        return;
                    }

                    if (usuario.EstaBloqueado())
                    {
                        context.Fail("Usuario bloqueado.");
                        return;
                    }

                    var tokenVersion = JwtProvider.GetAuthSessionVersion(principal);
                    if (tokenVersion != usuario.AuthSessionVersion)
                    {
                        context.Fail("Token de acceso revocado.");
                    }
                }
            };
        });

    builder.Services.AddAuthorization();
    builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
    builder.Services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();

    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy =>
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials()));

    builder.Services.AddControllers()
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
    builder.Services.AddOpenApi();

    var app = builder.Build();

    // Skip migrations/seeding during integration testing (WebApplicationFactory sets SKIP_MIGRATION=true)
    if (!string.Equals(Environment.GetEnvironmentVariable("SKIP_MIGRATION"), "true", StringComparison.OrdinalIgnoreCase))
    {
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<DocFlowDbContext>();

            if (app.Environment.IsDevelopment())
            {
                var pending = await db.Database.GetPendingMigrationsAsync();

                // Detección de consolidación de migraciones: si InitialCreate está
                // pendiente en una BD que ya tiene tablas (de migrations viejas),
                // drop & recreate para que la migración limpia pueda ejecutarse.
                if (pending.Any(m => m.Contains("InitialCreate")))
                {
                    Log.Warning("Migraciones consolidadas detectadas (InitialCreate pendiente). " +
                                "Recreando BD para aplicar migración limpia");
                    await db.Database.EnsureDeletedAsync();
                }
            }

            await db.Database.MigrateAsync();

            // System seed (RBAC + config defaults) — runs in ALL environments
            await DocFlow.Infrastructure.Data.DataSeeder.SeedSystemAsync(db);

            // Demo/test data — only in Development (users, departments, documents, stubs)
            if (app.Environment.IsDevelopment())
            {
                await DocFlow.Infrastructure.Data.DataSeeder.SeedDemoAsync(db);
            }
        }
    }

    if (app.Environment.IsDevelopment())
        app.MapOpenApi();

    app.UseCors();
    app.UseAuthentication();
    app.UseAuthorization();

    // CSRF protection: require custom header on non-GET requests
    app.UseMiddleware<DocFlow.Api.Middleware.CsrfProtectionMiddleware>();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

// Make Program public for WebApplicationFactory integration tests
public partial class Program { }
