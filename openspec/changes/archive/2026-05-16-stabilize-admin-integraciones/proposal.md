# Proposal: stabilizar-admin-integraciones

## Intent

Cerrar las brechas entre backend, frontend y spec en el módulo Admin Integraciones — sin añadir nuevas funcionalidades. Los 3 endpoints (LIST, GET, PUT) ya están alineados, pero hay 6 desviaciones que erosionan la confianza en la feature: tipos incorrectos, UI incompleta, 0 tests y seed data insuficiente.

## Scope

### In Scope
- **Fix BaseUrl**: `ActualizarIntegracionData.baseUrl` pasa de `?string` a `string` (requerido) para reflejar la validación del backend
- **Add `activo` toggle**: Agregar Toggle/Checkbox en el modal de edición para enviar `activo` en el PUT
- **Seed data real**: Actualizar seeds con ApiKey ficticias, activo=true y baseUrl reales para DocDigital, FirmaGob, SII
- **Tests Handler**: Unit tests para `ActualizarIntegracionCommandHandler`, `ListIntegracionesQueryHandler`, `GetIntegracionQueryHandler`
- **Tests Controller**: Integration tests para `AdminIntegracionesController` (LIST, GET, PUT, 403, 404)
- **Tests UI**: Component test para `AdminIntegracionesPage` (render listado, abrir modal, toggle activo, submit mutación)

### Out of Scope
- RHF+Zod refactor (se aplicará como patrón global más adelante)
- `MaskApiKey` deduplication (3 copias idénticas — refactor menor sin impacto funcional)
- Llamadas HTTP reales a integraciones externas

## Capabilities

### New Capabilities
None — estabilización sin nuevas capacidades.

### Modified Capabilities
None — no cambian requerimientos a nivel spec; solo se alinea implementación con spec existente.

## Approach

1. **Frontend**: Cambiar tipo `ActualizarIntegracionData.baseUrl` a requerido; agregar Toggle para `activo` en el modal; mutación envía campo `activo`
2. **Seed data**: Actualizar `DataSeeder.cs` con ApiKey ficticias, baseUrl realistas y `activo=true` para DocDigital, FirmaGob, SII; mantener `Email` como stub inactivo
3. **Handler tests**: xUnit + Moq para los 3 handlers (list, get-by-id, update) incluyendo casos: éxito, integración no encontrada, ApiKey vacía conserva existente
4. **Controller tests**: WebApplicationFactory con `[Authorize]` mock; probar 200 OK (GET list, GET by id, PUT), 404 (id inexistente), 403 (rol no Administrador)
5. **UI tests**: Vitest + Testing Library; renderizar con mocks de TanStack Query; verificar listado, apertura de modal, toggle activo, submit con datos correctos

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminIntegracionesApi.ts` | Modified | `baseUrl` pasa de `?string` a `string`; `activo` se vuelve requerido |
| `ui/src/pages/admin/AdminIntegracionesPage.tsx` | Modified | Agregar Toggle para `activo` en modal |
| `api/.../Infrastructure/Data/DataSeeder.cs` | Modified | Seeds con datos realistas |
| `api/.../Application/Admin/Integraciones/Commands/...Handler.cs` | Unchanged | Ya funcional — no tocar |
| `api/.../Application/Admin/Integraciones/Queries/List*` | Unchanged | Ya funcional |
| `api/.../Application/Admin/Integraciones/Queries/Get*` | Unchanged | Ya funcional |
| `api/.../Application.Admin.Integraciones.Tests/` | New | Unit tests handlers |
| `api/.../Api.Admin.Integraciones.Tests/` | New | Integration tests controller |
| `ui/src/pages/admin/AdminIntegracionesPage.test.tsx` | New | Component test |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| PUT envía `activo=false` por omisión desde UI legacy | Low | El cambio explícito de tipo de `activo` elimina el defaulting a `false` |
| Pruebas de integración requieren autenticación | Low | Usar `WebApplicationFactory` con `TestAuthHandler` (patrón existente en proyecto) |

## Rollback Plan

- Todos los cambios son aditivos o correctivos tipo-safe
- Revertir commit de `stabilize-admin-integraciones` en caso de regresión
- Seed data está guardada tras `if (!await db.ConfiguracionesIntegracion.AnyAsync())` — regenerar requiere truncar tabla manual

## Dependencies

- Proyecto ya tiene xUnit + Moq + WebApplicationFactory configurados
- Proyecto ya tiene Vitest + Testing Library configurados

## Success Criteria

- [ ] `baseUrl` es requerido en frontend (TypeScript lo exige)
- [ ] Modal de edición tiene toggle `activo` que se envía en PUT
- [ ] Seeds contienen ApiKey ficticia y `activo=true` para DocDigital, FirmaGob, SII
- [ ] Handler tests: 3 handlers cubiertos con casos éxito + error (mín. 6 tests)
- [ ] Controller tests: LIST, GET, PUT, 404, 403 (mín. 5 tests)
- [ ] UI tests: render listado, modal, toggle, submit (mín. 2 tests)
- [ ] `dotnet test` y `npx vitest run` pasan sin errores
