# Propuesta: Admin Readiness — Remediación

## Problema

Tres bloqueadores impiden considerar el módulo admin como production-ready:

1. **Guid.Empty como actor**: ~11 handlers admin escriben auditoría con `Guid.Empty` en vez del ID del admin autenticado.
2. **EliminarDepartamento sin audit**: El handler no inyecta `IAuditoriaRepository` ni registra la acción.
3. **Migrations en dos directorios**: `Data/Migrations/` y `Migrations/` compiten como fuente de verdad. Sin `MigrationsAssembly` configurado, EF Core elige por convención — riesgo de split-brain.

## Por qué ahora

Auditoría reciente expuso estos vacíos. Sin esta remediación el módulo admin no puede promoverse a producción. Los cambios son mecánicos, de bajo riesgo y desbloquean el release.

## Metas / No Metas

| Metas | No Metas |
|-------|----------|
| Reemplazar `Guid.Empty` por `ICurrentUser.UserId` en handlers admin | Nuevos endpoints admin |
| Agregar auditoría a `EliminarDepartamento` | RBAC, UI, rediseño de auditoría |
| Consolidar migrations en un solo directorio | Cambios cross-module |

## Capacidades

**Nuevas**: Ninguna — cambio puramente correctivo.

**Modificadas**:
- `admin-auditoria`: Especificar que `UsuarioId` proviene de `ICurrentUser`, no `Guid.Empty`
- `admin-departamentos`: Agregar escenario de auditoría para `EliminarDepartamento`

## Enfoque técnico

1. **ICurrentUser**: Inyectar interfaz en los 11 handlers. Reemplazar `Guid.Empty` con `_currentUser.UserId ?? Guid.Empty` (fallback para contexto sin HTTP con log warning).
2. **Audit EliminarDepartamento**: Inyectar `IAuditoriaRepository`, llamar `AddAsync` post-delete. Actualizar tests con mock de auditoría.
3. **Migrations**: Mover `Data/Migrations/*` a `Migrations/`. Configurar `MigrationsAssembly` en `DependencyInjection.cs`. Remover TODO en `DocFlowDbContext.cs`.

## Áreas afectadas

| Área | Cambio |
|------|--------|
| `Application/Admin/Usuarios/Commands/*/Handler.cs` (5) | Agregar ICurrentUser |
| `Application/Admin/Departamentos/Commands/*/Handler.cs` (4) | Agregar ICurrentUser |
| `Application/Admin/Departamentos/Commands/EliminarDepartamento/Handler.cs` | +IAuditoriaRepository |
| `Application/Admin/Configuracion/Commands/UpsertConfiguracion/Handler.cs` | Agregar ICurrentUser |
| `Application/Admin/Integraciones/Commands/ActualizarIntegracion/Handler.cs` | Agregar ICurrentUser |
| Tests correspondientes (12+) | Nuevos mocks + asserts |
| `Infrastructure/Data/Migrations/` | Mover a `Infrastructure/Migrations/` |
| `Infrastructure/DependencyInjection.cs` | +MigrationsAssembly |
| `Infrastructure/Data/DocFlowDbContext.cs` | Remover TODO |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| `UserId` null fuera de contexto HTTP | Baja | Fallback Guid.Empty + log warning |
| Snapshot inválido post-consolidación | Baja | `dotnet ef migrations list` + build check |
| Tests no verifican userId real | Media | Actualizar asserts con mock de ICurrentUser |

## Rollback

Revertir el PR. Cambios atómicos sin migraciones BD nuevas ni datos en riesgo.

## Dependencias

Ninguna.

## Criterios de éxito

- [ ] Cero handlers admin con `Guid.Empty` como UsuarioId de auditoría
- [ ] `EliminarDepartamento` persiste `RegistroAuditoria` post-delete
- [ ] Un solo directorio `Migrations/` con snapshot válido
- [ ] Todos los tests existentes pasan (incluyendo nuevos mocks)
