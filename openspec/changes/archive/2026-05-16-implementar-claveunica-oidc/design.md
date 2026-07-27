# Design: ClaveÚnica OIDC — Demo MVP

## Technical Approach

Pragmatic MVP: wrap existing `ClaveUnicaService` (stub OIDC) in a dedicated controller that issues demo JWTs via `IJwtProvider`. Two unauthenticated `HttpGet` endpoints drive a 302 redirect flow. The frontend callback page decodes the JWT payload to build the User object and calls `AuthContext.login()`.

No MediatR, no real OIDC token exchange — the `ClaveUnicaService` already stubs both directions.

## Architecture Decisions

### 1. Separate ClaveUnicaController (direct DI)

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Reuse AuthController + MediatR | Forced CQRS on redirect GETs; adds ceremony for no benefit | ❌ Rejected |
| **New ClaveUnicaController, direct DI** | Self-contained; `IClaveUnicaService`, `IJwtProvider`, `IUsuarioRepository`, `IConfiguration` injected directly | ✅ Chosen |

ClaveUnica endpoints are HTTP redirect flows, not commands/queries. MediatR adds no value here.

### 2. Demo user resolution

| Option | Tradeoff | Decision |
|--------|----------|----------|
| **Config GUID → Receptor fallback** | Simple, no extra schema. Fallback always works in seeded DB | ✅ Chosen |
| Hardcoded seed user | Brittle, breaks if seed changes | ❌ Rejected |

Resolution order: (1) `ClaveUnica:DemoUserId` GUID lookup via `IUsuarioRepository.GetByIdAsync` → (2) first active `RolUsuario.Receptor` via new `IUsuarioRepository.GetFirstByRoleAsync`.

### 3. User info delivery to frontend

| Option | Tradeoff | Decision |
|--------|----------|----------|
| **Frontend decodes JWT payload** | Zero extra API calls. JWT has id/email/role/nombre claims. `rut` defaults to empty string. | ✅ Chosen |
| Include user JSON in redirect URL | Works but base64-encodes PII in URL. More complexity. | ❌ Rejected |

### 4. IUsuarioRepository extension

| Option | Tradeoff | Decision |
|--------|----------|----------|
| **Add `GetFirstByRoleAsync`** | Domain interface grows by one method. Implementation is trivial. | ✅ Chosen |
| Query via `DbContext` in controller | Violates Clean Architecture boundaries | ❌ Rejected |

## Data Flow

```
Browser                         ClaveUnicaController              ClaveUnicaService
  │                                      │                              │
  │  GET /api/auth/claveunica            │                              │
  │  ?returnUrl=/portal                  │                              │
  │ ────────────────────────────────────>│                              │
  │                                      │ CreateStart(returnUrl)       │
  │                                      │ ────────────────────────────>│
  │                                      │ <──────── redirectUrl ──────│
  │  302 → authorizeUrl (stub)           │                              │
  │ <────────────────────────────────────│                              │
  │                                      │                              │
  │   (user authenticates at ClaveÚnica stub)                            │
  │                                      │                              │
  │  GET /api/auth/claveunica/callback   │                              │
  │  ?code=xxx&state=yyy                 │                              │
  │ ────────────────────────────────────>│                              │
  │                                      │ CompleteCallback(code,state) │
  │                                      │ ────────────────────────────>│
  │                                      │ <──── returnUrl ────────────│
  │                                      │                              │
  │  ── ResolveDemoUser (IUsuarioRepo) ──│                              │
  │  ── IJwtProvider.GenerateTokens ─────│                              │
  │                                      │                              │
  │  302 → /portal/claveunica/callback   │                              │
  │  ?accessToken=...&refreshToken=...   │                              │
  │  &returnUrl=...                      │                              │
  │ <────────────────────────────────────│                              │
  │                                      │                              │
  │  ClaveUnicaCallbackPage              │                              │
  │  decode JWT → User                   │                              │
  │  AuthContext.login(user, tok, ref)   │                              │
  │  navigate → returnUrl                │                              │
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Controllers/ClaveUnicaController.cs` | Create | Two GET endpoints: Start + Callback |
| `api/DocFlow.Domain/Interfaces/IUsuarioRepository.cs` | Modify | Add `GetFirstByRoleAsync(RolUsuario, CancellationToken)` |
| `api/DocFlow.Infrastructure/Repositories/UsuarioRepository.cs` | Modify | Implement query-by-role |
| `api/DocFlow.Api/appsettings.Development.json` | Modify | Add `ClaveUnica` section (empty for dev, stub = unconfigured) |
| `api/DocFlow.Api/appsettings.json` | Modify | Add `ClaveUnica` production-friendly defaults |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` | Create | Reads tokens from URL, decodes JWT, calls login(), redirects |
| `ui/src/pages/portal/PortalAccesoPage.tsx` | Modify | `START_ENDPOINT = '/api/auth/claveunica'` |
| `ui/src/routes/index.tsx` | Modify | Add route `/portal/claveunica/callback` |
| `api/DocFlow.Api.Tests/Controllers/ClaveUnicaControllerTests.cs` | Create | 5 scenarios: start configured/unconfigured, callback valid/invalid/missing-code |
| `ui/src/pages/portal/__tests__/ClaveUnicaCallbackPage.test.tsx` | Create | 2 scenarios: tokens present → login, missing → error |

## Interfaces / Contracts

### IUsuarioRepository (addition)

```csharp
// In DocFlow.Domain.Interfaces
Task<Usuario?> GetFirstByRoleAsync(RolUsuario role, CancellationToken ct = default);
```

### UsuarioRepository (implementation)

```csharp
public async Task<Usuario?> GetFirstByRoleAsync(RolUsuario role, CancellationToken ct = default)
    => await _db.Usuarios.Where(u => u.Rol == role && u.Activo).FirstOrDefaultAsync(ct);
