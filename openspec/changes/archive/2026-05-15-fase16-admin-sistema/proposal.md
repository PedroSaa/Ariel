# Proposal: fase16-admin-sistema

## Intent

The system lacks a centralized admin surface. Administrators have no UI to manage users, departments, system config, integrations, audit logs, or backups. This change delivers the complete admin module, completing the management layer needed before production.

## Scope

### In Scope
- User CRUD (list, create, edit, activate/deactivate, reset password) + role assignment
- Department CRUD (list, create, edit, activate/deactivate)
- System configuration: key-value pairs (institution name, logo URL, limits)
- External integrations config viewer/editor (DocDigital, FirmaGob, SII) — stub/mock, no real HTTP
- Audit log: paginated read of admin actions (who, what, when)
- Backup: manual trigger + list available backups — stub/mock, no real engine

### Out of Scope
- Real HTTP calls to DocDigital / FirmaGob / SII (deferred)
- Real backup engine (deferred)
- EF migrations (deferred — no build available)
- Role entities (roles stay as `RolUsuario` enum, no separate table)

## Capabilities

### New Capabilities
- `admin-departamentos`: Department CRUD backend + UI under `/admin/departamentos`
- `admin-configuracion`: System key-value config backend + UI under `/admin/configuracion`
- `admin-integraciones`: Integration config stub backend + UI under `/admin/integraciones`
- `admin-auditoria`: Audit log entity, write-on-action, paginated read + UI under `/admin/auditoria`
- `admin-respaldos`: Backup stub backend + UI under `/admin/respaldos`

### Modified Capabilities
- `admin-user-management`: Extend authorization to `Administrador`-only (remove `Operador`), add role-assignment endpoint, align with new audit log writes

## Approach

**Backend (.NET 9 Clean Architecture):**
- New `AdminController` (or sub-controllers) under `/api/admin/*` with `[Authorize(Roles = "Administrador")]`
- CQRS commands/queries per domain: Users, Departments, Config, Integrations, Audit, Backups
- `RegistroAuditoria` entity (Id, UsuarioId, Accion, Detalle, FechaHora) — EF entity, migration deferred
- `ConfiguracionSistema` entity (Clave, Valor, Descripcion) — seeded with defaults
- `ConfiguracionIntegracion` entity (Nombre, Configuracion JSON) — stub data
- Backup commands return mocked response (no real engine)

**Frontend (React 19):**
- New `/admin/*` routes under an admin layout with sidebar nav
- Pages: Usuarios, Departamentos, Configuración, Integraciones, Auditoría, Respaldos
- Reuse existing `DataGrid`, `ModalDialog`, `FormField` atoms

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `backend/DocFlow.Api/Controllers/Admin/` | New | Admin sub-controllers |
| `backend/DocFlow.Application/Features/Admin/` | New | CQRS handlers for all 6 domains |
| `backend/DocFlow.Domain/Entities/` | New | `RegistroAuditoria`, `ConfiguracionSistema`, `ConfiguracionIntegracion` |
| `backend/DocFlow.Infrastructure/Persistence/` | Modified | DbContext additions (migration deferred) |
| `frontend/src/pages/admin/` | New | 6 admin pages + shared layout |
| `frontend/src/features/admin/` | New | API hooks, store slices per domain |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Migration blocked — no build | High | Entities defined, `DbSet` added, migration left as TODO comment |
| Scope creep on integrations | Med | Strict stub contract — no real HTTP, only config CRUD |
| Admin layout conflicts with existing nav | Low | New layout wrapper, no changes to existing shell |

## Rollback Plan

All new code lives in `Admin/` namespaces and `/admin/*` routes. No existing endpoints modified (except auth scope on `admin-user-management`). Rollback = delete `Admin/` folders and revert `AdminController` registration.

## Dependencies

- Existing `Usuario.cs`, `Departamento.cs`, `RolUsuario` enum (confirmed present)
- Existing `GetUsuariosQuery` + `GetDepartamentosQuery` (reusable for admin reads)
- JWT auth middleware already in place

## Success Criteria

- [ ] All `/api/admin/*` endpoints return 403 for non-Administrador roles
- [ ] User CRUD + role assignment fully functional end-to-end
- [ ] Department CRUD fully functional end-to-end
- [ ] System config key-value read/write works
- [ ] Integration config stubs return and accept config JSON
- [ ] Audit log records user/department/config write actions
- [ ] Backup stub returns mock response; list shows mock entries
- [ ] All 6 admin UI pages render and interact correctly
