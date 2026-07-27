# Design: admin-roles-completion

## Technical Approach

Extender el módulo `admin/roles` para lograr paridad CRUD con `admin/departamentos`:
DELETE endpoint, auditoría en mutaciones, y página frontend. Se replica el patrón
exacto de `Departamento` → `Usuario` (FK + navigation + validación en handler).

## Architecture Decisions

### Decision: Relación Rol → Usuario

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| FK `RolId` nullable en `Usuario` + `ICollection<Usuario>` en `Rol` | Duplica concepto vs `RolUsuario` enum, pero calza con patrón `Departamento` | ✅ Elegido |
| Join table `UsuarioRoles` | Más puro pero over-engineering para este slice | ❌ |
| No agregar relación | No cumple spec (validar usuarios asignados) | ❌ |

**Rationale**: La spec exige rechazar DELETE cuando hay usuarios asignados. El patrón
`Departamento.Usuarios` es idéntico (`DepartamentoId` FK + `ICollection<Usuario>`).
`RolUsuario` enum se mantiene para auth legacy; `RolId` es la relación gestionada
por el admin. Futuro RBAC puede unificar.

### Decision: EsSistema como flag en Rol

| Opción | Tradeoff | Decisión |
|--------|----------|----------|
| `bool EsSistema` en entity | Sencillo, seed data marca roles protegidos | ✅ Elegido |
| Convención por nombre | Frágil, no escalable | ❌ |

**Rationale**: La spec requiere rechazar DELETE en roles del sistema. Seed data
marcará `Administrador` como `EsSistema=true`. El handler verifica el flag antes
de eliminar.

### Decision: Auditoría consistente con departamentos

**Choice**: Mismo wiring — `IAuditoriaRepository` + `ICurrentUser` inyectados en
handlers CrearRol, ActualizarRol, EliminarRol.

**Rationale**: Los handlers actuales de CrearRol y ActualizarRol NO tienen auditoría.
La spec exige audit trail en las 3 mutaciones usando tipo "RolCreado",
"RolActualizado", "RolEliminado". El patrón `EliminarDepartamentoCommandHandler`
es el reference exacto.

### Decision: Una sola slice

**Choice**: Todo en un cambio — backend (DELETE + auditoría), frontend (página + API client).

**Rationale**: Scope acotado (~20 archivos). Separar frontend de backend dejaría
estados incompletos. La página no funciona sin el DELETE endpoint, y el DELETE
no es útil sin la página.

## Data Flow

### DELETE /api/admin/roles/{id}

```
RolesController.Delete(id)
  └─→ EliminarRolCommand → EliminarRolCommandHandler
       ├─ GetByIdWithUsuariosAsync(id) → 404 si no existe
       ├─ Validar: rol.EsSistema? → 409 "No se puede eliminar un rol del sistema"
       ├─ Validar: rol.Usuarios.Count > 0? → 409 "Tiene N usuarios asignados"
       ├─ RolRepository.DeleteAsync(rol)
       └─ AuditoriaRepository.AddAsync(RolEliminado)
```

### Auditoría en CrearRol / ActualizarRol (modificación)

```
Handler existente
  └─ (after DB write)
       └─ AuditoriaRepository.AddAsync(RolCreado | RolActualizado)
            con tipo: "RolCreado" / "RolActualizado", entidad: "Rol"
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `Domain/Entities/Rol.cs` | Modify | + `EsSistema`, + `ICollection<Usuario> Usuarios` |
| `Domain/Entities/Usuario.cs` | Modify | + `Guid? RolId`, + `Rol? Rol` navigation |
| `Domain/Interfaces/IRolRepository.cs` | Modify | + `DeleteAsync(Rol)`, + `GetByIdWithUsuariosAsync(Guid)` |
| `Infrastructure/Repositories/RolRepository.cs` | Modify | Implementar nuevos métodos con `.Include(r => r.Usuarios)` |
| `Infrastructure/Data/Configurations/RolConfiguration.cs` | Modify | + columna `es_sistema`, + `HasMany(r => r.Usuarios)` |
| `Infrastructure/Data/Configurations/UsuarioConfiguration.cs` | Modify | + FK `rol_id` → `roles` |
| `Application/Admin/Roles/Commands/EliminarRol/EliminarRolCommand.cs` | Create | `record EliminarRolCommand(Guid Id) : IRequest` |
| `Application/Admin/Roles/Commands/EliminarRol/EliminarRolCommandValidator.cs` | Create | RuleFor Id.NotEmpty |
| `Application/Admin/Roles/Commands/EliminarRol/EliminarRolCommandHandler.cs` | Create | Validación EsSistema + Usuarios + delete + auditoría |
| `Application/Admin/Roles/Commands/CrearRol/CrearRolCommand.cs` | Modify | Handler: + `IAuditoriaRepository`, + `ICurrentUser`, write audit |
| `Application/Admin/Roles/Commands/ActualizarRol/ActualizarRolCommand.cs` | Modify | Handler: + `IAuditoriaRepository`, + `ICurrentUser`, write audit |
| `Application/Admin/Roles/DTOs/RolDto.cs` | Modify | + `bool EsSistema` |
| `Application/Admin/Roles/Queries/ListRoles/ListRolesQuery.cs` | Modify | Mapear `EsSistema` en el DTO |
| `Api/Controllers/RolesController.cs` | Modify | + `DELETE /{id:guid}` con try/catch (404, 409) |
| `ui/src/lib/api/admin/adminRolesApi.ts` | Create | list, create, update, delete functions |
| `ui/src/pages/admin/AdminRolesPage.tsx` | Create | DataGrid + modal crear/editar + confirmación delete |
| `ui/src/pages/admin/AdminRolesPage.test.tsx` | Create | Smoke + escenarios clave |
| `ui/src/components/templates/AdminLayout.tsx` | Modify | + nav item "Roles" |
| `ui/src/routes/index.tsx` | Modify | + lazy import + ruta `/admin/roles` |
| `Application.Tests/Admin/Roles/Commands/EliminarRolCommandHandlerTests.cs` | Create | 4 tests: success, sistema, assigned, not found |
| `Application.Tests/Admin/Roles/Commands/EliminarRolCommandValidatorTests.cs` | Create | EmptyId fails |
| `Api.Tests/Controllers/RolesControllerTests.cs` | Modify | + delete tests |
| `Application.Tests/Admin/Roles/Commands/CrearRolCommandHandlerTests.cs` | Modify | Actualizar constructor + assert audit write |
| `Application.Tests/Admin/Roles/Commands/ActualizarRolCommandHandlerTests.cs` | Modify | Actualizar constructor + assert audit write |

## Interfaces / Contracts

### IRolRepository (cambios)

```csharp
public interface IRolRepository
{
    // existing:
    Task<IReadOnlyList<Rol>> GetAllAsync();
    Task<Rol?> GetByIdAsync(Guid id);
    Task<Rol?> GetByNombreAsync(string nombre);
    Task CreateAsync(Rol rol);
    Task UpdateAsync(Rol rol);
    Task<bool> ExistsByNombreAsync(string nombre);

