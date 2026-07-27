# RRHH Shell Specification

## Purpose

Deliver the intranet RRHH entry point, shared back-office frame, and navigation for the MVP.

## Requirements

### Requirement: RRHH entry and shell

The system MUST expose `/rrhh` for authorized back-office users and render a consistent RRHH shell with shared navigation, dashboard frame, and empty states.

#### Scenario: Authorized user opens RRHH
- GIVEN an authenticated user with RRHH access
- WHEN they navigate to `/rrhh`
- THEN the RRHH shell renders successfully
- AND the shared dashboard frame is visible

#### Scenario: Unauthorized user is blocked
- GIVEN an authenticated user without RRHH access
- WHEN they navigate to `/rrhh`
- THEN access is denied or redirected according to the app guard pattern

### Requirement: Core RRHH surfaces

The system MUST provide shell navigation to permisos, ausencias, horas extras, licencias, and liquidaciones.

#### Scenario: Navigate to a workflow surface
- GIVEN the RRHH shell is open
- WHEN the user selects one workflow surface
- THEN the matching page loads within the RRHH frame
- AND empty states are shown when there is no data

### Requirement: Deferred MVP surfaces

The system MUST NOT include payroll integrations, reports, notifications, or employee master-data admin in the MVP.

#### Scenario: Deferred feature requested
- GIVEN a deferred RRHH surface is requested
- WHEN the user looks for it in the MVP shell
- THEN it is not presented as an available RRHH feature
