# Design: Admin Readiness — Remediación

## Technical Approach

Tres cambios mecánicos y ortogonales: (1) inyectar `ICurrentUser` en los 11 handlers admin que escriben auditoría para reemplazar `Guid.Empty` por el ID real del admin autenticado, (2) agregar auditoría + `ICurrentUser` a `EliminarDepartamentoCommandHandler` que hoy no audita, (3) consolidar `Data/Migrations/` → `Migrations/` con `MigrationsAssembly` explícito.

Un solo slice: todos los cambios son del mismo módulo (admin), mecánicos, y no requieren despliegue gradual.

## Architecture Decisions

### Patrón de captura de actor

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Inyectar `ICurrentUser` + `ILogger<T>` en cada handler | +Consistente con patrón Auth handlers; +Testeable; +Explícito | ✅ **Elegido** |
| Behavior de pipeline centralizado | Sobrediseño para 11 handlers que ya tienen `IAuditoriaRepository` | ❌ |
| Helper estático compartido | Abstracción prematura; 11 handlers es el límite donde inline es mejor que DRY | ❌ |

### Qué hacer cuando `ICurrentUser.UserId` es null

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Fallback `Guid.Empty` + log warning | +Simple; +Cubre edge case (fuera de HTTP) | ✅ **Elegido** |
| Lanzar excepción | Handler en background jobs rompería | ❌ |
| Omitir auditoría | Rompe contrato: toda escritura debe auditarse | ❌ |

### Duplicación de código de auditoría

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| **Inline explícito en cada handler** | +Auto-contenido; +Diff mínimo vs estado actual; -3 líneas repetidas | ✅ **Elegido** |
| Helper compartido (`AuditoriaHelper.CrearConActor`) | +DRY; -Nuevo archivo/concepto; -Diff más grande | ❌ Se difiere a refactor futuro |

### Migrations — consolidación

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| Mover `Data/Migrations/*` → `Migrations/` + `MigrationsAssembly` | +Fuente de verdad única; +Snapshot ya en `Migrations/` | ✅ **Elegido** |
| Mover `Migrations/*` → `Data/Migrations/` | Invierte la convención actual — `Migrations/` tiene el snapshot y es el directorio canónico | ❌ |
| Dejar ambos y configurar `MigrationsAssembly` | No resuelve split-brain — EF Core migra desde UN directorio | ❌ |

### ¿Un slice o múltiples?

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| **Un solo slice** | +Atómico; +Rollback simple (revertir PR); -PR más grande (~400 líneas) | ✅ **Elegido** |
| 3 slices separados | +Aislamiento; -Overhead de 3 PRs/reviews para cambios mecánicos | ❌ |

## Data Flow

```
HTTP Request → AdminController → MediatR Handler
     │
     ├─ ICurrentUser.UserId (Guid?)  ← del JWT via HttpContext
     │
     ├─ Guard: if null → log warning
     │                              ┌─ Usuario ?? Guid.Empty
     ├─ RegistroAuditoria.Crear(───┤
     │                              └─ Acción, Entidad, Detalle...)
     └─ IAuditoriaRepository.AddAsync
```

```
Migrations: DbContext (MigrationsAssembly = "DocFlow.Infrastructure")
                │
                └── Migrations/  ← único directorio canónico
                    ├── DocFlowDbContextModelSnapshot.cs  (existe)
                    ├── 20260515055258_InitialCreate.*     (existe)
                    ├── 20260516211336_AddSecurityAuthFields.*  (existe)
                    ├── 20260516223524_AddRolEntity.*      ← MOVER de Data/Migrations/
                    └── 20260516224029_AddCatalogEntities.* ← MOVER de Data/Migrations/
```

## File Changes

### Application Layer — handlers (modify)

