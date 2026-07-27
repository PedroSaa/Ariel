# Exploración: security-admin-spec-alignment

> Alinear los módulos de **Seguridad y Autenticación** (módulo 14) y **Administración del Sistema** (módulo 20) con las 4 fuentes spec autoritativas:
> - `specs.md` (especificación global)
> - `api/specs.md` (especificación backend)
> - `ui/specs.md` (especificación frontend)
> - `api/ERD.md` (modelo de datos)

---

## 1. Resumen Ejecutivo

El código actual implementa una **versión simplificada** de lo que las specs describen. Hay una **brecha arquitectónica central** (RBAC basado en permisos vs. enum de roles), varias **brechas de contrato API** (rutas faltantes, estructuras de request/response differentes) y **brechas de UI** (páginas de administración que no implementan la funcionalidad completa especificada).

**Hallazgo crítico:** El sistema actual usa roles como enum fijo (`RolUsuario` con 8 valores). Las specs describen un RBAC **granular basado en permisos** donde cada rol tiene una lista de permisos (strings como `"documentos.leer"`). Esto no es un fix menor — requiere replantear el modelo de autorización.

**Estimación de esfuerzo total: ~4-6 semanas para un desarrollador full-stack**

---

## 2. Mapa de Brechas (Gap Map)

### 2.1 Seguridad y Autenticación (Módulo 14)

| # | Gap | Spec (autoritativo) | Código actual | Tipo | Dificultad |
|---|-----|---------------------|---------------|------|------------|
| A1 | **Login MFA flow** | `POST /api/auth/login` acepta `mfaCode` opcional en body | Endpoint separado `POST /api/auth/login/mfa` con `mfaToken` | Contrato API | Baja |
| A2 | **Rutas catálogo usuarios** | `GET /api/usuarios`, `GET /api/usuarios/{id}` | Solo existe `/api/admin/usuarios` | Ruta faltante | Baja |
| A3 | **Rutas catálogo roles** | `GET /api/roles`, `POST /api/roles` | Solo existe `/api/admin/roles` | Ruta faltante | Baja |
| A4 | **Permisos en login response** | Spec: `"reportes": "ver"` (string); `"permisos"` es objeto con valores heterogéneos | `PermisosDto.Reportes` es `bool` | Tipo DTO | Baja |
| A5 | **ClaveUnicaId en Usuario** | ERD: `ClaveUnicaId` field | No existe en entity Usuario | Entity field | Baja |
| A6 | **Usuario bloqueado/bloquear** | Spec: `PUT /api/usuarios/{id}/bloquear` | Existe en `/api/admin/usuarios/{id}/bloquear` | Ruta | Baja |

### 2.2 Administración: Usuarios (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| B1 | **CrearUsuarioRequest sin RUT obligatorio?** | Spec: `rut` es obligatorio en request | `CrearUsuarioRequest` tiene `Rut?` como opcional | Contrato | Baja |
| B2 | **CrearUsuarioRequest sin campo 'rolId' (Guid)** | Spec: `rolId` en request (permite roles dinámicos) | Usa `Rol` (enum) | Contrato | Alta (depende de permisos RBAC) |
| B3 | **ResetPassword sin nuevaPassword en response** | Spec: response `200 { "newPassword" }` | Response vacío `200 Ok()` | Contrato | Baja |
| B4 | **Activar/Desactivar son PUT en spec** | Coincide ✅ | Coincide | - | - |

### 2.3 Administración: Roles (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| C1 | **CRÍTICO: Rol sin permisos** | Spec: `"permisos": ["documentos.leer", "documentos.crear"]` | Rol entity: solo Id, Nombre, Descripcion, EsSistema | **Rediseño** | **Alta** |
| C2 | **Falta endpoint GET /api/admin/roles/{id}** | Spec listado completo incluye GET/{id} | Solo GET list, POST, PUT, DELETE | Ruta faltante | Baja |
| C3 | **DTO RolDto sin permisos** | Debe incluir `permisos[]` | Solo nombre, descripcion, esSistema | DTO | Media (depende de C1) |
| C4 | **UI AdminRolesPage sin matriz permisos** | Spec ui: Checkbox list de permisos, mínimo 1 | Solo formulario nombre + descripción | UI | Media |

