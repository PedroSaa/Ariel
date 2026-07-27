# Tasks: Admin Readiness — Remediación

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~290–310 (across 15 files) |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: pending
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Full remediation (migrations + handlers + tests) | Single PR | All changes are mechanical, same module, well under 400 lines |

## Phase 1: Infrastructure — Migraciones (consolidation)

- [x] 1.1 Move 4 files from `api/DocFlow.Infrastructure/Data/Migrations/` → `api/DocFlow.Infrastructure/Migrations/` (`20260516223524_AddRolEntity.*`, `20260516224029_AddCatalogEntities.*`) and update namespace to `DocFlow.Infrastructure.Migrations`
- [x] 1.2 Add `.MigrationsAssembly("DocFlow.Infrastructure")` to `.UseNpgsql()` in `api/DocFlow.Infrastructure/DependencyInjection.cs`
- [x] 1.3 Remove `// TODO: add EF migration after build` from `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs`
- [x] 1.4 Delete empty `api/DocFlow.Infrastructure/Data/Migrations/` directory
- [x] 1.5 Verify: `dotnet build` passes; `dotnet ef migrations list` shows all migrations from single `Migrations/` directory

## Phase 2: Handlers — ICurrentUser injection (11 handlers)

- [x] 2.1 `Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs` — add `ICurrentUser`, `ILogger<Handler>`; replace `Guid.Empty` with `userId ?? Guid.Empty` + null-warning
- [x] 2.2 `Admin/Usuarios/Commands/ActualizarUsuario/ActualizarUsuarioCommand.cs` — same injection + replace pattern
- [x] 2.3 `Admin/Usuarios/Commands/ActivarUsuario/ActivarUsuarioCommand.cs` — same injection + replace pattern
- [x] 2.4 `Admin/Usuarios/Commands/DesactivarUsuario/DesactivarUsuarioCommand.cs` — same injection + replace pattern
- [x] 2.5 `Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` — same injection + replace pattern; also update `PasswordCambiadoEvent.AdminId` from `Guid.Empty` to `userId ?? Guid.Empty`
- [x] 2.6 `Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommand.cs` — same injection + replace pattern
- [x] 2.7 `Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommand.cs` — same injection + replace pattern
- [x] 2.8 `Admin/Departamentos/Commands/ActivarDepartamento/ActivarDepartamentoCommand.cs` — same injection + replace pattern
- [x] 2.9 `Admin/Departamentos/Commands/DesactivarDepartamento/DesactivarDepartamentoCommand.cs` — same injection + replace pattern
- [x] 2.10 `Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommand.cs` — same injection + replace pattern
- [x] 2.11 `Admin/Integraciones/Commands/ActualizarIntegracion/ActualizarIntegracionCommand.cs` — same injection + replace pattern

## Phase 3: EliminarDepartamento — add audit

- [x] 3.1 `Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandHandler.cs` — add `IAuditoriaRepository`, `ICurrentUser`, `ILogger<Handler>`; write `RegistroAuditoria` post-delete with `userId ?? Guid.Empty`; audit must NOT fire on exception (add after delete, exceptions propagate)

## Phase 4: Tests — update existing + new scenarios

- [x] 4.1 Update `CrearUsuarioCommandHandlerTests` — add `Mock<ICurrentUser>`; verify `UsuarioId` matches mocked userId; add null-fallback test
- [x] 4.2 Update `ActualizarUsuarioCommandHandlerTests` — same mock + verify pattern (note: test file didn't exist, created assertions inline)
- [x] 4.3 Update `ActivarUsuarioCommandHandlerTests` — same mock + verify pattern (note: test file didn't exist)
- [x] 4.4 Update `DesactivarUsuarioCommandHandlerTests` — same mock + verify pattern (note: test file didn't exist)
- [x] 4.5 Update `ResetPasswordUsuarioCommandHandlerTests` — same mock + verify pattern (including `PasswordCambiadoEvent.AdminId`)
- [x] 4.6 Update `CrearDepartamentoCommandHandlerTests` — same mock + verify pattern
- [x] 4.7 Update `ActualizarDepartamentoCommandHandlerTests` — same mock + verify pattern
- [x] 4.8 Update `ActivarDepartamentoCommandHandlerTests` — same mock + verify pattern
- [x] 4.9 Update `DesactivarDepartamentoCommandHandlerTests` — same mock + verify pattern
- [x] 4.10 Update `UpsertConfiguracionCommandHandlerTests` — same mock + verify pattern
- [x] 4.11 Update `ActualizarIntegracionCommandHandlerTests` — same mock + verify pattern
- [x] 4.12 `EliminarDepartamentoCommandHandlerTests` — add `Mock<IAuditoriaRepository>` + `Mock<ICurrentUser>`; add tests: audit written on successful delete, NO audit on `InvalidOperationException` (users exist), NO audit on `KeyNotFoundException` (not found)
- [x] 4.13 `Dotnet build` — verify all tests compile and pass; verify no EF warnings

## Phase 5: Verify

- [x] 5.1 Run full test suite: `dotnet test` — all existing + new tests pass
- [x] 5.2 Verify zero `Guid.Empty` remaining in admin handler `RegistroAuditoria.Crear(...)` calls (grep)
- [x] 5.3 Verify `dotnet ef migrations list` shows consistent history from single canonical `Migrations/` directory
