# Proposal: Módulo 10 — Proveedores

## Intent

Implement provider management with ChileProveedor verification. Greenfield module — no Proveedor code exists.

## Scope

### In Scope
- CRUD Proveedor (RUT único + validación modulo-11)
- Activar/desactivar (toggle, inactivos excluidos de búsqueda)
- ChileProveedor verification (auto-completar datos o warning)
- Búsqueda por nombre, RUT, giro
- Historial de transacciones (facturas, OC, documentos vinculados)

### Out of Scope
- Mercado Público sync (DEBERÍA — deferred)
- Facturas/órdenes de compra CRUD (módulos propios)

## Capabilities

### New Capabilities
- `proveedores`: CRUD + search + activate/deactivate lifecycle
- `chileproveedor-integration`: External verification with stub (dev) / HTTP (prod)
- `rut-validation`: Chilean RUT value object (modulo 11, format normalization)

### Modified Capabilities
- `domain-entities-phase0`: Add Proveedor entity + EstadoProveedor enum

## Approach

**5 PRs** (Fase 4-6 pattern): Domain → Infrastructure → Application → API → Frontend.

CQRS with MediatR + FluentValidation. ChileProveedor via `IChileProveedorService` (DI swap stub↔HTTP). RUT as domain value object. Search via EF Core `Where()`. Historial as read-only projection joining ProveedorId across Documento, Factura, OrdenCompra.

## Affected Areas

| Area | Impact |
|------|--------|
| `api/DocFlow.Domain/` (Entities, VOs, Enums, Interfaces) | New: Proveedor, Rut, EstadoProveedor, repos + service interfaces |
| `api/DocFlow.Infrastructure/` (Data, Repos, Services) | New: EF config + migration, ProveedorRepository, ChileProveedorService+Stub |
| `api/DocFlow.Application/Proveedores/` | New: Commands, Queries, DTOs |
| `api/DocFlow.Api/Controllers/` | New: ProveedoresController (6 endpoints) |
| `ui/src/` (pages, hooks, api, types) | New: ProveedoresPage, useProveedores, client |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| ChileProveedor API unavailable | Medium | Stub fallback; graceful degradation (warning) |
| RUT modulo-11 edge cases (K digit) | Low | Unit tests for 0→0, K, invalid checksum, format variants |
| Application layer PR exceeds 400 lines | Medium | Split into PR3a (Commands) + PR3b (Queries) |

## Rollback Plan

Migration is additive → rollback drops Proveedor table. Controller/DI isolated → remove registration to disable. Frontend lazy-loaded → no impact if unvisited.

## Dependencies

- ChileProveedor OAuth2 credentials (production); stub suffices for development
- Existing patterns: MediatR, FluentValidation, EF Core, TanStack Query, React Hook Form + Zod

## Success Criteria

- [ ] `POST /api/proveedores` creates with valid RUT, rejects invalid/duplicate
- [ ] `GET /api/proveedores` returns paginated results filterable by nombre/rut/giro
- [ ] `PUT /{id}/activar|desactivar` toggles Estado
- [ ] ChileProveedor auto-completes Razón Social+Giro on match, warns on miss
- [ ] Historial returns facturas + OC + documentos vinculados
- [ ] Frontend: ProveedoresPage with DataGrid, FilterPanel, modal, toggle actions
- [ ] All backend + frontend tests pass