### 2.4 Administración: Departamentos (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| D1 | DELETE departamento | Spec: DELETE /api/admin/departamentos/{id} | ✅ Existe y bien implementado | - | - |
| D2 | Activar/Desactivar departamento | Spec: PUT /{id}/activar, /{id}/desactivar | ✅ Existe | - | - |

Sin brechas significativas. Departamentos está bastante alineado.

### 2.5 Administración: Configuración (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| E1 | **Configuración estructurada vs key-value** | Spec: objeto anidado `{ nombreOrganismo, politicaPassword { largoMinimo, ... }, mfaObligatorio, sessionTimeoutMinutos }` | `ConfiguracionSistema` es key-value plano (clave/valor/descripcion) | **Rediseño** | **Alta** |
| E2 | **PUT /api/admin/configuracion acepta objeto completo** | Spec: PUT con body estructurado | PUT upsert por clave individual | Contrato | Alta (depende de E1) |
| E3 | **UI AdminConfiguracionPage** | Spec: formulario con nombre organismo, logo, política contraseñas, colores, intentos máx, MFA obligatorio | Tabla plana clave/valor con edición inline | UI | Media |

### 2.6 Administración: Integraciones (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| F1 | **Ruta por nombre de servicio** | `PUT /api/admin/integraciones/{servicio}` con servicio string (docdigital, firmagob, email, claveunica, sii) | `PUT /api/admin/integraciones/{id}` con Guid | Contrato | Baja |
| F2 | **Config integraciones por servicio** | Spec: docdigital: endpoint, clientId, clientSecret; firmagob: entity, apiToken, secretKey, purpose | `ConfiguracionIntegracion` genérica: nombre, tipo, baseUrl, apiKey | DTO | Media |
| F3 | **Falta endpoint probar conexión** | No especificado explícitamente en Admin, pero email tiene POST /api/email/configuracion/probar | No existe para integraciones generales | Funcionalidad | Media |

### 2.7 Administración: Auditoría (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| G1 | **Falta endpoint exportar** | `GET /api/admin/auditoria/exportar` con CSV/Excel | No existe | Ruta faltante | Baja |
| G2 | **Filtros spec vs código** | Spec: usuarioId, accion, page, pageSize, fechaDesde, fechaHasta | Código: page, pageSize, usuarioId, entidad, desde, hasta. Falta `accion` | Filtro | Baja |
| G3 | **Respuesta spec incluye IP y userAgent** | Spec: `ip`, `userAgent` en response item | `RegistroAuditoria` entity NO tiene campos Ip, UserAgent | Entity/DB | Media |

### 2.8 Administración: Respaldos (Módulo 20)

| # | Gap | Spec | Código actual | Tipo | Dificultad |
|---|-----|------|---------------|------|------------|
| H1 | **Programación de backups** | Spec: `PUT /api/admin/respaldos/configuracion` con `{ frecuencia, hora, retencionDias, tipo }` | Existe `PUT /api/admin/respaldos/config` con `RespaldoConfig` (intervalo, habilitado, maxBackupCount, retentionDays, outputPath, timeout) | Contrato | Baja (mapeo) |
| H2 | **POST iniciar backup manual** | Spec: `POST /api/admin/respaldos` | Existe `POST /api/admin/respaldos/trigger` | Ruta | Baja |
| H3 | **Respaldos no listan en spec GET** | Coincide ✅ | ✅ | - | - |

### 2.9 ERD Gaps

| # | Gap | ERD | Código actual | Tipo |
|---|-----|-----|---------------|------|
| I1 | **Usuario sin ClaveUnicaId** | ERD: `ClaveUnicaId` string? | No existe | Entity |
| I2 | **Usuario sin IsDeleted** | ERD no muestra, pero otras entidades tienen | No tiene en Usuario | Entity (opcional) |
| I3 | **No existe entidad RolPermiso** | ERD no la define, pero specs la requieren | No existe | **Rediseño** |
| I4 | **ConfiguracionSistema es key-value en ERD** | ERD no define entidad de config | `ConfiguracionSistema` existe pero es key-value | - |

---

## 3. Simples Fixes vs. Rediseños

### 🔧 Simples Fixes (Contrato/DTO/Ruta — días, no semanas)

