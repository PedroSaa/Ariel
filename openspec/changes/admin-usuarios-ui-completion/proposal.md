# Propuesta: Completar superficie UI de Admin Usuarios

## Problema

La UI de Admin Usuarios expone menos capacidades de las que el backend ya entrega:

- **RUT**: backend lo acepta en POST y lo devuelve en DTO; la UI no lo captura ni lo muestra.
- **Filtros**: backend soporta `rol`, `departamentoId`, `activo` en GET; la UI no expone ninguno.
- **Bloquear**: endpoint `PUT .../bloquear` existe; la UI no tiene la acción.
- **Departamento**: el campo se envía siempre `null` porque no hay selector real.

## Por qué ahora

Backend y spec `admin-user-management` ya definen el contrato completo. Cerrar la brecha UI no requiere cambios de backend, BD ni modelo de roles. Bajo riesgo, alta visibilidad.

## Metas / No-metas

- ✅ Cerrar brecha frontend/backend en Admin Usuarios
- ✅ Exponer RUT, filtros, bloquear y selector de departamento
- ❌ No tocar backend, roles, diseño global ni modelo de datos

## Scope

**In scope:** campo RUT en formulario/grilla, filtros (rol, departamento, activo), acción bloquear con confirmación, selector de departamento desde `/catalogos/departamentos`, función `bloquearUsuario` en API client.

**Out of scope:** editar RUT (backend no lo expone en PUT), sistema de filtros genérico, admin-departamentos, batch ops, ordenamiento, exportación.

## Capacidades

**Nuevas:** ninguna. Todo lo que se expone ya existe como capacidad backend.

**Modificadas:** `admin-user-management` — se actualiza REQ-14 (UsuariosPage UI) para reflejar RUT, filtros, selector depto y bloquear.

## Enfoque

1. `adminUsuariosApi.ts`: agregar `rut` en DTOs y `bloquearUsuario()`.
2. `AdminUsuariosPage.tsx`: barra de filtros (3 selects + toggle), columna RUT, acción bloquear con confirm, selector depto real con `getDepartamentosCatalogo`.
3. `AdminUsuariosPage.test.tsx`: escenarios para nuevo comportamiento.

## Áreas afectadas

| Archivo | Impacto |
|---------|---------|
| `ui/src/lib/api/admin/adminUsuariosApi.ts` | Modificado |
| `ui/src/pages/admin/AdminUsuariosPage.tsx` | Modificado |
| `ui/src/pages/admin/AdminUsuariosPage.test.tsx` | Modificado |

## Riesgos

| Riesgo | Prob. | Mitigación |
|--------|-------|------------|
| Catálogo departamentos offline | Baja | Degradación graceful: placeholder + tooltip |
| Bloquear sin confirmación | Media | Confirm dialog antes de ejecutar |

## Rollback

Revertir cambios en los 3 archivos. No hay migraciones, BD ni schemas. `git revert` limpio.

## Dependencias

- `GET /catalogos/departamentos` → ya existe, tipado como `DepartamentoResumen[]`

## Criterios de éxito

- [ ] RUT en creación (input obligatorio) y en tabla (columna)
- [ ] Filtros actualizan grilla vía query params
- [ ] Selector de departamento poblado desde API
- [ ] Acción "Bloquear" ejecuta `PUT .../bloquear` con feedback
- [ ] Tests existentes pasan; sin cambios en backend ni BD
