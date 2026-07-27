# Exploración: connect-rbac-source-of-truth

## Estado Actual

El sistema de autorización de DocFlow Infinity vive en un **híbrido roto**: la infraestructura dinámica (`Rol` + `Permiso` + `RolPermiso` + `[HasPermission]`) está 100% implementada y desplegada, pero el sistema real sigue gobernado exclusivamente por el enum `RolUsuario` + `[Authorize(Roles = "...")]`.

El cambio archivado `redesign-rbac-permissions` construyó **toda la autopista pero nunca conectó los accesos**.

---

## 1. Qué resolvió `redesign-rbac-permissions` (ya está funcionando)

### Backend — Infraestructura completa ✅
| Componente | Archivo | Estado |
|---|---|---|
| Entidad `Permiso` | `Domain/Entities/Permiso.cs` | Creada |
| Entidad `RolPermiso` (N:N) | `Domain/Entities/RolPermiso.cs` | Creada |
| `Rol.RolPermisos` collection | `Domain/Entities/Rol.cs` | Agregada |
| `Usuario.RolId` FK + `Usuario.RolEntity` nav | `Domain/Entities/Usuario.cs` | Existe |
| EF Configs + Migration | `Infrastructure/Data/Configurations/`, Migration `InitialCreate` | Creados |
| Seed de ~29 permisos con GUIDs determinísticos | `Infrastructure/Data/DataSeeder.cs` (líneas 91-127) | ✅ |
| `PermissionRequirement` | `Application/Common/Authorization/PermissionRequirement.cs` | ✅ |
| `HasPermissionAttribute` | `Application/Common/Authorization/HasPermissionAttribute.cs` | ✅ |
| `PermissionAuthorizationHandler` | `Application/Common/Authorization/PermissionAuthorizationHandler.cs` | ✅ |
| `PermissionPolicyProvider` | `Application/Common/Authorization/PermissionPolicyProvider.cs` | ✅ |
| `IPermissionService` | `Application/Common/Interfaces/IPermissionService.cs` | ✅ |
| `PermissionService` (scoped cache) | `Infrastructure/Services/PermissionService.cs` | ✅ |
| `PermisosController` (GET /api/admin/permisos) | `Api/Controllers/PermisosController.cs` | ✅ |
| Roles endpoints extendidos (GET\|PUT /{id}/permisos) | `Api/Controllers/RolesController.cs` | ✅ |
| `AsignarPermisosRolCommand` | `Application/Admin/Permisos/Commands/` | ✅ |
| `ListPermisosQuery` | `Application/Admin/Permisos/Queries/` | ✅ |
| Registro de policies en Program.cs | `Api/Program.cs` (líneas 58-60) | ✅ |

### Frontend — UI y guards ✅
| Componente | Archivo | Estado |
|---|---|---|
| `User.permisos: string[]` | `ui/src/types/auth.ts` | ✅ |
| `normalizePermisos()` bridge function | `ui/src/types/auth.ts` | ✅ |
| `useHasPermission()` hook | `ui/src/hooks/usePermissions.ts` | ✅ |
| `ProtectedRoute` con `requiredPermissions` | `ui/src/components/templates/ProtectedRoute.tsx` | ✅ |
| `AdminLayout` con filtro por permisos | `ui/src/components/templates/AdminLayout.tsx` | ✅ |
| `AppLayout` nav con permisos | `ui/src/components/templates/AppLayout.tsx` | ✅ |
| AdminRolesPage con panel de checkboxes | `ui/src/pages/admin/AdminRolesPage.tsx` | ✅ |
| `adminPermisosApi` + `adminRolesApi` | `ui/src/lib/api/admin/` | ✅ |
| Routes con permisos por sección admin | `ui/src/routes/index.tsx` | ✅ |
| `ADMIN_NAV_ITEMS` con permission strings | `ui/src/types/auth.ts` | ✅ |

---

## 2. Qué permanece desconectado HOY (10 gaps)

### 🔴 Gap 1: AuthUserMapper NUNCA recibe permisos de BD
**Archivo**: `Application/Auth/DTOs/AuthUserMapper.cs`
- El método `ToDto()` acepta `IReadOnlyList<Permiso>? dbPermisos = null` pero **nunca se invoca con datos reales**.
- `LoginCommandHandler` llama: `AuthUserMapper.ToDto(usuario, lockoutMaxAttempts: ...)` — sin dbPermisos.
- `GetCurrentUserQueryHandler` llama: `AuthUserMapper.ToDto(usuario)` — sin dbPermisos.
- **Resultado**: Login, `/me`, `/profile` SIEMPRE retornan `PermisosDto` desde el switch del enum, NO desde la BD.

