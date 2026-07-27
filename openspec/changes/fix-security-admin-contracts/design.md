# Design: fix-security-admin-contracts

## Technical Approach

12 fixes independientes, cada uno minimalista y retrocompatible. Sin cambios de lógica de negocio. Se implementan en **2 slices** para mantener PRs revisables (~400-500 líneas c/u). Cada slice toca exactamente las capas afectadas sin propagación lateral.

---

## Architecture Decisions

### Decision: Route Aliases vía acciones duplicadas

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Middleware redirect | Oculta intención, complica testing | ❌ |
| `MapWhen` / reescritura |Overengineered para 4 rutas | ❌ |
| Acción duplicada que llama al handler | Explícito, sencillo, testeable | ✅ |

Nuevas rutas son acciones `[HttpX]` independientes que invocan el mismo MediatR handler. Rutas viejas no se modifican.

### Decision: Login MFA — mfaCode opcional en request body

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Solo endpoint unificado | Rompe frontend antiguo | ❌ |
| Mantener ambos endpoints | Backward-compat, mínimo cambio | ✅ |
| Middleware que mergea | Opaco, difícil de seguir | ❌ |

`LoginRequestDto` agrega `MfaCode?` opcional. `LoginCommand` lo recibe. Si hay MFA y viene `MfaCode`, se verifica inline y se emiten tokens. Si hay MFA y NO viene `MfaCode`, se lanza `MfaRequiredException` (comportamiento actual). Endpoint `POST /api/auth/login/mfa` se mantiene como alias.

### Decision: PermisosDto.Reportes de bool a string

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| `object` con conversión manual | Type-safety pérdido | ❌ |
| Custom JsonConverter | Limpio, transparente, reutilizable | ✅ |

Se cambia `bool Reportes` → `string Reportes`. Se registra `JsonConverter<PermisosDto>` que en deserialización acepta `true`→`"ver"`, `false`→`"none"`, string literal. Serialización siempre emite string.

### Decision: Integraciones ruta `{servicio}` sin constraint de GUID

Se elimina el constraint `:guid` de `PUT {id:guid}` → `PUT {servicio}`. El handler hace `Guid.TryParse`: si es GUID busca por Id, si no busca por Nombre mediante método nuevo `GetByNombreAsync` en repositorio.

---

## Data Flow

```
Slice 1 — Core
  Usuario.ClaveUnicaId ──→ EF Configuration ──→ Migration (additive, nullable)
  LoginRequestDto { mfaCode? } ──→ LoginCommand ──→ LoginCommandHandler
  PermisosDto.Reportes: bool→string ──→ JsonConverter ──→ response siempre string
  ResetPassword: IRequest → IRequest<string> ──→ controller retorna { "newPassword" }
  GET /api/admin/roles/{id} ──→ GetRolQuery ──→ RolRepository.GetByIdAsync

Slice 2 — Extensions
  GET /api/usuarios ──→ UsuariosPublicController ──→ ListUsuariosQuery (sin auth admin)
  GET /api/roles ──→ RolesPublicController ──→ IRolRepository.GetAllAsync
  PUT integraciones/{servicio} ──→ parse Guid|nombre ──→ handler existente
  GET auditoria/exportar?accion= ──→ ExportAuditoriaQuery ──→ CSV response
  POST respaldos ──→ alias → TriggerRespaldoCommand
  GET|PUT respaldos/configuracion ──→ alias → handler existente
```

---

## File Changes

### Slice 1 — Core

| File | Action | Description |
|------|--------|-------------|
| `Domain/Entities/Usuario.cs` | Modify | Add `ClaveUnicaId` (string?) + `SetClaveUnicaId()` |
| `Infrastructure/Data/Configurations/UsuarioConfiguration.cs` | Modify | Add columna `claveunica_id` |
| `Infrastructure/Migrations/AddClaveUnicaId.cs` | **Create** | Migration additive, nullable, sin seed |
| `Application/Auth/DTOs/PermisosDto.cs` | Modify | `string Reportes` en vez de `bool` |
| `Application/Auth/DTOs/JsonConverters/PermisosDtoConverter.cs` | **Create** | JsonConverter acepta bool o string |
| `Application/Auth/DTOs/LoginRequestDto.cs` | Modify | Add `string? MfaCode` |
| `Application/Auth/Commands/Login/LoginCommand.cs` | Modify | Add `string? MfaCode`, handler verifica MFA si aplica |
| `Application/Auth/DTOs/LoginResultDto.cs` | Modify | (sin cambios, ya incluye `UsuarioDto`) |
| `Application/Auth/DTOs/UsuarioDto.cs` | Modify | (sin cambios, `Permisos` es `PermisosDto`) |
| `Application/Auth/DTOs/AuthUserMapper.cs` | Modify | `GetPermisos` usa `"ver"`/`"none"` en Reportes |
| `Api/Controllers/AuthController.cs` | Modify | Login pasa `mfaCode` al command |
| `Application/Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` | Modify | Retorna `IRequest<string>` con `newPassword` |
| `Api/Controllers/AdminUsuariosController.cs` | Modify | ResetPassword retorna `{ "newPassword" }` |
| `Api/Controllers/RolesController.cs` | Modify | Add `GET {id}` action |
| `Application/Admin/Roles/Queries/GetRol/GetRolQuery.cs` | **Create** | Query + Handler para rol por Id |
| `Api/Controllers/ClaveUnicaController.cs` | Modify | Guardar `sub` claim como `ClaveUnicaId` |
| `Domain/Interfaces/IIntegracionRepository.cs` | Modify | Add `GetByNombreAsync(string)` |

