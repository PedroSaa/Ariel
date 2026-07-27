# Design: Interfaz de Admin Usuarios — RUT, filtros, bloquear, departamento

## Technical Approach

Cambios puramente aditivos en 3 archivos del frontend. Sin refactor, sin cambios de backend, sin BD. El contrato API ya está servido; solo exponemos lo que el backend ya devuelve/acepta.

```
adminUsuariosApi.ts ──→ UsuarioAdminDto.rut, CrearUsuarioData.rut, bloquearUsuario()
                              ↓
AdminUsuariosPage.tsx ──→ filter bar + columna RUT + acción bloquear + departamento catalog
                              ↓
AdminUsuariosPage.test.tsx ──→ fixtures con rut + mocks nuevos + escenarios de filtros
```

## Architecture Decisions

### Decision: Fetch departamento catalog con TanStack Query separado

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| Pasar departamentos como prop | Requiere cambiar router/parent | ❌ |
| useQuery local en la page | Simple, cacheable, degradación graceful | ✅ |

**Rationale**: `getDepartamentosCatalogo()` ya existe en `catalogos.ts`. Un `useQuery({ queryKey: ['catalogos', 'departamentos'] })` en la page es cero infraestructura nueva. Si falla, mostramos placeholder con tooltip (spec REQ-14 graceful degradation). El mismo query sirve para el filtro y el selector del form — un solo fetch.

### Decision: Mantener form state con useState (no migrar a RHF)

| Option | Tradeoff | Decisión |
|--------|----------|----------|
| Migrar a React Hook Form | Consistente con AdminRoles/Departamentos, pero toca TODO el form + validación | ❌ |
| useState actual + agregar RUT | Mínimo delta, coherente con el patrón existente en esta page | ✅ |

**Rationale**: La page actualmente usa `formData` con `useState`. Migrar a RHF duplicaría el scope y viola el mandato "no over-refactoring". Agregamos RUT al mismo `formData` y mostramos RUT como texto read-only en edit mode.

### Decision: window.confirm para bloquear (consistente con admin existente)

**Rationale**: `AdminRolesPage` y `AdminDepartamentosPage` usan `window.confirm` para acciones destructivas. No hay un `ConfirmDialog` component reutilizable aún. Usar `window.confirm` mantiene consistencia interna y cero componentes nuevos. Si en el futuro se crea un `ConfirmDialog`, se migra todo junto.

### Decision: Filtros actualizan queryKey para refetch automático

**Rationale**: TanStack Query refetchea cuando cambia la queryKey. Agregar `filters` al key `['admin', 'usuarios', page, filters]` es el patrón más simple y ya se usa en `AdminDepartamentosPage` con `activoFilter`. Los filtros se serializan como query params en `getUsuarios()`.

## Data Flow

```
[Filtros] ──→ state filters ──→ queryKey ──→ getUsuarios(page, pageSize, filters) ──→ GET /admin/usuarios?rol=&departamentoId=&activo=
                                                                                              ↓
                                                                                        DataGrid con RUT column

[Catalogo deptos] ──→ useQuery → GET /catalogos/departamentos ──→ filter <select> + form <select>

[Click Bloquear] ──→ window.confirm ──→ bloquearUsuario(id) ──→ PUT /admin/usuarios/{id}/bloquear ──→ invalidate ──→ refetch grid
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `ui/src/lib/api/admin/adminUsuariosApi.ts` | Modify | +`rut` en DTOs y CrearUsuarioData; +`departamentoId` en params; +`bloquearUsuario()` |
| `ui/src/pages/admin/AdminUsuariosPage.tsx` | Modify | +filter bar arriba de tabla; +columna RUT; +acción bloquear; +selector departamento real; +RUT input en form; +RUT read-only en edit |
| `ui/src/pages/admin/AdminUsuariosPage.test.tsx` | Modify | +`rut` en fixtures; +`bloquearUsuario` mock; +escenarios filtros y RUT |

## Interfaces / Contracts

```typescript
// adminUsuariosApi.ts — cambios

export interface UsuarioAdminDto {
  // ...existing fields
  rut: string;                          // ← NUEVO
}

export interface ListUsuariosParams {
  // ...existing fields
  departamentoId?: string;              // ← NUEVO
}

export interface CrearUsuarioData {
  // ...existing fields
  rut: string;                          // ← NUEVO
}

// NUEVA función
export async function bloquearUsuario(id: string): Promise<void> {
  await http.put(`/admin/usuarios/${id}/bloquear`);
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Unit (api) | `bloquearUsuario()` llama PUT correcto | Spy en `http.put`, mismo patrón que `activarUsuario` test existente |
| Component | Columna RUT se renderiza desde fixture | `screen.getByText('12.345.678-9')` en fixture |
| Component | Filtro departamento poblado desde catálogo | Mock `getDepartamentosCatalogo` → ver `<option>` en select |
| Component | Bloquear con confirm ejecuta mutación | Mock `window.confirm` → `mockResolvedValue(true)` → verificar llamada |
| Component | Bloquear con cancel NO ejecuta | `mockResolvedValue(false)` → verificar NO llamada |
| Component | Catálogo offline muestra placeholder | Mock rechazado → verificar texto placeholder |
| Existing | Tests existentes pasan sin cambios | `vitest run` |

## Workload Estimate

**~150 líneas netas agregadas** entre los 3 archivos. Bien bajo del presupuesto de 400 líneas. Un solo PR.

## Open Questions

- None. Todo resuelto por spec y codebase existente.