### 🔴 Gap 2: UsuarioRepository no incluye RolEntity
**Archivo**: `Infrastructure/Repositories/UsuarioRepository.cs`
- Todos los queries hacen `.Include(u => u.Departamento)` pero **ninguno hace `.Include(u => u.RolEntity)`**.
- Incluso si `RolId` estuviera seteado, `usuario.RolEntity` sería `null` porque EF no lo carga.

### 🔴 Gap 3: DataSeeder crea usuarios SIN RolId
**Archivo**: `Infrastructure/Data/DataSeeder.cs` (líneas 139-168)
- `Usuario.Crear(..., rolId: null)` para los 5 usuarios seed.
- **No existe seed de entidades `Rol`** — la tabla `roles` queda vacía.

### 🔴 Gap 4: DataSeeder NO crea roles base
**Archivo**: `Infrastructure/Data/DataSeeder.cs`
- El seed tiene 29 permisos en `CatalogoPermisos` pero **0 registros en `Roles`**.
- No existe seed que cree los 8 roles del enum `RolUsuario` con sus permisos por defecto.

### 🔴 Gap 5: CrearUsuarioCommand ignora RolId
**Archivo**: `Application/Admin/Usuarios/Commands/CrearUsuario/CrearUsuarioCommand.cs`
- `CrearUsuarioCommand` no acepta `RolId`, solo `RolUsuario Rol` (enum).
- El handler llama `Usuario.Crear(...)` sin pasar `rolId`.

### 🔴 Gap 6: ActualizarUsuarioCommand ignora RolId
**Archivo**: `Application/Admin/Usuarios/Commands/ActualizarUsuario/ActualizarUsuarioCommand.cs`
- `ActualizarUsuarioCommand` no acepta `RolId`.
- `Usuario.Actualizar()` SÍ acepta `rolId` (parámetro opcional), pero el comando nunca lo envía.

### 🔴 Gap 7: UsuarioAdminDto no expone RolId
**Archivo**: `Application/Admin/Usuarios/DTOs/UsuarioAdminDto.cs`
- El DTO tiene `string Rol` (del enum) pero no `Guid? RolId`.
- Frontend admin no puede mostrar/editar el RolId.

### 🔴 Gap 8: JWT no incluye claims de permisos
**Archivo**: `Infrastructure/Auth/JwtProvider.cs` (líneas 97-104)
- Claims actuales: `NameIdentifier`, `Email`, `Role` (enum), `nombre`, `mfa_completed`.
- **No hay claims de permisos**. Frontend no puede leer permisos del JWT.

### 🔴 Gap 9: Ningún controller usa [HasPermission]
**Búsqueda**: 0 resultados en `Api/Controllers/` para `[HasPermission`.
- Todos los controllers admin usan `[Authorize(Roles = "Administrador")]`.
- Ningún controller en ningún módulo usa `[HasPermission("...")]`.
- RRHH controller usa `[Authorize(Roles = "RRHH,Jefatura,Administrador")]`.

### 🔴 Gap 10: PermissionService falla para todos los usuarios seed
**Archivo**: `Infrastructure/Services/PermissionService.cs`
- `UserHasPermissionAsync()` retorna `false` si `usuario.RolId is null`.
- Todos los usuarios seed tienen `RolId = null` → PermissionService bloquea a todos.
- Activar `[HasPermission]` en cualquier controller causaría 403 para TODOS los usuarios.

---

## 3. Cambio mínimo viable que crea el puente

### Propuesta: 3 slices en cadena

### Slice 1: Seed + Asignación de RolId (el puente mínimo)
**Objetivo**: Que los usuarios tengan `RolId` apuntando a roles reales con permisos asignados.

**Tareas**:
1. Agregar seed de 8 entidades `Rol` en `DataSeeder` (correspondientes a `RolUsuario` enum)
2. Agregar seed de `RolPermiso` para cada rol (replicando la matriz actual de `PermisosDto`)
3. Modificar `DataSeeder` para crear usuarios con `RolId` correcto
4. Agregar `IRolRepository.GetByNameAsync()` para resolución RolUsuario → RolId
5. Modificar `CrearUsuarioCommand` para auto-asignar `RolId` basado en `Rol` enum
6. Modificar `ActualizarUsuarioCommand` para auto-asignar `RolId` basado en `Rol` enum
7. Modificar `UsuarioAdminDto` para incluir `RolId`
8. Agregar `.Include(u => u.RolEntity).ThenInclude(r => r.RolPermisos)` en usuario queries

