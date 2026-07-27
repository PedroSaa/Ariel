# Tasks: fase16-admin-sistema

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~1,800–2,200 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 → PR2 → PR3 → PR4 (stacked to main) |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Domain + EF stubs + admin-usuarios backend | PR 1 | Base: main; ~380 lines |
| 2 | admin-departamentos + admin-configuracion + admin-integraciones backend | PR 2 | Base: PR1 branch; ~390 lines |
| 3 | admin-auditoria + admin-respaldos + all 6 controllers wired | PR 3 | Base: PR2 branch; ~380 lines |
| 4 | Frontend: AdminLayout + 6 pages + API clients + routes | PR 4 | Base: PR3 branch; ~400 lines |

---

## Phase 1: Foundation — Domain + EF stubs (PR 1)

- [ ] 1.1 Create `Domain/Enums/TipoIntegracion.cs` (DocDigital, FirmaGob, SII)
- [ ] 1.2 Create `Domain/Enums/EstadoRespaldo.cs` (Pendiente, Completado, Fallido)
- [ ] 1.3 Create `Domain/Entities/ConfiguracionSistema.cs` (Id, Clave, Valor, Descripcion, CreadoEn, ActualizadoEn)
- [ ] 1.4 Create `Domain/Entities/ConfiguracionIntegracion.cs` (Id, Nombre, Tipo, BaseUrl, ApiKey, Activo, CreadoEn, ActualizadoEn)
- [ ] 1.5 Create `Domain/Entities/RegistroAuditoria.cs` (Id, UsuarioId, Accion, Entidad, EntidadId, Detalle, CreadoEn — write-only)
- [ ] 1.6 Create `Domain/Entities/Respaldo.cs` (Id, Nombre, FechaCreacion, TamanioBytes, Estado, Ruta)
- [ ] 1.7 Create `Domain/Interfaces/IAdminUsuariosRepository.cs`
- [ ] 1.8 Create `Domain/Interfaces/IAdminDepartamentosRepository.cs`
- [ ] 1.9 Create `Domain/Interfaces/IAdminConfiguracionRepository.cs`
- [ ] 1.10 Create `Domain/Interfaces/IAdminIntegracionesRepository.cs`
- [ ] 1.11 Create `Domain/Interfaces/IAuditoriaRepository.cs`
- [ ] 1.12 Create `Domain/Interfaces/IAdminRespaldosRepository.cs`
- [ ] 1.13 Create `Infrastructure/Persistence/Configurations/ConfiguracionSistemaConfiguration.cs`
- [ ] 1.14 Create `Infrastructure/Persistence/Configurations/ConfiguracionIntegracionConfiguration.cs`
- [ ] 1.15 Create `Infrastructure/Persistence/Configurations/RegistroAuditoriaConfiguration.cs`
- [ ] 1.16 Create `Infrastructure/Persistence/Configurations/RespaldoConfiguration.cs`
- [ ] 1.17 Add 4 `DbSet<>` properties + TODO migration comment to `DocFlowDbContext.cs`

## Phase 2: Backend admin-usuarios (PR 1, continued)

- [ ] 2.1 Create `Application/Admin/Usuarios/DTOs/UsuarioAdminDto.cs` + `CreateUsuarioAdminCommand.cs` + `UpdateUsuarioAdminCommand.cs`
- [ ] 2.2 Create `Application/Admin/Usuarios/Commands/CreateUsuarioAdminHandler.cs` (hash password, 409 on dup email, inject IAuditoriaRepository)
- [ ] 2.3 Create `Application/Admin/Usuarios/Commands/UpdateUsuarioAdminHandler.cs` (nombre/rol/departamentoId only, audit)
- [ ] 2.4 Create `Application/Admin/Usuarios/Commands/ActivarUsuarioHandler.cs` + `DesactivarUsuarioHandler.cs` (audit + invalidate refresh tokens)
- [ ] 2.5 Create `Application/Admin/Usuarios/Commands/ResetPasswordUsuarioHandler.cs` (hash + invalidate refresh tokens, audit)
- [ ] 2.6 Create `Application/Admin/Usuarios/Queries/GetUsuariosAdminQuery.cs` + handler (paginated, filterable by rol/departamento/activo)
- [ ] 2.7 Create `Application/Admin/Usuarios/Queries/GetUsuarioByIdAdminQuery.cs` + handler
- [ ] 2.8 Create `Infrastructure/Persistence/Repositories/AdminUsuariosRepository.cs`
- [ ] 2.9 Create `Api/Controllers/AdminUsuariosController.cs` with `[Authorize(Roles = "Administrador")]` — 7 endpoints

## Phase 3: Backend admin-departamentos + admin-configuracion + admin-integraciones (PR 2)