```

### Configuration

```json
"ClaveUnica": {
  "AuthorizeUrl": "",
  "ClientId": "",
  "RedirectUri": "",
  "DemoUserId": "",
  "FrontendBaseUrl": ""
}
```

`FrontendBaseUrl`: used as prefix for the callback redirect (e.g., `http://localhost:5173` in dev). Empty = same-origin (production).

## Controller Design

```csharp
[ApiController, Route("api/auth/claveunica")]
public class ClaveUnicaController : ControllerBase
{
    // DI: IClaveUnicaService, IJwtProvider, IUsuarioRepository, IConfiguration

    [HttpGet]      // Start — 302 redirect or 200 JSON error
    public IActionResult Start([FromQuery] string? returnUrl)

    [HttpGet("callback")]  // Callback — 302 with tokens or 400
    public async Task<IActionResult> Callback(
        [FromQuery] string? code, [FromQuery] string? state, CancellationToken ct)
}
```

- **Start (configured)**: `Redirect(result.RedirectUrl!)` → 302
- **Start (unconfigured)**: `Ok(new { success = false, message })` → 200
- **Callback (valid)**: resolve demo user → `GenerateTokens` → `Redirect(frontendUrl)` → 302
- **Callback (invalid state)**: `BadRequest(new { success = false, message })` → 400
- **Callback (missing code)**: guard at top → 400

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Controller unit | 5 scenarios per CU-09 | xUnit + Moq `MockBehavior.Strict`. Mocks: `IClaveUnicaService`, `IJwtProvider`, `IUsuarioRepository` |
| Frontend component | 2 scenarios per CU-10 | vitest + testing-library. Mock `AuthContext`. Render with query params |

### Controller test scenarios (xUnit + FluentAssertions, same pattern as AuthControllerTests):
1. Start configured → 302 `RedirectResult`
2. Start unconfigured → 200 `OkObjectResult` with `{ success: false }`
3. Callback valid → 302 with tokens in URL
4. Callback invalid state → 400 `BadRequestObjectResult`
5. Callback missing code → 400 `BadRequestObjectResult`

### Frontend test scenarios:
1. Tokens present → `AuthContext.login` called, navigate to returnUrl
2. Missing tokens → error displayed, login NOT called

## Migration / Rollout

No migration required. No new DB entities. The new `GetFirstByRoleAsync` query targets existing `Usuarios` table.

## Open Questions

- [ ] **FrontendBaseUrl config**: confirm dev proxy setup. In dev, Vite serves on `:5173`, .NET API on `:5000`. The 302 redirect from API to `/portal/claveunica/callback` needs to resolve to the Vite dev server. Two options: (a) set `FrontendBaseUrl` in dev config, (b) proxy SPA through .NET's static files in dev. **Recommend (a)** for dev, keep (b) as future production path.
- [ ] **DemoUserId seeding**: does the seed script already create Receptor users with known GUIDs? If not, the fallback (`GetFirstByRoleAsync`) is the primary resolution path for fresh DBs.
