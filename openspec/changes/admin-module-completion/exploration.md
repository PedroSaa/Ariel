# Exploration: Admin Module Completion

## 1. Resumen Ejecutivo

El módulo de Administración tiene **3 categorías de brechas** que impiden considerarlo "fully ready":

| Categoría | Impacto | ¿Bloqueador? |
|-----------|---------|:---:|
| **Roles** incompleto: backend sin DELETE, sin auditoría en mutaciones, sin página frontend | Alto — es un submódulo entero que no puede usarse | ✅ **Sí** |
| **AdminUsuarios frontend** sin RUT, filtros, bloquear, departamento selector | Medio — el backend ya soporta TODO, falta solo la UI | ⚠️ **Parcial** |
| **Integraciones / Respaldos** como stubs explícitos | Bajo/Medio — Integraciones es config manager completo; Respaldos es realmente stub | ❌ **No, con matiz** |

**Veredicto**: El módulo admin necesita **2 cambios focales** más una **decisión de producto** para cerrar responsablemente.

---

## 2. Estado Actual Verificado (contra el código real)

### 2.1 Roles — Backend

| Aspecto | Estado Real |
|---------|-------------|
| Controller | `GET /api/admin/roles`, `POST`, `PUT/{id}` — **sin DELETE** |
| Handler CrearRol | **Sin auditoría**: no inyecta `IAuditoriaRepository` ni `ICurrentUser` |
| Handler ActualizarRol | **Sin auditoría**: mismo problema |
| Handler ListRoles | Query de solo lectura — no aplica auditoría |
| Entity Rol | Solo `Id`, `Nombre`, `Descripcion`. Sin `Update()` ni `Delete()` — el método `Update` sí existe |
| Repositorio IRolRepository | No tiene método `DeleteAsync` (se asume — no verificado pero el handler no existe) |
| Tests handlers | Existen para Crear, Actualizar, List — ninguno verifica auditoría |

### 2.2 Roles — Frontend

| Aspecto | Estado Real |
|---------|-------------|
| Página de roles | **No existe** — no hay `AdminRolesPage.tsx` |
| Nav en AdminLayout | **No existe** — no hay entrada "Roles" en la barra lateral |
| API client para roles | **No existe** — no hay `adminRolesApi.ts` |

### 2.3 AdminUsuarios — Backend (soporte COMPLETO)

| Funcionalidad | Backend | Frontend |
|:---|---:|:---:|
| Filtro por `rol` | ✅ `GET /api/admin/usuarios?rol=` | ❌ No usado en UI |
| Filtro por `departamentoId` | ✅ `GET /api/admin/usuarios?departamentoId=` | ❌ No expuesto en API client ni UI |
| Filtro por `activo` | ✅ `GET /api/admin/usuarios?activo=` | ❌ No usado en UI |
| RUT en creación | ✅ `CrearUsuarioCommand.Rut`, `CrearUsuarioRequest.Rut`, `Usuario.Rut` en Domain | ❌ No en DTO frontend (`UsuarioAdminDto` ts), no en formulario |
| RUT en DTO de respuesta | ✅ `UsuarioAdminDto.Rut` en backend | ❌ `UsuarioAdminDto` ts no incluye `rut` |
| Bloquear usuario | ✅ `PUT /api/admin/usuarios/{id}/bloquear`, `BloquearUsuarioCommandHandler` existe | ❌ No hay `bloquearUsuario` en API client, no hay botón en UI |
| Departamento selector | ✅ API `/admin/departamentos` disponible con `getDepartamentos()` | ❌ Placeholder `<p>` en vez de `<select>` poblado |

### 2.4 Integraciones — Estado Real

- **Controller**: `GET /`, `GET /{id}`, `PUT /{id}` — CRUD completo para configuración
- **Persistencia**: Real — `ConfiguracionIntegracion` entity con seed data en BD
- **UI**: Lista + modal de edición con campos: Base URL, API Key (masked), Activo toggle
- **Spec dice**: "stubs only — no real HTTP calls"
- **Interpretación**: NO es un stub incompleto. Es un **config manager** que deliberadamente no hace llamadas HTTP. Su propósito es almacenar y editar configuración de integraciones externas. Como admin/config, está completo.

### 2.5 Respaldos — Estado Real

- **Controller**: `GET /`, `POST /trigger`
- **Trigger**: Crea un registro con `Estado=Completado` inmediatamente, `TamanioBytes=0`, `Ruta="/respaldos/stub"`
- **UI**: Lista + botón "Generar Respaldo"
- **Spec dice**: "stub implementation — no real backup engine"
- **Interpretación**: Es un stub VERDADERO. El trigger es falso. Un admin ve "Completado" cuando no pasó nada. Esto es potencialmente engañoso.

### 2.6 Estado de `admin-readiness-remediation`

