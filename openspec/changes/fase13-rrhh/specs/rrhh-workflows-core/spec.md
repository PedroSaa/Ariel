# RRHH Workflows Core Specification

## Purpose

Define the MVP record lifecycle for RRHH workflows: permisos, ausencias, horas extras, licencias, and liquidaciones foundations.

## Requirements

### Requirement: Shared RRHH record lifecycle

The system MUST support a shared lifecycle for RRHH records with draft, pending review, approved, rejected, and cancelled states.

#### Scenario: Create and submit a record
- GIVEN a user starts a new RRHH record
- WHEN the user saves it as a draft and then submits it
- THEN the record is persisted
- AND its state becomes pending review

#### Scenario: Approve or reject a record
- GIVEN a pending RRHH record
- WHEN an authorized reviewer approves it
- THEN the state becomes approved
- WHEN the reviewer rejects it
- THEN the state becomes rejected

### Requirement: Workflow foundations by module

The system MUST provide MVP list/detail/create entry points for permisos, ausencias, horas extras, and licencias, and MUST provide list/detail foundations for liquidaciones.

#### Scenario: Open a workflow detail
- GIVEN an existing RRHH record
- WHEN the user opens its detail view
- THEN the record state and audit trail are visible
- AND available actions match the current state

#### Scenario: Liquidaciones remain foundational
- GIVEN a liquidación record exists
- WHEN the user opens its detail view
- THEN the record can be reviewed in list/detail form
- AND payroll calculation and external settlement handling remain deferred

### Requirement: Deferred operational scope

The system MUST defer payroll integrations, reporting, automated notifications, and employee master-data administration.

#### Scenario: Deferred scope is not exposed
- GIVEN an RRHH user is using the MVP
- WHEN they look for deferred operational features
- THEN those features are not available as part of the MVP
