# Expediente Management Specification

## Purpose

CRUD and lifecycle management for expedientes (case files) grouping documents, milestones (hitos), tasks, audit log (bitácora), and change history. Excludes: sharing, cross-expediente references, 9 specialized workflows.

## Requirements

| # | Requirement | Strength | Endpoint |
|---|------------|----------|----------|
| 01 | Create Expediente | MUST | POST /api/expedientes |
| 02 | Get Expediente detail | MUST | GET /api/expedientes/{id} |
| 03 | List with search + pagination | MUST | GET /api/expedientes |
| 04 | Update Expediente | MUST | PUT /api/expedientes/{id} |
| 05 | Add/Remove documents | MUST | POST/DELETE /api/expedientes/{id}/documentos |
| 06 | Hito management | MUST | GET/POST /api/expedientes/{id}/hitos |
| 07 | Tree view | MUST | GET /api/expedientes/{id}/tree |
| 08 | Bitácora + historial | MUST | GET /api/expedientes/{id}/bitacora |
| 09 | Frontend list page | MUST | /expedientes |
| 10 | Frontend detail page | MUST | /expedientes/{id} |

### Requirement: Create Expediente (REQ-01)

The system MUST create expedientes with auto-set estado=Pendiente, fechaCreacion, and usuarioCreador. Nombre SHALL be unique within scope.

#### Scenario: Create with valid data

- GIVEN authenticated user with expediente creation permissions
- WHEN POST /api/expedientes with nombre, descripcion
- THEN returns 201 with the created Expediente, estado=Pendiente, id=Guid

#### Scenario: Create with duplicate nombre

- GIVEN an existing expediente with nombre "Caso-2026-001"
- WHEN creating another with the same nombre
- THEN returns 409 Conflict

### Requirement: List Expedientes (REQ-03)

The system MUST support search by nombre/descripcion (full-text), filter by estado, paginate (default 20), and sort by fechaCreacion or nombre.

#### Scenario: Search by partial nombre

- GIVEN expedientes "Caso-Alpha" and "Caso-Beta"
- WHEN GET /api/expedientes?q=Caso
- THEN both are returned. Pagination metadata includes totalCount, page, pageSize.

### Requirement: Tree View (REQ-07)

The system MUST return a hierarchical document tree using a flat `parentId` model within an expediente. Leaf nodes are Documentos; branch nodes are Hitos.

#### Scenario: Tree with nested hitos

- GIVEN expediente with Hito "Fase 1" containing 2 documents, and 1 ungrouped document
- WHEN GET /api/expedientes/{id}/tree
- THEN returns tree: root → [Hito{Fase1→[DocA,DocB]}, DocC]

### Requirement: Bitácora and Historial (REQ-08)

The system MUST provide an append-only bitácora (action log) and a separate historial (field-level change tracking). Both endpoints SHALL accept date range filters.

#### Scenario: Action logged to bitácora

- GIVEN expediente state changes from Pendiente to EnProceso
- WHEN GET /api/expedientes/{id}/bitacora
- THEN a "CambioEstado" entry appears with user, timestamp, and detail

#### Scenario: Field change in historial

- GIVEN expediente descripcion is updated
- WHEN GET /api/expedientes/{id}/historial
- THEN entry shows campo=Descripcion, valorAnterior, valorNuevo, user, timestamp

### Requirement: ExpedientesPage UI (REQ-09)

The frontend MUST render a DataGrid with search bar, estado filter chips, pagination, and row-click navigation to detail.

### Requirement: ExpedienteDetailPage UI (REQ-10)

The frontend MUST render a tabbed detail page with: Info (edit form), Documentos (tree + link/unlink), Hitos (list + create/complete), Tareas (kanban-style list), Bitácora (timeline), Historial (table with filters).
