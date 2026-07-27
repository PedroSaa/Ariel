## Exploration: admin-readiness-remediation

### Current State

El módulo de administración tiene 6 controllers REST y ~30 handlers CQRS. Durante una auditoría reciente se identificaron 3 bloqueadores que impiden considerar el módulo como "production-ready".

### Findings Per Blocker

#### Bloqueador 1 — EF Migrations
**FALSO POSITIVO PARCIAL**: Las 4 entidades admin ya existen en `InitialCreate` (20260515055258):
- `configuraciones_sistema` (ConfiguracionSistema)
- `configuraciones_integracion` (ConfiguracionIntegracion)
- `registros_auditoria` (RegistroAuditoria)
- `respaldos` (Respaldo)

**PROBLEMA REAL**: Hay DOS directorios de migrations activos:
- `DocFlow.Infrastructure/Migrations/` → InitialCreate, AddSecurityAuthFields, ModelSnapshot
- `DocFlow.Infrastructure/Data/Migrations/` → AddRolEntity, AddCatalogEntities

No hay `MigrationsAssembly` ni `MigrationsDirectory` configurado en `DependencyInjection.cs`. 
EF Core usa defaults de convención. El snapshot del modelo (~2970 líneas) incluye todas las 
entidades y está en el directorio raíz `Migrations/`. Las migrations nuevas se crearían en 
`Data/Migrations/` o `Migrations/` según cómo se invoque la CLI, lo cual es un riesgo de 
mantención.

El TODO en `DocFlowDbContext.cs` línea 12 (`// TODO: add EF migration after build`) es un 
remanente — las tablas ya existen.

#### Bloqueador 2 — Guid.Empty en ~11 handlers

**CONFIRMADO — 11 handlers exactos**:

Usuarios (5):
- `CrearUsuarioCommandHandler.cs` — Guid.Empty con comentario "System action"
- `ActualizarUsuarioCommandHandler.cs`
- `ActivarUsuarioCommandHandler.cs`
- `DesactivarUsuarioCommandHandler.cs`
- `ResetPasswordUsuarioCommandHandler.cs`

Departamentos (4):
- `CrearDepartamentoCommandHandler.cs`
- `ActualizarDepartamentoCommandHandler.cs`
- `ActivarDepartamentoCommandHandler.cs`
- `DesactivarDepartamentoCommandHandler.cs`

Configuración (1):
- `UpsertConfiguracionCommandHandler.cs`

Integraciones (1):
- `ActualizarIntegracionCommandHandler.cs`

`ICurrentUser` ya existe en `Application/Common/Interfaces/` y está registrado en DI, 
pero NINGÚN handler admin lo inyecta. Los handlers auth (Login, Logout, MFA, Profile) 
SÍ lo usan correctamente.

#### Bloqueador 3 — EliminarDepartamento sin auditoría

**CONFIRMADO**: `EliminarDepartamentoCommandHandler` solo inyecta `IDepartamentoRepository`. 
No escribe ningún registro de auditoría después de eliminar. Tests existentes no verifican 
audit (no tienen mock de `IAuditoriaRepository`).

### Affected Areas

- `api/DocFlow.Application/Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Usuarios/Commands/ActualizarUsuario/ActualizarUsuarioCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Usuarios/Commands/ActivarUsuario/ActivarUsuarioCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Usuarios/Commands/DesactivarUsuario/DesactivarUsuarioCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Usuarios/Commands/ResetPasswordUsuario/ResetPasswordUsuarioCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Departamentos/Commands/CrearDepartamento/CrearDepartamentoCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Departamentos/Commands/ActualizarDepartamento/ActualizarDepartamentoCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Departamentos/Commands/ActivarDepartamento/ActivarDepartamentoCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Departamentos/Commands/DesactivarDepartamento/DesactivarDepartamentoCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Departamentos/Commands/EliminarDepartamento/EliminarDepartamentoCommand.cs` — sin audit
- `api/DocFlow.Application/Admin/Configuracion/Commands/UpsertConfiguracion/UpsertConfiguracionCommand.cs` — Guid.Empty
- `api/DocFlow.Application/Admin/Integraciones/Commands/ActualizarIntegracion/ActualizarIntegracionCommand.cs` — Guid.Empty
- `api/DocFlow.Application.Tests/Admin/Departamentos/Commands/EliminarDepartamento/*` — tests sin audit
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — TODO migration remanente
- `api/DocFlow.Infrastructure/DependencyInjection.cs` — sin MigrationsAssembly
- `api/DocFlow.Infrastructure/Data/Migrations/` — segundo directorio de migrations
- `api/DocFlow.Infrastructure/Migrations/` — directorio original de migrations

### Approaches

1. **Single change consolidado** — Arreglar los 3 bloqueadores en una sola unidad de trabajo:
   - Pros: Entrega atómica, reviewers ven el patrón completo una vez, un solo PR
   - Cons: ~12 handler files modificados + tests + migration cleanup (~300-400 líneas)
   - Effort: Medium (el patrón es idéntico en todos los handlers)

2. **Tres cambios separados** — Un cambio por bloqueador:
   - Pros: Cada cambio es pequeño y focalizado, fácil de revisar
   - Cons: 3 PRs, 3 ciclos SDD, overhead por cambio separado
   - Effort: Low per change, pero High en overhead total

3. **Dos cambios: (2+3) en uno + migration aparte**:
   - Pros: Separa la preocupación técnica (migrations) de la corrección funcional (audit actor)
   - Cons: Sigue requiriendo 2 ciclos SDD
   - Effort: Medium

