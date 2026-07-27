# Marcaje Registro Specification

## Purpose

Standalone attendance marking MVP for employee self-service and department-scoped review. This spec MUST NOT be interpreted as full `control-horario`.

## Requirements

### Requirement: Marcaje Domain Model

The system MUST define a `Marcaje` entity owned by one employee with `Id`, `EmpleadoId`, `Tipo`, `FechaHora`, `FechaLocal`, `DepartamentoId`, optional `Ubicacion`, `CreadoEn`, and `RegistradoPor`. `TipoMarcaje` MUST contain only `Entrada` and `Salida`. The domain MUST NOT include hour calculation, reporting, exports, or overtime approval.

#### Scenario: Valid enum and minimal fields
- GIVEN the domain model is inspected
- WHEN `TipoMarcaje` is read
- THEN it contains only `Entrada` and `Salida`
- AND `Marcaje` stores employee ownership plus registration timestamp data

### Requirement: Register Mark

The system MUST allow the authenticated employee to register a mark using server-side timestamp. Registration SHALL require an active valid employee identity. The employee MAY only register for self-service in MVP. If duplicate consecutive type policy is enabled, the system MUST reject consecutive `Entrada` or consecutive `Salida` for the same employee.

#### Scenario: Register entrada successfully
- GIVEN an authenticated active employee without a conflicting consecutive mark
- WHEN the employee registers `Entrada`
- THEN a new `Marcaje` is stored with server-side timestamp and employee ownership

#### Scenario: Duplicate consecutive type rejected
- GIVEN duplicate consecutive type policy is enabled and the last mark is `Entrada`
- WHEN the same employee registers another `Entrada`
- THEN the request is rejected with a validation error

#### Scenario: Invalid employee rejected
- GIVEN the authenticated identity does not map to a valid active employee
- WHEN a mark is registered
- THEN the request is rejected as invalid employee

### Requirement: Employee History Queries

The system MUST provide `today` history and paged history for the authenticated employee. `Today` SHALL return only the employee's current local-day marks ordered by time. Paged history SHALL support employee-owned pagination ordered newest first. Empty results MUST return an empty collection, not derived hour calculations.

#### Scenario: Today history available
- GIVEN an employee has marks today and on previous days
- WHEN the employee queries today history
- THEN only today marks are returned in chronological order

#### Scenario: Paged history empty
- GIVEN an employee has no marks in the requested range/page
- WHEN the employee queries paged history
- THEN the response is 200 with empty items and pagination metadata

### Requirement: Department Team Summary and RBAC

The system MUST provide a department-based team summary query only for `Admin`, `RRHH`, or `Jefatura`. In MVP the scope SHALL be filtered by `DepartamentoId` and MUST NOT assume hierarchy or broader attendance analytics. Unauthorized employees MUST NOT review another employee's history. If `RRHH` or `Jefatura` roles are unavailable in the auth model, review capability SHALL be treated as gated dependency and MUST NOT be exposed as generally available.

#### Scenario: Authorized department review
- GIVEN a `Jefatura`, `RRHH`, or `Admin` user with a valid department scope
- WHEN team summary is requested
- THEN only employees in the allowed department scope are returned

#### Scenario: Unauthorized review forbidden
- GIVEN a regular employee or a privileged user outside allowed scope
- WHEN another employee's history or team summary is requested
- THEN the request is rejected as forbidden