| Gap | Acción | Archivos afectados | Esfuerzo |
|-----|--------|-------------------|----------|
| A1 | Unificar login MFA: agregar `mfaCode` opcional al LoginCommand | AuthController.cs, LoginCommand.cs | 1 día |
| A2 | Agregar controller `/api/usuarios` que delegate a AdminUsuarios Query | Nuevo UsuariosController.cs | 0.5 día |
| A3 | Agregar controller `/api/roles` que delegate a Admin Roles Query | Nuevo RolesCatalogController.cs | 0.5 día |
| A4 | Cambiar `PermisosDto.Reportes` de bool a string enum ("ver"/"none") | PermisosDto.cs, UI types | 0.5 día |
| A5 | Agregar campo `ClaveUnicaId` a Usuario entity + migration | Usuario.cs, DbContext | 0.5 día |
| B3 | Retornar `{ newPassword }` en reset-password response | ResetPasswordUsuarioCommand.cs | 0.25 día |
| C2 | Agregar GET /api/admin/roles/{id} en RolesController | RolesController.cs | 0.25 día |
| F1 | Cambiar ruta de GUID a string servicio, o agregar ambas | AdminIntegracionesController.cs | 0.5 día |
| G1 | Agregar GET /api/admin/auditoria/exportar | AdminAuditoriaController.cs | 1 día |
| G2 | Agregar filtro `accion` al query de auditoría | ListAuditoriaQuery.cs | 0.5 día |
| G3 | Agregar Ip/UserAgent a RegistroAuditoria | RegistroAuditoria.cs, migration | 1 día |
| H1 | Alinear nombres/mapeo de configuración respaldos | AdminRespaldosController.cs | 0.5 día |
| H2 | Agregar POST /api/admin/respaldos como alias de /trigger | AdminRespaldosController.cs | 0.25 día |

**Total simples fixes: ~7 días hábiles**

### 🏗️ Rediseños (Arquitectura/Modelo — semanas, no días)

| Gap | Acción | Implicancias | Esfuerzo |
|-----|--------|-------------|----------|
| **C1** | **RBAC basado en permisos** | Crear entidades `Permiso`, `RolPermiso`; replantear `RolUsuario` enum; migrar atributos `[Authorize(Roles = "...")]` a permisos | **2-3 semanas** |
| **E1** | **Configuración estructurada** | Migrar `ConfiguracionSistema` key-value a modelo tipado con `PoliticaPassword`, `SessionConfig`, etc. + migration datos existentes | **1 semana** |
| **C4+E3** | **UI: Matriz permisos + Config admin** | Nuevo componente PermissionMatrix, formulario config completo | **1 semana** |

### ⚠️ Dependencias entre gaps

- C1 (permisos en roles) es **prerrequisito** para:
  - B2 (rolId en creación de usuario)
  - C4 (UI matriz permisos)
  - C3 (RolDto con permisos)
- E1 (config estructurada) es **prerrequisito** para:
  - E2 (PUT con body estructurado)
  - E3 (UI config completa)
- G3 (Ip/UserAgent) es útil para G1 (exportar auditoría con datos completos)

---

## 4. Estrategia de Slicing Recomendada

Se recomienda dividir en **4 cambios** (del más seguro al más riesgoso):

### Cambio 1: `fix-security-admin-contracts` (Fase 1 — Seguro)
**Scope:** Todos los simples fixes que NO tocan permisos ni modelo de datos
- A1, A2, A3, A4, A5, B3, C2, F1, G1, G2, H1, H2
- **Esfuerzo:** ~5 días
- **Riesgo:** Bajo. Solo cambios de ruta, DTOs, controllers
- **Prerrequisitos:** Ninguno

### Cambio 2: `model-audit-log` (Fase 1.5 — Bajo riesgo)
**Scope:** Agregar Ip/UserAgent a auditoría
- G3
- **Esfuerzo:** 1 día
- **Riesgo:** Bajo. Solo agregar campos + migration