### Recommendation

**Enfoque 1 — Single change consolidado** por estas razones:
- El patrón de fix es idéntico en todos los handlers (inyectar `ICurrentUser`, reemplazar `Guid.Empty`)
- `EliminarDepartamento` sigue exactamente el mismo patrón
- Consolidación de migrations es trivial (mover/limpiar archivos)
- El PR resultante no debería exceder ~400 líneas (budget de review)
- Es más fácil verificar "todos los handlers admin escriben audit correctamente" como una unidad

### Risks

- **Bajo**: `ICurrentUser.UserId` es `Guid?`. Si el handler se ejecuta sin contexto HTTP 
  (e.g., background job), fallaría silenciosamente con null. Solución: usar 
  `_currentUser.UserId ?? Guid.Empty` como fallback o lanzar `UnauthorizedAccessException`.
- **Bajo**: Consolidar migrations requiere verificar que el snapshot del modelo sea correcto 
  y las Designer files coincidan. Ejecutar `dotnet ef migrations list` para confirmar estado.
- **Medio**: Tests existentes de handlers no verifican que el `UsuarioId` del audit NO sea 
  `Guid.Empty`. Hay que actualizar tests para verificar el valor correcto.
- **Bajo**: EliminarDepartamentoHandler requiere agregar mock de `IAuditoriaRepository` en 
  tests existentes.

### Minimal Work for "Ready"

1. ✅ 12 handlers escriben audit con `UserId` real del admin autenticado
2. ✅ Migrations folder consolidado (un solo directorio, snapshot válido)
3. ✅ TODO comment removido del DbContext
4. ✅ Tests actualizados para verificar audit actor ID

### Ready for Proposal

**Sí.** El alcance está claro, los riesgos son bajos, y la implementación es mecánica.

**Suggested change name**: `admin-readiness-remediation`

**Next phase**: sdd-propose

---

## Executive Summary

Los 3 bloqueadores identificados son reales pero el alcance es acotado y de riesgo bajo:

1. **Migrations**: No están "missing" como se pensaba — existen desde la `InitialCreate`. 
   El problema real es que hay 2 carpetas de migrations (`Migrations/` y `Data/Migrations/`) 
   sin configuración explícita, creando un split-brain que puede causar problemas al generar 
   migrations futuras. La solución es consolidar en una sola carpeta y limpiar el TODO remanente.

2. **Guid.Empty en audit**: 11 handlers confirmados que usan `Guid.Empty` en vez del ID del 
   admin autenticado. La interfaz `ICurrentUser` ya existe y está en DI — solo falta inyectarla 
   y usarla. El patrón es idéntico en los 11 casos.

3. **EliminarDepartamento sin audit**: El handler no inyecta `IAuditoriaRepository` ni escribe 
   auditoría. Se soluciona con el mismo patrón de los otros 11 handlers.

## Recommended Change Scope

**Un solo cambio consolidado** que aborde los 3 bloqueadores:

- **Application layer**: Modificar 12 handlers para inyectar `ICurrentUser` y usar 
  `_currentUser.UserId` en vez de `Guid.Empty`
- **Application layer**: Agregar `IAuditoriaRepository` + audit write a 
  `EliminarDepartamentoCommandHandler`
- **Application Tests**: Agregar mock de `IAuditoriaRepository` y verificar `UsuarioId` 
  correcto en los tests existentes
- **Infrastructure**: Remover el directorio `Data/Migrations/`, consolidar en 
  `Migrations/`, verificar que el snapshot del modelo sea correcto
- **Infrastructure**: Remover el TODO comment del DbContext

## In-Scope vs Out-of-Scope

| En alcance | Fuera de alcance |
|---|---|
| 12 handlers: inyectar ICurrentUser, reemplazar Guid.Empty | Agregar nuevos endpoints admin |
| EliminarDepartamento: agregar auditoría | Refactorizar la entidad RegistroAuditoria |
| Tests: actualizar para verificar audit actor | Agregar nuevos campos a tablas audit |
| Migrations: consolidar carpeta única | Agregar índices o constraints nuevos |
| Remover TODO comment | Migrar a SQL Server |
| | Agregar documentación Swagger faltante |
| | Feature flags para admin endpoints |
| | Authorization adicional a endpoints admin |

## Key Files / Risks

**Archivos clave** (los 12 handlers + migrations + tests):
- `**/Admin/**/Commands/**/*Command.cs` — 12 handlers (11 con Guid.Empty + 1 sin audit)
- `**/Tests/Admin/**/*HandlerTests.cs` — ~6 test files
- `DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — TODO cleanup
- `DocFlow.Infrastructure/DependencyInjection.cs` — potencial MigrationsAssembly
- `DocFlow.Infrastructure/Migrations/` y `Data/Migrations/` — consolidación

**Riesgo principal**: `ICurrentUser.UserId` es `Guid?` y puede ser null si el handler se 
ejecuta fuera de contexto HTTP. Decidir si usar fallback a `Guid.Empty` o lanzar excepción.

**Riesgo migrations**: Verificar que el modelo snapshot sea coherente con todas las 
entidades antes de consolidar.

## Suggested Change Name

`admin-readiness-remediation`

## Recommended Next Phase

**sdd-propose** — para formalizar alcance, definir approach técnico exacto (incluyendo 
la decisión de null safety para `ICurrentUser.UserId`), y plan de rollback.