- [ ] 3.1 Create `Application/Admin/Departamentos/DTOs/` + Commands (Create, Update, Activar, Desactivar) + handlers (409 on dup codigo, audit)
- [ ] 3.2 Create `Application/Admin/Departamentos/Queries/` GetAll + handler (filterable by activo)
- [ ] 3.3 Create `Infrastructure/Persistence/Repositories/AdminDepartamentosRepository.cs`
- [ ] 3.4 Create `Api/Controllers/AdminDepartamentosController.cs` — 5 endpoints
- [ ] 3.5 Create `Application/Admin/Configuracion/DTOs/` + `UpsertConfiguracionCommand.cs` + handler (creates if not exists, updates ActualizadoEn, audit)
- [ ] 3.6 Create `Application/Admin/Configuracion/Queries/` GetAll + GetByClave handlers (404 on missing)
- [ ] 3.7 Create `Infrastructure/Persistence/Repositories/AdminConfiguracionRepository.cs`
- [ ] 3.8 Add seed data for 4 default config keys in `Infrastructure/Persistence/DataSeeder.cs`
- [ ] 3.9 Create `Api/Controllers/AdminConfiguracionController.cs` — 3 endpoints
- [ ] 3.10 Create `Application/Admin/Integraciones/DTOs/` + `UpdateIntegracionCommand.cs` + handler (no HTTP calls, mask ApiKey in DTO)
- [ ] 3.11 Create `Application/Admin/Integraciones/Queries/` GetAll + GetById handlers (ApiKeyMasked computed)
- [ ] 3.12 Create `Infrastructure/Persistence/Repositories/AdminIntegracionesRepository.cs`
- [ ] 3.13 Seed 3 stub integration records (DocDigital, FirmaGob, SII) in `DataSeeder.cs`
- [ ] 3.14 Create `Api/Controllers/AdminIntegracionesController.cs` — 3 endpoints

## Phase 4: Backend admin-auditoria + admin-respaldos (PR 3)

- [ ] 4.1 Create `Infrastructure/Persistence/Repositories/AuditoriaRepository.cs` (Add only — no update/delete)
- [ ] 4.2 Create `Application/Admin/Auditoria/Queries/GetAuditoriaQuery.cs` + handler (paginated, filterable by usuarioId/entidad/desde/hasta)
- [ ] 4.3 Create `Application/Admin/Auditoria/Queries/GetAuditoriaByIdQuery.cs` + handler
- [ ] 4.4 Create `Api/Controllers/AdminAuditoriaController.cs` — 2 endpoints
- [ ] 4.5 Create `Application/Admin/Respaldos/Commands/TriggerRespaldoCommand.cs` + handler (stub: create record with Estado=Completado, auto-name)
- [ ] 4.6 Create `Application/Admin/Respaldos/Queries/GetRespaldosQuery.cs` + handler
- [ ] 4.7 Create `Infrastructure/Persistence/Repositories/AdminRespaldosRepository.cs`
- [ ] 4.8 Create `Api/Controllers/AdminRespaldosController.cs` — 2 endpoints
- [ ] 4.9 Register all 6 repository interfaces in DI (`Program.cs` / service registration)

## Phase 5: Frontend (PR 4)

- [ ] 5.1 Create `src/components/templates/AdminLayout.tsx` (left sidebar nav, `ProtectedRoute(allowedRoles=['Administrador'])` wrapper)
- [ ] 5.2 Create `src/services/adminUsuariosService.ts` (all 7 API calls)
- [ ] 5.3 Create `src/pages/admin/UsuariosPage.tsx` (DataGrid: Nombre/Email/Rol/Departamento/Activo/Acciones, create/edit modal, toggle active)
- [ ] 5.4 Create `src/services/adminDepartamentosService.ts` + `src/pages/admin/DepartamentosPage.tsx`
- [ ] 5.5 Create `src/services/adminConfiguracionService.ts` + `src/pages/admin/ConfiguracionPage.tsx`
- [ ] 5.6 Create `src/services/adminIntegracionesService.ts` + `src/pages/admin/IntegracionesPage.tsx`
- [ ] 5.7 Create `src/services/adminAuditoriaService.ts` + `src/pages/admin/AuditoriaPage.tsx` (read-only DataGrid with date-range filter)
- [ ] 5.8 Create `src/services/adminRespaldosService.ts` + `src/pages/admin/RespaldosPage.tsx` (list + trigger button)
- [ ] 5.9 Update `src/router.tsx` — add `/admin/*` route group under `AdminLayout` with lazy imports

---

## Dependencies

```
Phase 1 → Phase 2 → Phase 3 → Phase 4 → Phase 5
              (IAuditoriaRepository used by Phases 2, 3)
```

## Open Questions (from design)

- `DesactivarDepartamento`: block if department has active users? Spec is silent — treat as allowed for now.
- `ResetPasswordUsuario`: confirm `RefreshTokens` table exists before implementing token invalidation.