### Cambio 3: `redesign-rbac-permissions` (Fase 2 — Alto impacto)
**Scope:** Implementar RBAC granular basado en permisos
- C1, C3, C4, B2
- Crear: `Permiso` entity, `RolPermiso` join entity
- Modificar: `Rol` entity, `RolDto`, `CrearRolCommand`, `ActualizarRolCommand`
- Migrar: `[Authorize(Roles = "...")]` → validación de permisos
- UI: `PermissionMatrix` component, actualizar `AdminRolesPage`
- **Esfuerzo:** 2-3 semanas
- **Riesgo:** Alto. Cambia el modelo de autorización. Requiere migración de datos + revisión de todos los `[Authorize]` en todos los controllers.

### Cambio 4: `redesign-structured-config` (Fase 3 — Medio impacto)
**Scope:** Configuración estructurada del sistema
- E1, E2, E3
- **Esfuerzo:** 1 semana
- **Riesgo:** Medio. Requiere migración de datos de key-value a modelo tipado.

### Estrategia alternativa (más conservadora):
Dividir el Cambio 3 en dos:
- **3a** (`model-permissions`): Solo el modelo de datos (entities, migration) + DTOs. Sin cambios en controllers.
- **3b** (`enforce-permissions`): Implementar validación de permisos en controllers y UI.

---

## 5. Nombres de Cambios Sugeridos

Basado en los slices anteriores:

| Nombre | Propósito |
|--------|-----------|
| `fix-security-admin-contracts` | Alinear rutas, DTOs, contratos API con specs |
| `model-audit-enrichment` | Agregar IP, UserAgent, export a auditoría |
| `redesign-rbac-permissions` | Implementar RBAC granular basado en permisos |
| `redesign-structured-config` | Migrar config key-value a modelo estructurado |

**Alternativa:** Podría nombrarse como `security-admin-spec-alignment` y usar sub-cambios, pero el gap de RBAC es tan grande que merece su propio cambio.

---

## 6. Estrategia de Implementación (Recomendación)

### Fase 1: Lo seguro primero (días 1-5)
Implementar `fix-security-admin-contracts`. Esto:
- No toca modelo de datos (no requiere migration compleja)
- No cambia lógica de negocio
- Es 100% compatible hacia atrás si se mantienen las rutas viejas como alias
- Da victoria rápida y alinea inmediatamente ~12 puntos del spec

### Fase 2: Auditoría enriquecida (días 6-7)
Implementar `model-audit-enrichment`. Bajo riesgo, migration simple.

### Fase 3: RBAC (semanas 2-4) 
Implementar `redesign-rbac-permissions`. Requiere:
1. Diseñar modelo `Permiso` + `RolPermiso`
2. Seed de permisos desde configuración (o hardcoded list inicial)
3. Migration: agregar tablas, migrar roles existentes a permisos por defecto
4. Actualizar `RolesController` commands/DTOs
5. Agregar `PermissionAuthorizationHandler` (policy-based authorization)
6. Reemplazar `[Authorize(Roles = "...")]` con `[Authorize(Policy = "...")]` o middleware de permisos
7. UI: PermissionMatrix component
8. Tests de integración de autorización

### Fase 4: Config estructurada (semana 5)
Implementar `redesign-structured-config`. Migración de datos y UI.

---

## 7. Riesgos Identificados

| Riesgo | Probabilidad | Impacto | Mitigación |
|--------|-------------|---------|------------|
| **RBAC permissions break existing auth** | Media | Crítico | Tests de integración en AuthController antes/después; mantener compatibilidad hacia atrás con `[Authorize(Roles)]` como fallback |
| **Migración config key-value → structured** | Media | Alto | Script de migración probado en staging primero |
| **Cambio de rutas rompe frontend existente** | Baja | Alto | Mantener rutas viejas como redirect/alias |
| **Login MFA flow cambia experiencia usuario** | Baja | Medio | Coordinar con frontend; el cambio es transparente (soporta ambos formatos) |
| **Dependencia entre cambios 1 y 3** | Alta | Medio | Cambio 1 no depende de 3. Cambio 3 sí depende de B2 que está en 1. Secuenciar bien. |

---

## 8. Listo para Propuesta

✅ **Sí, listo para SDD Propose.** 

La exploración identificó:
- **12 gaps de contrato/ruta/DTO** (simples fixes, ~7 días)
- **2 rediseños arquitectónicos** (RBAC permissions + structured config, ~4 semanas)

La recomendación es proponer 4 cambios secuenciados, empezando con `fix-security-admin-contracts` que da el mayor retorno inmediato con el menor riesgo.