**Riesgo**: Bajo — solo afecta seed y creación de usuarios. No cambia auth existente.

### Slice 2: AuthUserMapper + Permisos reales en auth flow
**Objetivo**: Que login, `/me` y `/profile` retornen permisos reales desde BD.

**Tareas**:
1. Modificar `UsuarioRepository.GetByIdAsync()` y `GetByEmailAsync()` para incluir `RolEntity → RolPermisos → Permiso`
2. Modificar `LoginCommandHandler` para pasar `dbPermisos` a `AuthUserMapper.ToDto()`
3. Modificar `GetCurrentUserQueryHandler` para pasar `dbPermisos` a `AuthUserMapper.ToDto()`
4. (Opcional) Agregar claims de permisos al JWT para optimización futura
5. Verificar que `normalizePermisos` en frontend recibe string[] y funciona correctamente

**Riesgo**: Medio — login y perfil cambian su response. Frontend debe soportar ambos formatos. Ya existe `normalizePermisos` como bridge.

### Slice 3: [HasPermission] en un controller piloto
**Objetivo**: Activar `[HasPermission]` en 1-2 controllers admin como prueba.

**Tareas**:
1. Agregar `[HasPermission("admin.usuarios.ver")]` a `AdminUsuariosController`
2. Agregar `[HasPermission("admin.roles.ver")]` a `RolesController`
3. Mantener `[Authorize(Roles = "Administrador")]` como respaldo
4. Verificar que usuarios con permisos correctos pueden acceder
5. Verificar que usuarios SIN permisos específicos reciben 403

**Riesgo**: Alto — si Slice 1 no está completo, todos reciben 403. Dependencia total de Slice 1.

---

## 4. Orden natural de slices

```
Slice 1: Seed + RolId assignment
  ├── Seed roles + permisos por defecto
  ├── Seed usuarios con RolId
  ├── CrearUsuario + ActualizarUsuario auto-asignan RolId
  └── UsuarioAdminDto expone RolId
  │
  ▼ (base necesaria)
Slice 2: AuthUserMapper + permisos reales en auth
  ├── UsuarioRepository incluye RolEntity+Permisos
  ├── Login + /me + /profile retornan permisos de BD
  └── JWT con claims de permisos (opcional)
  │
  ▼ (base necesaria)
Slice 3: [HasPermission] en controllers piloto
  └── AdminUsuariosController + RolesController
```

**No hay dependencia circular**: Slice 1 → Slice 2 → Slice 3. Cada uno se puede verificar independientemente.

---

## 5. Riesgos principales de migración

| Riesgo | Prob. | Impacto | Mitigación |
|--------|-------|---------|------------|
| Seed de roles duplica o conflictúa con datos existentes | Media | Alto | Usar UPSERT por nombre o GUID determinístico |
| Usuarios existentes sin RolId post-migración | Alta | Alto | Script de migración one-time: `UPDATE usuarios SET rol_id = (SELECT id FROM roles WHERE nombre = usuarios.rol)` |
| Frontend no soporta permisos reales (formato string[]) | Baja | Alto | Ya existe `normalizePermisos` que acepta ambos formatos. Verificar en tests. |
| `normalizePermisos` convierte `PermisosDto` booleano a permisos incorrectos | Media | Medio | Auditoría cruzada entre matriz enum y seed de RolPermiso |
| User cachea permisos viejos del localStorage | Media | Bajo | Forzar logout en todos los usuarios post-migración |
| `[HasPermission]` en controller causa 403 masivos | Alta | Crítico | NO activar hasta validar Slice 1 en producción. Empezar con 1 controller solo. |

---

## Conclusión

El cambio `redesign-rbac-permissions` construyó la infraestructura correcta pero **nadie conectó el puente**. Es un caso clásico de "la autopista está lista pero no hay accesos". El esfuerzo de `connect-rbac-source-of-truth` es **bajo** en comparación con el valor: aproximadamente 3 slices pequeños que, juntos, habilitan el RBAC dinámico real.

**Ready for proposal**: Sí. Los hallazgos son concretos, los slices están claros y el riesgo es manejable con el approach progresivo.

**Recomendación al orquestador**: Empezar por Slice 1. Sin usuarios con `RolId`, nada funciona. Slice 1 + Slice 2 juntos son ~8-12 tareas pequeñas que pueden ir en un solo cambio encadenado.