    // new:
    Task<Rol?> GetByIdWithUsuariosAsync(Guid id);  // .Include(r => r.Usuarios)
    Task DeleteAsync(Rol rol);
}
```

### Reglas de validación DELETE

| Condición | HTTP | Mensaje |
|-----------|------|---------|
| Rol no existe | 404 | `"Rol {id} no encontrado."` |
| `EsSistema == true` | 409 | `"No se puede eliminar un rol del sistema."` |
| `Usuarios.Count > 0` | 409 | `"No se puede eliminar un rol con {N} usuarios asignados."` |
| Éxito | 204 | — |

### RegistroAuditoria — tipos de acción

| Mutación | Acción |
|----------|--------|
| POST /roles | `"RolCreado"` |
| PUT /roles/{id} | `"RolActualizado"` |
| DELETE /roles/{id} | `"RolEliminado"` |

Todos con Entidad=`"Rol"`, EntidadId=`rol.Id.ToString()`.

### API Client (frontend)

```typescript
export interface RolDto {
  id: string;
  nombre: string;
  descripcion: string | null;
  esSistema: boolean;
}

export interface CrearRolData { nombre: string; descripcion?: string; }
export interface ActualizarRolData { nombre: string; descripcion?: string; }

export async function getRoles(): Promise<RolDto[]> { ... }       // GET /admin/roles
export async function crearRol(body: CrearRolData): Promise<RolDto> { ... }   // POST /admin/roles
export async function actualizarRol(id: string, body: ActualizarRolData): Promise<RolDto> { ... }  // PUT /admin/roles/{id}
export async function eliminarRol(id: string): Promise<void> { ... }  // DELETE /admin/roles/{id}
```

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit — Handler | Eliminar rol exitoso | Mock `GetByIdWithUsuariosAsync` → rol sin usuarios, verificar `DeleteAsync` + `AddAsync` audit |
| Unit — Handler | Rechazar rol sistema | Mock rol con `EsSistema=true`, verificar `InvalidOperationException` |
| Unit — Handler | Rechazar rol con usuarios | Mock rol con 3 usuarios, verificar excepción con mensaje "3 usuarios" |
| Unit — Handler | Rol no encontrado | Mock `GetByIdWithUsuariosAsync` → null, verificar `KeyNotFoundException` |
| Unit — Validator | EmptyId | Validator falla con Id vacío |
| Unit — Handler | CrearRol con auditoría | Verificar que `IAuditoriaRepository.AddAsync` se llama con acción "RolCreado" |
| Unit — Handler | ActualizarRol con auditoría | Verificar que `IAuditoriaRepository.AddAsync` se llama con acción "RolActualizado" |
| Integration — Controller | DELETE 204 | WebApplicationFactory, seed rol sin usuarios, DELETE → 204 |
| Integration — Controller | DELETE 409 sistema | DELETE rol sistema → 409 |
| Integration — Controller | DELETE 404 | DELETE id inexistente → 404 |
| Frontend | Page renders | Render AdminRolesPage, verificar título "Roles" |
| Frontend | Create modal | Click "Nuevo Rol", llenar form, submit, verificar mutation |
| Frontend | Delete disabled for sistema | Verificar button disabled + tooltip en fila con esSistema=true |
| Frontend | Delete confirmation | Click delete, confirm, verificar mutation |
| Frontend | Server error inline | Mock 409, verificar mensaje debajo del campo nombre |
| Frontend | Nav link | Render AdminLayout, verificar link "Roles" → `/admin/roles` |

## Migration / Rollout

No migration required. Seed data existente de roles (si hay) se debe actualizar con
`EsSistema=true` para roles protegidos. La FK `RolId` en `Usuario` es nullable →
compatible con datos existentes.

Rollback:
- Controller: revertir acción DELETE y cambios en endpoints existentes
- Commands: eliminar `EliminarRolCommand`, revertir inyecciones en CrearRol/ActualizarRol
- Domain: revertir cambios en `Rol` y `Usuario`
- Frontend: revertir ruta, nav link, API client y página

## Open Questions

- [ ] Seed data: ¿roles existentes en DB? Si hay, definir cuáles llevan `EsSistema=true`.
