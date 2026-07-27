# Marcaje UI Specification

## Purpose

Employee-facing and role-gated UI for standalone `marcajes` MVP. The UI MUST support registration and review flows without becoming a `control-horario` dashboard.

## Requirements

### Requirement: Employee Self-Service Page

The system MUST provide a working `/marcajes` self-service route for authenticated employees. The page SHALL let the employee register `Entrada` or `Salida`, view current-day status, and access today/history content. The page MUST NOT show exports, hours totals, overtime approval, or reporting widgets.

#### Scenario: Self-service page loads
- GIVEN an authenticated employee opens `/marcajes`
- WHEN data finishes loading
- THEN the employee sees mark actions and personal attendance information only

#### Scenario: Loading and empty state
- GIVEN `/marcajes` is loading or the employee has no marks yet
- WHEN the page renders
- THEN it shows a loading state first and an empty state without calculations afterward

### Requirement: Today View

The system MUST expose today information either inside `/marcajes` or through `/marcajes/hoy`. The chosen view SHALL show only the authenticated employee's current-day marks in time order and the latest registration outcome.

#### Scenario: Today list rendered
- GIVEN the employee has marks today
- WHEN the today view is opened
- THEN only today's marks are shown ordered by time

### Requirement: Team Summary View

The system MAY provide a team summary page/view in MVP for `Admin`, `RRHH`, or `Jefatura`. If included, it SHALL be department-based and MUST NOT imply hierarchy, reports, or worked-hours totals. If `RRHH` or `Jefatura` roles are absent, the UI SHALL hide or gate this capability as dependency-driven rather than pretending it is available.

#### Scenario: Privileged summary available
- GIVEN a privileged user with enabled review capability
- WHEN the user opens the team summary view
- THEN the UI shows department-scoped attendance summary data only

#### Scenario: Capability gated by missing roles
- GIVEN the deployment lacks `RRHH` and `Jefatura` role support
- WHEN a non-admin user navigates marcajes
- THEN no review entry point is shown and the dependency is explicit in product scope

### Requirement: Forbidden State

The system MUST render a forbidden state when a user reaches a review route or action without required privileges.

#### Scenario: Forbidden review access
- GIVEN a regular employee tries to access a privileged marcajes view
- WHEN authorization is evaluated
- THEN the UI shows a forbidden state and does not reveal other employees' data