El cambio anterior ({admin-readiness-remediation}) tiene todas sus tareas marcadas como completadas, pero **carece de `apply-progress.md`, `verify-report.md` y `archive-report.md`**. No está claro si se aplicó realmente o si quedó en estado "pendiente de verificación". Los artefactos de spec existen (`specs/admin-auditoria/`, `specs/admin-departamentos/`, `specs/admin-infra/`).

---

## 3. Recomendación de Alcance

### 3.1 ¿Un cambio o varios?

**Dos cambios separados + una decisión de producto:**

| Cambio | Contenido | Archivos estimados | Líneas estimadas |
|--------|-----------|:---:|:---:|
| **1.** `admin-roles-completion` | Backend: DELETE + audit en handlers + spec update. Frontend: página completa + nav | ~12 archivos | ~350-450 |
| **2.** `admin-usuarios-ui-completion` | Frontend: RUT, filtros, bloquear, departamento selector, API client updates | ~6 archivos | ~200-300 |
| **Decisión** | Integraciones/Respaldos — descope formal o implementación real | N/A (o 2-4 archivos) | Mínimo |

**Razones para separar:**
- **Roles** toca backend (api + application + domain + tests) Y frontend (página nueva + nav + API client). Es un cambio cross-layer con su propia spec.
- **AdminUsuarios frontend** es 100% frontend — el backend ya soporta todo. No comparte archivos con Roles.
- Un solo cambio fusionando ambos sería ~550-750 líneas, excediendo el budget de 400 líneas para revisión cómoda.

### 3.2 In-Scope vs Out-of-Scope

#### Cambio 1: `admin-roles-completion`

| ✅ En alcance | ❌ Fuera de alcance |
|---|---|
| Backend: `EliminarRolCommand` + handler + tests | Refactorizar `RolUsuario` enum → dynamic roles |
| Backend: `DELETE /api/admin/roles/{id}` en controller | Migrar `[Authorize(Roles = "...")]` a permisos dinámicos |
| Backend: Inyectar `IAuditoriaRepository` + `ICurrentUser` en `CrearRolHandler` + `ActualizarRolHandler` (mismo patrón que admin-readiness-remediation) | Agregar roles por usuario (relación N:M Usuario-Rol) |
| Backend: Tests actualizados con mocks de auditoría | Feature flags para roles |
| Backend: Spec `roles-management` actualizada con DELETE | |
| Frontend: `AdminRolesPage.tsx` (DataGrid + crear/editar/eliminar modal) | |
| Frontend: Nav item "Roles" en AdminLayout | |
| Frontend: `adminRolesApi.ts` con CRUD completo | |
| Frontend: Tests para AdminRolesPage | |

#### Cambio 2: `admin-usuarios-ui-completion`

| ✅ En alcance | ❌ Fuera de alcance |
|---|---|
| Frontend: Agregar `rut` a `UsuarioAdminDto` ts y `CrearUsuarioData` | Refactorizar formularios a React Hook Form + Zod |
| Frontend: Campo RUT en modal de creación (con validación básica) | Refactorizar modal inline a componente `ModalDialog` |
| Frontend: Filtros: Select de rol, Select de departamento (desde API), Toggle activo | Agregar exportación de listado |
| Frontend: Botón "Bloquear" + confirmación | Historial de acciones (ya existe en Auditoría) |
| Frontend: Función `bloquearUsuario` en API client | |
| Frontend: Agregar `departamentoId` a `ListUsuariosParams` y `getUsuarios` | |
| Frontend: Tests actualizados | |

#### Decisión: Integraciones + Respaldos

| Opción | Descripción | Esfuerzo |
|--------|-------------|:---:|
| **A) Descope formal** | Agregar disclaimer visible en UI de Respaldos: "Funcionalidad simulada — implementación real próximamente". Renombrar botón "Generar Respaldo" → "Simular Respaldo". Actualizar spec para hacer explícito el estado. | **Bajo** (~1-2 archivos frontend + spec) |
| **B) Implementación real** | Backup engine: background job que ejecuta `pg_dump` (PostgreSQL) o `sqlcmd` (SQL Server), comprime, almacena en disco/S3, actualiza estado | **Alto** — requiere new service, background job, almacenamiento, tests de integración |
| **C) No hacer nada** | Dejar Respaldos como está — stub sin disclaimer | **Riesgo**: usuarios confundidos por "Completado" ficticio |

**Recomendación**: Opción A (descope formal). Es honesto, bajo esfuerzo, y desbloquea "admin ready".

---

## 4. Bloqueadores vs Backlog

### 🚫 Bloqueadores (impiden "admin ready")

