# Catalog Extensions Specification

## Purpose

Read-only GET endpoints for system catalogs (formatos-documento, estados, categorias). Enables dynamic dropdown/select populations in the UI without hardcoded enums.

## Requirements

### Requirement: List Formatos de Documento

`GET /api/catalogos/formatos-documento` MUST return all document format types. Requires authentication (any role).

#### Scenario: List formatos
- GIVEN 4 formatos exist (e.g. PDF, Word, Excel, Imagen)
- WHEN GET /api/catalogos/formatos-documento
- THEN 200 + `[{ id, nombre, descripcion? }]` sorted by nombre

#### Scenario: Empty formatos
- GIVEN no formatos configured
- WHEN GET /api/catalogos/formatos-documento
- THEN 200 + `[]`

### Requirement: List Estados

`GET /api/catalogos/estados` MUST return all workflow/status states. Requires authentication (any role).

#### Scenario: List estados
- GIVEN 3 estados exist (e.g. Pendiente, Aprobado, Rechazado)
- WHEN GET /api/catalogos/estados
- THEN 200 + `[{ id, nombre }]` sorted by nombre

### Requirement: List Categorias

`GET /api/catalogos/categorias` MUST return all document categories. Requires authentication (any role).

#### Scenario: List categorias
- GIVEN 3 categorias exist (e.g. Factura, Boleta, Contrato)
- WHEN GET /api/catalogos/categorias
- THEN 200 + `[{ id, nombre, departamentoId? }]` sorted by nombre

### Requirement: Unauthenticated Access

All catalog endpoints MUST require a valid Bearer token. Administrative role restriction is NOT required — any authenticated user MAY access catalogs.

#### Scenario: Valid token returns data
- GIVEN authenticated user (any role)
- WHEN GET /api/catalogos/formatos-documento
- THEN 200 with data

#### Scenario: No token returns 401
- GIVEN no Bearer token
- WHEN GET /api/catalogos/formatos-documento
- THEN 401 Unauthorized
