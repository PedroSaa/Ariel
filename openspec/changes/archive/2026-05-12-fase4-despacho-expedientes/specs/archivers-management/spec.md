# Archivers Management Specification

## Purpose

CRUD and lifecycle management for physical file storage boxes (archivadores) organized by year/month/box, with loan (préstamo) and return (devolución) tracking. Excludes: exportación de inventario.

## Requirements

| # | Requirement | Strength | Endpoint |
|---|------------|----------|----------|
| 11 | CRUD Archivadores | MUST | POST/GET/PUT /api/archivadores |
| 12 | Préstamo recording | MUST | POST /api/archivadores/{id}/prestamo |
| 13 | Devolución | MUST | POST /api/archivadores/{id}/devolucion |
| 14 | Frontend page | MUST | /archivadores |
| 15 | Préstamo tracking | MUST | Embedded in GET /api/archivadores |

### Requirement: CRUD Archivadores (REQ-11)

The system MUST support creating archivadores with anio, mes, caja, descripcion. List SHALL support filter by anio/mes/estado and full-text search on descripcion.

#### Scenario: Create archivador

- GIVEN authenticated user with archivador permissions
- WHEN POST /api/archivadores with anio=2026, mes=3, caja=5, descripcion="RRHH Q1"
- THEN returns 201 with estado=Activo, id=Guid

#### Scenario: List filtered by year

- GIVEN archivadores from 2025 and 2026
- WHEN GET /api/archivadores?anio=2026
- THEN only 2026 archivadores are returned with pagination

#### Scenario: Update description

- GIVEN existing archivador
- WHEN PUT /api/archivadores/{id} with new descripcion
- THEN returns 200 with updated fields

### Requirement: Préstamo Recording (REQ-12)

The system MUST record a préstamo linking an archivador to a user. The archivador estado SHALL change to EnPrestamo. An archivador already on loan MUST reject a second préstamo.

#### Scenario: Successful loan

- GIVEN an Activo archivador and an authenticated user
- WHEN POST /api/archivadores/{id}/prestamo with usuarioPrestatario
- THEN estado changes to EnPrestamo, a Prestamo record is created with fechaPrestamo=UTC now

#### Scenario: Loan rejected when already lent

- GIVEN an archivador already in EnPrestamo state
- WHEN POST /api/archivadores/{id}/prestamo
- THEN returns 409 Conflict with "Archivador ya está en préstamo"

### Requirement: Devolución (REQ-13)

The system MUST record a devolución, setting the active Prestamo's fechaDevolucion and restoring archivador estado to Activo.

#### Scenario: Successful return

- GIVEN an EnPrestamo archivador with an active Prestamo
- WHEN POST /api/archivadores/{id}/devolucion
- THEN estado returns to Activo, active Prestamo fechaDevolucion set to UTC now

#### Scenario: Return on already-returned archivador

- GIVEN an Activo archivador with no active loan
- WHEN POST /api/archivadores/{id}/devolucion
- THEN returns 409 Conflict with "No hay préstamo activo"

### Requirement: Préstamo Tracking (REQ-15)

The system MUST include préstamo history in the archivador detail response. Active loans older than 30 days SHALL be flagged.

#### Scenario: Loan history in detail

- GIVEN archivador with 2 historical préstamos (1 active, 1 returned)
- WHEN GET /api/archivadores/{id}
- THEN response includes prestamos array with usuario, fechas, and vencido flag for loans >30 days

### Requirement: ArchiversPage UI (REQ-14)

The frontend MUST render a DataGrid with año/mes/caja/descripcion/estado columns, filter bar (año, mes, estado), and a detail modal showing documents + loan history with Préstamo/Devolución action buttons.