| # | Item | ¿Por qué es bloqueador? | Dependencia |
|:---:|-------|--------------------------|:-----------:|
| 1 | **Roles sin DELETE** | Admin no puede eliminar roles desde API ni UI. CRUD incompleto. | Ninguna |
| 2 | **Roles sin auditoría** | Inconsistencia con el resto del módulo admin (todos los handlers escriben audit post-admin-readiness-remediation) | Ninguna |
| 3 | **Roles sin frontend** | No hay página para gestionar roles. El submódulo existe en backend pero es invisible para el admin. | Items 1+2 |
| 4 | **AdminUsuarios sin RUT** | El RUT es un campo crítico para la operatoria chilena. El backend lo soporta pero el frontend no lo muestra ni permite ingresarlo. | Ninguna |
| 5 | **AdminUsuarios sin filtros** | Con ~50+ usuarios, tener DataGrid sin filtros es inusable. Backend ya soporta filtros. | Ninguna |
| 6 | **AdminUsuarios sin bloquear** | El backend soporta bloquear usuarios (LockedUntil+30min, revoca sesiones). El frontend no expone la acción. | Ninguna |

### 📋 Backlog Aceptable (post-"ready")

| # | Item | Razón |
|:---:|-------|-------|
| 7 | AdminUsuarios sin departamento selector | Se puede dejar null (backend lo maneja). Mejora UX pero no bloquea. |
| 8 | Form approach débil (inline modal, raw useState) | Funciona. Refactor a ModalDialog + React Hook Form es deseable pero no bloqueador. |
| 9 | Integraciones como stub | Es un config manager completo por diseño. Solo falta decidir si se agrega "probar conexión". |
| 10 | Respaldos como stub | Requiere decisión de producto. Si se descope formalmente con disclaimer, no bloquea. |

---

## 5. Decisión sobre Integraciones / Respaldos

### Pregunta: ¿Puede admin llamarse "ready" con Integraciones/Respaldos como stubs?

**Respuesta: SÍ, condicional.**

- **Integraciones**: El módulo es un **config manager completo**. Almacena, edita y lista configuración de integraciones externas. No hacer llamadas HTTP reales es una decisión de diseño, no una incompletez. **Admin ready sin reservas en este submódulo.**

- **Respaldos**: Es un stub VERDADERO. Para que admin sea "ready" con Respaldos en stub, se requiere:
  1. Cambiar el texto a algo que NO engañe: "Simular Respaldo" en vez de "Generar Respaldo"
  2. Mostrar un badge/banner "Funcionalidad simulada — próximamente" en la página
  3. Actualizar spec para reflejar que es un placeholder explícito y no un stub olvidado

**Recomendación de producto**: Formalmente descopar Respaldos a "v2.1 - Backup Engine Real" y hacer un cambio mínimo de UI para que sea honesto. Esto desbloquea admin ready inmediatamente.

---

## 6. Nombre de Cambio Sugerido

Dado que la recomendación son **2 cambios separados**, los nombres son:

1. **`admin-roles-completion`** — Completitud del submódulo Roles (backend DELETE + audit + frontend)
2. **`admin-usuarios-ui-completion`** — Completitud UI de AdminUsuarios (RUT, filtros, bloquear, departamento)

Alternativa (si se prefiere un solo cambio a pesar de la recomendación):
- **`admin-module-completion`** — pero excede cómodamente 400 líneas (~550-750)

---

## 7. Próximos Pasos Recomendados

### Fase 1: Decisión de Producto (antes de cualquier spec)

Resolver:
- ¿Respaldos se descopa formalmente (Opción A) o se implementa real (Opción B)?
- Si Opción A, proceder con `admin-roles-completion` + `admin-usuarios-ui-completion`.
- ¿El disclaimer de Respaldos se incluye en uno de los cambios o es independiente?

### Fase 2: Primer cambio — `admin-roles-completion`

1. **Spec**: Actualizar `roles-management/spec.md` con DELETE + audit
2. **Design**: Patrón de DELETE + audit (mismo que admin-readiness-remediation)
3. **Apply**: Backend + Frontend + Tests
4. **Verify**: Build + tests + migrations list

### Fase 3: Segundo cambio — `admin-usuarios-ui-completion`

1. **Spec**: Actualizar `admin-user-management/spec.md` con requisitos UI faltantes
2. **Design**: Frontend-only. Especificar integración con `adminDepartamentosApi`
3. **Apply**: Frontend + Tests
4. **Verify**: Build + tests + review

### Fase 4: Cierre de `admin-readiness-remediation`

Antes o en paralelo con los cambios nuevos, verificar y archivar `admin-readiness-remediation`. Si no se aplicó realmente, priorizar su verificación.

---

## Ready for Proposal

**Sí.** Este exploration provee respuestas concretas a las 5 preguntas planteadas. El alcance está definido, los bloqueadores están separados del backlog, y la estructura de cambios está recomendada con justificación técnica.

**Next phase**: Product decision → `sdd-propose` para `admin-roles-completion`