| File | Cambio |
|------|--------|
| `Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Usuarios/Commands/ActualizarUsuario/ActualizarUsuarioCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Usuarios/Commands/ActivarUsuario/ActivarUsuarioCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Usuarios/Commands/DesactivarUsuario/DesactivarUsuarioCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` (también en `PasswordCambiadoEvent.AdminId`) |
| `Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Departamentos/Commands/ActivarDepartamento/ActivarDepartamentoCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Departamentos/Commands/DesactivarDepartamento/DesactivarDepartamentoCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |
| `Admin/Integraciones/Commands/ActualizarIntegracion/ActualizarIntegracionCommand.cs` | +`ICurrentUser`, `ILogger<Handler>`; reemplazar `Guid.Empty` |

### Application Layer — EliminarDepartamento (nuevo handler completo separado del command)

| File | Cambio |
|------|--------|
| `Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommandHandler.cs` | +`IAuditoriaRepository`, `ICurrentUser`, `ILogger`; audit post-delete exitoso; omitir audit en excepción |

### Infrastructure Layer

| File | Cambio |
|------|--------|
| `Infrastructure/DependencyInjection.cs` | +`.UseNpgsql(cs, npgsql => npgsql.MigrationsAssembly("DocFlow.Infrastructure"))` |
| `Infrastructure/Data/DocFlowDbContext.cs` | Remover `// TODO: add EF migration after build` |
| `Infrastructure/Data/Migrations/*` (4 files) | Mover a `Infrastructure/Migrations/` y actualizar namespace → `DocFlow.Infrastructure.Migrations` |
| `Infrastructure/Data/Migrations/` | Eliminar (directorio vacío) |

### Test Layer

| File | Cambio |
|------|--------|
| 10 tests files existentes con `IAuditoriaRepository` mock | +Mock `ICurrentUser` + verify `UsuarioId` coincide con mock |
| `...EliminarDepartamentoCommandHandlerTests.cs` | +Mock `IAuditoriaRepository` + `ICurrentUser` + asserts de audit y no-audit en excepción |

## Patrón exacto de handler modificado

El diff en cada handler existente:

```diff
 public class CrearUsuarioCommandHandler : IRequestHandler<CrearUsuarioCommand, UsuarioAdminDto>
 {
     private readonly IUsuarioAdminRepository _repo;
     private readonly IAuditoriaRepository _auditoria;
     private readonly IPasswordHasher _passwordHasher;
+    private readonly ICurrentUser _currentUser;
+    private readonly ILogger<CrearUsuarioCommandHandler> _logger;

     public CrearUsuarioCommandHandler(
         IUsuarioAdminRepository repo,
         IAuditoriaRepository auditoria,
-        IPasswordHasher passwordHasher)
+        IPasswordHasher passwordHasher,
+        ICurrentUser currentUser,
+        ILogger<CrearUsuarioCommandHandler> logger)
     {
         ...
+        _currentUser = currentUser;
+        _logger = logger;
     }

     public async Task<UsuarioAdminDto> Handle(...)
     {
         ...
-        var registro = RegistroAuditoria.Crear(Guid.Empty, ...);
+        var usuarioId = _currentUser.UserId;
+        if (usuarioId is null)
+            _logger.LogWarning("UserId null — fallback Guid.Empty para {Handler}", nameof(CrearUsuarioCommandHandler));
+        var registro = RegistroAuditoria.Crear(usuarioId ?? Guid.Empty, ...);
         await _auditoria.AddAsync(registro);
         ...
     }
 }
```

## Testing Strategy

| Layer | Qué probar | Cómo |
|-------|-----------|------|
| Unit (handlers existentes) | Audit escribe con `ICurrentUser.UserId` real | `_currentUserMock.Setup(c => c.UserId).Returns(adminId)` → `Verify(addAsync, r => r.UsuarioId == adminId)` |
| Unit (handlers existentes) | Fallback null → Guid.Empty + warning | `_currentUserMock.Setup(c => c.UserId).Returns(null)` → `Verify(addAsync, r => r.UsuarioId == Guid.Empty)` |
| Unit (EliminarDepartamento) | Audit post-delete exitoso | Mock `IAuditoriaRepository.AddAsync` llamado exactamente una vez |
| Unit (EliminarDepartamento) | No audit en excepción | Verify `AddAsync` NEVER |
| Build | Migraciones consolidadas | `dotnet build` sin warnings EF |
| Migrations check | Single canonical directory | `dotnet ef migrations list` desde directorio `api/` |

## Migration / Rollout

No requiere migración de datos. Rollback: revertir el PR completo — cambios atómicos sin datos en riesgo.

## Open Questions

Ninguna.
