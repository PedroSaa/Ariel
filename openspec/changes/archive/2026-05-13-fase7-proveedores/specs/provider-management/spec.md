# provider-management Specification

## Purpose

CRUD and search endpoints for Proveedor entities with Rut value object validation (modulo-11), activate/deactivate lifecycle, and pagination. Inactive providers hidden by default.

## Requirements

| REQ | Endpoint | Method | Behavior | Scenarios |
|-----|----------|--------|----------|-----------|
| PRV-01 | Rut VO | — | Validate Chilean RUT via modulo-11. Normalize input (strip dots, uppercase K). MUST reject invalid checksums. | 1. Valid: "12.345.678-5" → "12345678-5" 2. Invalid checksum → error 3. Verifier 10 → "K" |
| PRV-02 | /api/proveedores | POST | Create with validated unique RUT. Return 201 + proveedor. Estado=Activo by default. | 1. Valid body → 201 2. Duplicate RUT → 409 Conflict 3. Invalid RUT → 400 Bad Request 4. Missing required field → 400 |
| PRV-03 | /api/proveedores/{id} | PUT | Update mutable fields (nombre, giro, dirección, teléfono, email, contacto). RUT SHALL be immutable — reject or ignore changes. | 1. Valid update → 200 2. RUT changed → 400 3. Not found → 404 |
| PRV-04 | /api/proveedores/{id}/activar | PUT | Set Estado=Activo. Idempotent (already active → 200). | 1. Inactive → Activo, 200 2. Already active → 200 no-op 3. Not found → 404 |
| PRV-04b | /api/proveedores/{id}/desactivar | PUT | Set Estado=Inactivo. Idempotent. | 1. Active → Inactivo, 200 2. Already inactive → 200 no-op 3. Not found → 404 |
| PRV-05 | /api/proveedores | GET | Paginated list. `?page=&pageSize=` (default: 1, 20). Inactive hidden by default. `?incluirInactivos=true` to show all. | 1. Default returns active only 2. With flag returns all 3. Empty → 200, [] 4. Page out of range → 200, [] |
| PRV-06 | /api/proveedores/{id} | GET | Single proveedor detail. 404 if not found. | 1. Found → 200 + full detail 2. Not found → 404 |
| PRV-07 | /api/proveedores | GET | Search by `?search=` (partial match on nombre, RUT, or giro). Paginated. Case-insensitive. | 1. Partial "ac" matches "Acme", "Aceros" 2. RUT fragment "12345" matches "12345678-5" 3. No results → 200, [] |
