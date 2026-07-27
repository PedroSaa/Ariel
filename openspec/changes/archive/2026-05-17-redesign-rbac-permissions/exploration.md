## Exploración: Rediseño RBAC con Permisos Granulares

### 1. Resumen Ejecutivo

El sistema actual implementa un modelo de autorización plano basado en el enum `RolUsuario` (8 valores fijos) con chequeos `[Authorize(Roles = "...")]` en los controladores. Existe una entidad `Rol` dinámica en BD pero **sin modelo de permisos**. Las especificaciones (specs.md, ui/specs.md, openspec specs) exigen roles con arreglos de permisos, una UI admin para gestionarlos, y semántica de autorización más granular que el modelo actual.

Se requiere un cambio arquitectónico que introduzca un modelo de permisos (`Permiso` entity, relación muchos-a-muchos con `Rol`), un servicio de autorización por permisos (en lugar de solo roles), migración del enum actual y una UI admin de gestión de permisos. El alcance se limita a los módulos **Security + Administration**, dejando explícitamente fuera la migración del resto de módulos.

### 2. Gap Map

| Aspecto | Estado Actual (Código) | Estado Esperado (Specs) | Gap |
|---------|----------------------|------------------------|-----|
| **Modelo de permisos** | `Rol` entity solo tiene Id, Nombre, Descripcion, EsSistema — **sin permisos** | Roles con arreglos de permisos (ui/specs.md#L1506: "Permisos: Checkbox list (mínimo 1)") | ❌ No existe entidad `Permiso` ni relación Rol→Permisos |
| **Autorización granular** | `PermisosDto` es un record hardcodeado en `AuthUserMapper.cs` (líneas 22-33) con mapeo switch de enum a 6 booleanos fijos | Permisos configurables por rol, consultables vía API | ❌ No hay semántica de permisos más allá de roles |
| **Chequeo de autorización** | `[Authorize(Roles = "Administrador")]` en 8+ controladores admin; `[Authorize(Roles = "RRHH,Jefatura,Administrador")]` en RRHH | Permitir chequeos del tipo `[HasPermission("usuarios.escribir")]` o similar | ❌ No existe policy-based authorization con permisos |
| **Rol por usuario** | Un solo `RolUsuario` por usuario (enum en `Usuario.Rol`, más FK `RolId` opcional a `Rol` entity) | Debe soportar múltiples roles o al menos roles con permisos modulares | ⚠️ Parcial — `RolId` FK existe pero no se usa consistentemente |
| **Admin UI roles** | `AdminRolesPage.tsx` existe con CRUD básico: nombre, descripción, crear/editar/eliminar | Debe tener checkboxes de permisos (ui/specs.md#L1527: "Click en rol → abre panel lateral con lista de permisos (checkboxes)") | ❌ Falta gestión de permisos en UI |
| **Admin UI usuarios** | `AdminUsuariosPage.tsx` asigna enum RolUsuario vía select | Debe permitir asignar roles dinámicos con sus permisos | ❌ El select de roles usa el enum, no roles dinámicos |
| **Sidebar / Navegación** | `AppLayout.tsx` chequea `rol === 'Administrador'` para mostrar menú admin; `canAccessRrhh()` usa hardcoded string array | Debe consultar permisos del usuario para mostrar/ocultar secciones | ❌ No hay chequeo de permisos en frontend |
| **ProtectedRoute** | `ProtectedRoute.tsx` filtra por `allowedRoles` (array de strings) | Debe poder filtrar por permiso específico | ❌ No soporta permisos |
| **JWT Claims** | JWT incluye `role` claim (string del enum) | Debe incluir lista de permisos del usuario como claims | ❌ No hay claims de permisos en JWT |
| **Seed data** | Migrations crean usuarios con enum RolUsuario directamente | Debe seedear roles dinámicos con sus permisos | ❌ No hay seed de permisos |
| **PermisoDto** | `PermisosDto` con 6 booleanos fijos: Bandeja, CrearDocumento, Derivar, Firmar, Admin, Reportes | Modelo extensible basado en permisos desde BD | ❌ Modelo cerrado vs abierto |

### 3. Análisis de Arquitectura Actual

**Backend (.NET 9 Clean Architecture):**

```
Usuario.Rol (RolUsuario enum) ──────► [Authorize(Roles = "...")]
       │                                    │
       ▼                                    ▼
Usuario.RolId (FK → Rol entity)     PermisosDto (hardcodeado)
       │
       ▼
Rol entity: Id, Nombre, Descripcion, EsSistema
  └── SIN permisos, SIN relaciones a permisos
```

Flujo actual de autorización:
1. Usuario hace login → JWT generado con `role` claim del enum
2. Cada request valida JWT → ASP.NET Core `[Authorize]` chequea `role` claim contra `Roles = "..."` en el atributo
3. `PermisosDto` se genera EN EL LOGIN desde un switch estático, viaja en response pero NO se usa para autorización — solo informativo

**Frontend (React 19 + TypeScript):**
1. `AuthContext` guarda `User { rol: string }`
2. `ProtectedRoute` chequea `allowedRoles.includes(currentRole)`
3. `AppLayout` decide visibilidad con string comparisons
4. `canAccessRrhh`, `canReviewTeamMarcajes` = helpers hardcodeados

### 4. Alcance Recomendado (Mínimo Rediseño Viable)

#### In Scope — Módulos Security + Administration

**A. Backend — Domain Layer**
- Nueva entidad `Permiso` (Value Object o Entity): `Id, Nombre, Descripcion, Grupo, EsSistema`
- Nueva entidad `RolPermiso` (join table): `RolId, PermisoId`
- Actualizar `Rol` entity para incluir `ICollection<RolPermiso>`
- Actualizar `Usuario` para mantener `RolId` correctamente y soportar consulta de permisos vía rol

**B. Backend — Application Layer**
- Nuevo query `GetPermisosByRolQuery`
- Nuevo command `AsignarPermisosARolCommand`
- Servicio `PermissionAuthorizationService` (o similar) para chequeos programáticos
- Custom `AuthorizationPolicy` / `IAuthorizationRequirement` para ASP.NET Core: `[HasPermission("admin.usuarios.escribir")]`
- Actualizar `AuthUserMapper` para leer permisos desde BD en lugar del switch

**C. Backend — Infrastructure Layer**
- `PermisoConfiguration` (EF config)
- `RolPermisoConfiguration` (EF config con PK compuesta)
- Seed de permisos base en migraciones
- Migration para crear tablas `permisos`, `roles_permisos`
- Actualizar `RolRepository` con métodos de permisos
- Implementar `IPermissionService` con chequeos en BD/cache

**D. Backend — API Layer**
- Endpoints admin de permisos: `GET /api/admin/permisos`, `PUT /api/admin/roles/{id}/permisos`
- Custom `PermissionAuthorizationFilter` o `[HasPermission]` attribute
- JWT incluir claims de permisos (opcional en primera iteración, o usar cache server-side)

**E. Frontend — Auth**
- Actualizar `User` type para incluir `permisos: string[]`
- Actualizar login response DTO para incluir permisos desde backend
- `ProtectedRoute` soportar `requiredPermissions` además de `allowedRoles`
- Helper hook `useHasPermission(permiso: string): boolean`

**F. Frontend — Admin UI**
- `AdminRolesPage`: agregar panel lateral con checkboxes de permisos al editar rol
- `AdminUsuariosPage`: mostrar permisos derivados del rol (readonly en user detail)
- Sidebar: usar permisos para mostrar/ocultar secciones

**G. Migración de Datos**
- Crear seed de permisos base que repliquen la matriz actual
- Asignar automáticamente permisos a roles existentes (sistema)
- Migrar usuarios con `RolId` nulo al rol dinámico correspondiente

#### Out of Scope (explícitamente diferido)

- ❌ Migración de controladores de otros módulos (Bandeja, Documentos, Facturas, RRHH, etc.) a usar `[HasPermission]` — se dejan con `[Authorize(Roles)]` actual
- ❌ Multi-rol por usuario (un usuario con varios roles simultáneos) — sigue siendo 1 rol por usuario
- ❌ Permisos a nivel de instancia (ej: "solo documentos de mi departamento") — eso es data-level, no RBAC
- ❌ Sistema completo de auditoría de permisos — el log de auditoría ya existe, no se modifica
- ❌ Interfaz de arrastrar/soltar para permisos — checkboxes es suficiente
- ❌ Cache distribuida de permisos — se usa consulta directa a BD con caché de request
- ❌ Roles anidados / herencia de roles

### 5. Estrategia de Slicing

**Slice 1 (Fundación Backend):**
- Crear entidad `Permiso` y `RolPermiso` en Domain
- Crear EF Configs + Migration
- Seed de permisos base (20-30 permisos que cubran la matriz actual)
- `RolRepository` con métodos de permisos
- Tests de las nuevas entidades y repositorios

**Slice 2 (Backend Authorization):**
- Implementar `PermissionAuthorizationService`
- Crear `[HasPermission]` attribute / `AuthorizationHandler`
- Actualizar `AuthUserMapper` para fuente de datos real
- Endpoints: `GET /api/admin/permisos`, `PUT /api/admin/roles/{id}/permisos`
- Tests de handlers y endpoints

**Slice 3 (Frontend — Permisos en UI de Roles):**
- Actualizar `AdminRolesPage` con panel de permisos
- Hook `useHasPermission`
- Actualizar `User` type y login flow
- Rutas protegidas por permiso
- Tests de componentes

**Slice 4 (Migración y Validación):**
- Script de migración de datos (asignar permisos actuales a roles de sistema)
- Verificar que `[Authorize(Roles)]` existente sigue funcionando
- Validación integral de que el modelo convive sin romper nada

### 6. Tabla de Permisos Propuestos (Seed)

Basado en la matriz actual del `PermisosDto` y los endpoints existentes:

| Grupo | Permiso | Descripción | Roles actuales que lo tienen |
|-------|---------|-------------|------------------------------|
| `bandeja` | `bandeja.ver` | Ver bandeja de entrada | Todos |
| `bandeja` | `bandeja.recibir` | Recibir documentos | Admin, Usuario, Operador, Receptor |
| `bandeja` | `bandeja.derivar` | Derivar documentos | Admin, Usuario, Operador, Receptor |
| `bandeja` | `bandeja.reenviar` | Reenviar documentos | Admin, Usuario, Operador |
| `bandeja` | `bandeja.devolver` | Devolver documentos | Admin, Usuario, Operador |
| `bandeja` | `bandeja.archivar` | Archivar documentos | Admin, Usuario, Operador |
| `bandeja` | `bandeja.anular` | Anular documentos | Admin |
| `documentos` | `documentos.crear` | Crear documentos | Admin, Usuario, Operador |
| `documentos` | `documentos.editar` | Editar documentos | Admin, Usuario, Operador |
| `documentos` | `documentos.eliminar` | Eliminar documentos | Admin |
| `documentos` | `documentos.firmar` | Firmar documentos | Admin, MinistroDeFe, Firmante, Jefatura |
| `admin` | `admin.usuarios.ver` | Ver lista de usuarios | Admin |
| `admin` | `admin.usuarios.crear` | Crear usuarios | Admin |
| `admin` | `admin.usuarios.editar` | Editar usuarios | Admin |
| `admin` | `admin.usuarios.desactivar` | Desactivar usuarios | Admin |
| `admin` | `admin.usuarios.reset-password` | Resetear contraseñas | Admin |
| `admin` | `admin.roles.ver` | Ver roles | Admin |
| `admin` | `admin.roles.crear` | Crear roles | Admin |
| `admin` | `admin.roles.editar` | Editar roles | Admin |
| `admin` | `admin.roles.eliminar` | Eliminar roles | Admin |
| `admin` | `admin.roles.permisos` | Gestionar permisos de roles | Admin |
| `admin` | `admin.departamentos` | Gestionar departamentos | Admin |
| `admin` | `admin.configuracion` | Configuración del sistema | Admin |
| `admin` | `admin.integraciones` | Gestionar integraciones | Admin |
| `admin` | `admin.auditoria.ver` | Ver log de auditoría | Admin |
| `admin` | `admin.respaldos` | Gestionar respaldos | Admin |
| `reportes` | `reportes.generar` | Generar reportes | Admin, Usuario, Operador |
| `reportes` | `reportes.programar` | Programar reportes | Admin |
| `rrhh` | `rrhh.gestionar` | Acceso a módulo RRHH | RRHH, Jefatura, Admin |
| `marcajes` | `marcajes.revisar-equipo` | Revisar marcajes de equipo | Admin |

Total estimado: ~28 permisos base en seed.

### 7. Entidades / Tablas / Migraciones Requeridas

**Nuevas tablas:**
- `permisos` — catálogo de permisos: `id (guid), nombre (string unique), descripcion (string?), grupo (string), es_sistema (bool)`
- `roles_permisos` — join table: `rol_id (guid FK→roles), permiso_id (guid FK→permisos), PK compuesta`

**Modificaciones a tablas existentes:**
- `roles` — sin cambios (ya existe con campos necesarios)
- `usuarios` — ya tiene `rol_id` FK, se refuerza su uso

**Seed data:**
- Permisos base (28 registros)
- Asignación de permisos a roles de sistema existentes (concordante con matriz actual)

### 8. Estrategia de Middleware / Policies

**Backend:**
1. Mantener `[Authorize(Roles = "...")]` existente sin cambios — **no romper nada**
2. Agregar NUEVO `[HasPermission("...")]` attribute que usa `IAuthorizationHandler`
3. El handler consulta `IPermissionService` que obtiene permisos del usuario (desde su rol en BD, con cache por request)
4. Opcional: incluir claims de permisos en JWT para evitar round-trip a BD

```csharp
// Nuevo atributo
public class HasPermissionAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Permission:";
    public HasPermissionAttribute(string permission)
    {
        Policy = $"{PolicyPrefix}{permission}";
    }
}

// En Program.cs
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Permission:admin.usuarios.ver", 
        policy => policy.Requirements.Add(new PermissionRequirement("admin.usuarios.ver")));
    // ... o generic
    options.AddPermissionPolicies(); // extension method que registra dinámicamente
});
```

**Frontend:**
1. `useHasPermission(permiso: string): boolean` — consulta la lista de permisos del usuario
2. `ProtectedRoute` extiende para aceptar `requiredPermissions`
3. Sidebar y elementos UI condicionales por permiso

### 9. Riesgos

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|-------------|---------|------------|
| Romper autorización existente al migrar | Baja | Crítico | Mantener `[Authorize(Roles)]` intacto; agregar nuevo sistema en paralelo |
| Permisos seed inconsistentes con matriz actual | Media | Alto | Validar contra `PermisosDto` actual y specs de cada endpoint |
| Performance: consultar permisos en cada request | Media | Medio | Cache por request (unit-of-work) o embeker en JWT claims |
| Sobrecarga de UI admin por muchos permisos | Media | Bajo | Agrupar por módulo; búsqueda/filtro en UI |
| Usuarios sin `RolId` asignado (nulo) tras migración | Alta | Medio | Script de migración que asigna rol dinámico basado en enum actual |

### 10. Cambio de Nombre Sugerido

**`redesign-rbac-permissions`** — claro, preciso, describe el cambio fundamental.

### 11. Siguiente Fase Recomendada

**sdd-propose** → Crear proposal formal con scope detallado, approach técnico, y plan de rollback. Incluir en la proposal:
- Confirmar slicing strategy
- Definir la lista exacta de permisos seed
- Decidir si JWT lleva claims de permisos o se consulta en cada request
- Estimar esfuerzo por slice

Una vez aprobada la proposal, continuar con **sdd-spec** (especificaciones detalladas) y luego **sdd-design** (diagramas de secuencia y arquitectura).

### 12. Diagrama de Arquitectura Propuesta

```
USUARIO ──► Rol (entity) ──► RolPermiso ──► Permiso (entity)
  │              │                │
  │              ▼                ▼
  │         roles table      permisos table   roles_permisos table
  │
  └──► [Authorize(Roles)] ──► sigue funcionando (backward compat)
  └──► [HasPermission] ────► nuevo sistema (IAuthorizationHandler)
                               │
                               ▼
                         PermissionService (cache x request)
                               │
                               ▼
                         DB / JWT Claims
```

**Estrategia de coexistencia:**
- `[Authorize(Roles = "Administrador")]` se DEJA en controladores existentes
- `[HasPermission("admin.usuarios.ver")]` se AGREGA como capa adicional
- En el futuro, se puede migrar gradualmente cada controlador a permisos
- El seed de permisos replica exactamente la matriz actual para evitar regresiones

### 13. Estimación de Esfuerzo por Slice

| Slice | Archivos Nuevos | Archivos Modificados | Esfuerzo |
|-------|----------------|---------------------|----------|
| 1 — Backend Domain + Infra | 4-5 | 3-4 | Medio |
| 2 — Backend Auth + API | 5-6 | 4-5 | Medio-Alto |
| 3 — Frontend Permisos UI | 2-3 | 5-6 | Medio |
| 4 — Migración + Validación | 1-2 | 2-3 | Bajo |
| **Total** | **12-16** | **14-18** | **Alto (3-4 sesiones)** |

### 14. Convenciones Propuestas

- **Naming permisos:** `{modulo}.{submodulo}.{accion}` (ej: `admin.usuarios.crear`, `bandeja.anular`)
- **Seed IDs:** GUIDs determinísticos para permisos de sistema (namespace-based GUIDs para consistencia entre entornos)
- **Roles de sistema:** `EsSistema = true` en tabla roles, no eliminables por UI
- **Convención tests:** `{Entidad}Tests.{Escenario}` — ej: `RolPermisosTests.AsignarPermiso`

### 15. Archivos Afectados (Mapeo)

**Domain (nuevos/modificados):**
- `api/DocFlow.Domain/Entities/Permiso.cs` — NUEVO
- `api/DocFlow.Domain/Entities/Rol.cs` — MODIFICAR (agregar collection de RolPermiso)
- `api/DocFlow.Domain/Entities/RolPermiso.cs` — NUEVO (join entity)
- `api/DocFlow.Domain/Enums/RolUsuario.cs` — SE MANTIENE (por compatibilidad)

**Application (nuevos/modificados):**
- `api/DocFlow.Application/Admin/Permisos/Queries/ListPermisosQuery.cs` — NUEVO
- `api/DocFlow.Application/Admin/Permisos/Commands/AsignarPermisosRolCommand.cs` — NUEVO
- `api/DocFlow.Application/Auth/DTOs/AuthUserMapper.cs` — MODIFICAR (leer permisos de BD)
- `api/DocFlow.Application/Auth/DTOs/PermisosDto.cs` — MODIFICAR (o reemplazar)
- `api/DocFlow.Application/Common/Authorization/PermissionRequirement.cs` — NUEVO
- `api/DocFlow.Application/Common/Authorization/PermissionAuthorizationHandler.cs` — NUEVO

**Infrastructure (nuevos/modificados):**
- `api/DocFlow.Infrastructure/Data/Configurations/PermisoConfiguration.cs` — NUEVO
- `api/DocFlow.Infrastructure/Data/Configurations/RolPermisoConfiguration.cs` — NUEVO
- `api/DocFlow.Infrastructure/Data/Configurations/RolConfiguration.cs` — MODIFICAR
- `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` — MODIFICAR (agregar DbSets)
- `api/DocFlow.Infrastructure/Repositories/RolRepository.cs` — MODIFICAR (métodos de permisos)
- `api/DocFlow.Domain/Interfaces/IRolRepository.cs` — MODIFICAR (extender interface)
- Migrations (nueva)

**API (nuevos/modificados):**
- `api/DocFlow.Api/Controllers/PermisosController.cs` — NUEVO
- `api/DocFlow.Api/Program.cs` — MODIFICAR (registrar policies)
- `api/DocFlow.Infrastructure/DependencyInjection.cs` — MODIFICAR

**Frontend (modificados):**
- `ui/src/types/auth.ts` — MODIFICAR (agregar permisos[])
- `ui/src/contexts/AuthContext.tsx` — MODIFICAR
- `ui/src/components/templates/ProtectedRoute.tsx` — MODIFICAR
- `ui/src/components/templates/AppLayout.tsx` — MODIFICAR
- `ui/src/pages/admin/AdminRolesPage.tsx` — MODIFICAR (agregar panel permisos)
- `ui/src/pages/admin/AdminUsuariosPage.tsx` — MODIFICAR (mostrar permisos del rol)
- `ui/src/lib/api/roles.ts` — MODIFICAR o NUEVO
- `ui/src/lib/api/auth.ts` — MODIFICAR
- `ui/src/hooks/usePermissions.ts` — NUEVO