### Slice 2 — Extensions

| File | Action | Description |
|------|--------|-------------|
| `Api/Controllers/UsuariosPublicController.cs` | **Create** | `GET /api/usuarios`, `GET /api/usuarios/{id}` sin auth admin |
| `Api/Controllers/RolesPublicController.cs` | **Create** | `GET /api/roles` sin auth admin |
| `Api/Controllers/AdminIntegracionesController.cs` | Modify | `PUT {servicio}` sin constraint GUID, parse interno |
| `Infrastructure/Repositories/IntegracionRepository.cs` | Modify | Implementar `GetByNombreAsync` |
| `Domain/Interfaces/IAuditoriaRepository.cs` | Modify | Add `string? accion` a `GetPaginatedAsync` |
| `Infrastructure/Repositories/AuditoriaRepository.cs` | Modify | Filtrar por `accion` |
| `Application/Admin/Auditoria/Queries/ListAuditoria/ListAuditoriaQuery.cs` | Modify | Add `string? Accion` |
| `Api/Controllers/AdminAuditoriaController.cs` | Modify | Add `accion` query param, add `GET exportar` |
| `Application/Admin/Auditoria/Queries/ExportAuditoria/ExportAuditoriaQuery.cs` | **Create** | Query + Handler para CSV export |
| `Api/Controllers/AdminRespaldosController.cs` | Modify | Add `POST` (alias trigger), `GET configuracion`, `PUT configuracion` |
| `Application/Admin/Auditoria/Interfaces/IAuditoriaCsvService.cs` | **Create** | Interfaz para generar CSV |
| `Infrastructure/Services/AuditoriaCsvService.cs` | **Create** | Implementación con `System.Text.Json` + CsvHelper |

---

## Interfaces / Contracts

### GetRolQuery (nuevo)

```csharp
public record GetRolQuery(Guid Id) : IRequest<RolDto>;
// Handler usa IRolRepository.GetByIdAsync
```

### ExportAuditoriaQuery (nuevo)

```csharp
public record ExportAuditoriaQuery(
    Guid? UsuarioId, string? Entidad, string? Accion,
    DateTime? Desde, DateTime? Hasta
) : IRequest<byte[]>; // CSV bytes
```

### IIntegracionRepository — método nuevo

```csharp
Task<ConfiguracionIntegracion?> GetByNombreAsync(string nombre);
```

---

## Testing Strategy

| Layer | Qué probar | Approach |
|-------|-----------|----------|
| Unit | PermisosDto deserialización (bool y string) | JsonSerializer + converter |
| Unit | LoginCommand con mfaCode | Mock IUsuarioRepository + IJwtProvider |
| Unit | ResetPassword retorna newPassword | Handler test + controller test |
| Unit | GetRolQuery existente y 404 | Handler test con mock |
| Unit | ExportAuditoriaQuery genera CSV bytes | Handler test con mock |
| Integration | Rutas alias responden igual que originales | WebApplicationFactory |
| Integration | Migration ClaveUnicaId es additive | Test con PostgreSQL |
| Integration | `PUT integraciones/{servicio}` contra GUID y nombre | WebApplicationFactory |

---

## Migration / Rollout

- `ClaveUnicaId`: migración additive, nullable, sin seed. Rollback: `Down()` elimina columna.
- Nuevas rutas: no afectan rutas existentes. Rollback: eliminar acciones nuevas.
- Cambio `PermisosDto.Reportes`: el converter acepta bool legacy, no hay breaking change en deserialización. Serialización cambia a string, pero ningún cliente existente depende del formato (no hay campo `reportes` documentado como bool).
- Rollback general: revertir commit. Sin migración de datos. Zero-downtime.

---

## Open Questions

- [ ] Ninguna. Todos los cambios están cubiertos por specs y proposal validado.
