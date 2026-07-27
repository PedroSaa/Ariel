# Proposal: implementar-claveunica-oidc

## Intent

Completar el flujo OIDC de ClaveÚnica en MVP — conectar el servicio stub existente con endpoints HTTP, redirección 302, emisión de JWT demo para un usuario `Receptor` configurable, y página de callback frontend que completa el login.

## Scope

### In Scope
- `ClaveUnicaController` con `GET /api/auth/claveunica` (start → 302) y `GET /api/auth/claveunica/callback` (validate state → demo JWT → 302)
- Emisión de JWT demo mediante `IJwtProvider` + `IUsuarioRepository` (usuario configurable por `ClaveUnica:DemoUserId`)
- Página `ClaveUnicaCallbackPage` que extrae tokens de la URL y llama `AuthContext.login()`
- Ruta `/portal/claveunica/callback` en el router UI
- Corrección de URL en `PortalAccesoPage.tsx` (`/api/portal/auth/claveunica/start` → `/api/auth/claveunica`)
- Config `ClaveUnica` en `appsettings.Development.json` con valores mock
- Seed de usuario `Receptor` en `DataSeeder` para fallback

### Out of Scope
- Intercambio real de tokens OIDC con ClaveÚnica (fase 2)
- `ClaveUnicaId` en entidad `Usuario` (fase 2)
- Botón ClaveÚnica en `LoginPage` (confirmado por el usuario — solo portal ciudadano)
- Tests (se planifican en sdd-tasks)
- Refresh token rotation en el callback (el usuario demo no persiste refresh)

## Capabilities

### New Capabilities
None — el spec `claveunica-oidc` ya cubre la integración.

### Modified Capabilities
- `claveunica-oidc`: actualizar reqs CU-03 y CU-04 para reflejar el flujo de sesión demo con emisión de JWT, user configurable y callback frontend

## Approach

1. **Backend**: Nuevo `ClaveUnicaController` con DI directa de `IClaveUnicaService`, `IUsuarioRepository` e `IJwtProvider`. Start: llama `CreateStart()` y retorna `RedirectResult`. Callback: llama `CompleteCallback()`, busca usuario por `ClaveUnica:DemoUserId` en config (fallback al primer `Receptor` seed), emite demo JWT con `IJwtProvider`, redirige 302 a `/portal/claveunica/callback?accessToken=&refreshToken=&returnUrl=`.
2. **Frontend**: `ClaveUnicaCallbackPage` lee query params, llama `AuthContext.login()` con los tokens, redirige a `returnUrl`.
3. **Router**: nueva ruta anidada bajo `/portal` con lazy loading.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Controllers/ClaveUnicaController.cs` | New | Start + Callback con 302 redirect |
| `api/DocFlow.Api/appsettings.Development.json` | Modified | Sección `ClaveUnica` + `DemoUserId` |
| `api/DocFlow.Infrastructure/Data/DataSeeder.cs` | Modified | Seed usuario `Receptor` demo |
| `ui/src/pages/portal/PortalAccesoPage.tsx` | Modified | URL del botón corregida |
| `ui/src/pages/portal/ClaveUnicaCallbackPage.tsx` | New | Extrae tokens + login |
| `ui/src/routes/index.tsx` | Modified | Ruta `/portal/claveunica/callback` |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| `DemoUserId` apunta a usuario inexistente | Low | Error response claro + fallback a primer `Receptor` |
| Tokens JWT expuestos en URL/historial navegador | Med | Aceptado para MVP; fase 2 migrará a POST redirect |
| Sin `Receptor` seedeado → fallback vacío | Med | Se agrega seed en DataSeeder |

## Rollback Plan

- `ClaveUnicaController` es adición pura — no afecta endpoints existentes
- Si la ruta del callback falla, eliminar entrada en `routes/index.tsx` — el portal sigue funcionando sin ClaveÚnica
- Si el seed de `Receptor` rompe tests, revertir solo `DataSeeder.cs`
- ClaveÚnica no configurada → `CreateStart` retorna `success=false` → botón funcional pero redirige con error

## Dependencies

- `IClaveUnicaService` + `ClaveUnicaService` ya implementados y registrados
- `IJwtProvider` + `IUsuarioRepository` ya registrados en DI
- `AuthContext` con `login()` ya disponible en UI
- Feature flag `ClaveUnica.IsConfigured` implícito en `IsConfigured`

## Success Criteria

- [ ] `GET /api/auth/claveunica?returnUrl=/portal` redirige 302 a URL de authorize mock
- [ ] `GET /api/auth/claveunica/callback?code=x&state=y` valida state, emite JWT demo, redirige 302 a `/portal/claveunica/callback` con tokens
- [ ] `ClaveUnicaCallbackPage` completa login y redirige a `returnUrl`
- [ ] Botón en `PortalAccesoPage` apunta a URL correcta (`/api/auth/claveunica`)
- [ ] Sin configuración → CreateStart retorna error (no crash)
- [ ] `DemoUserId` inválido → error manejado sin crash
