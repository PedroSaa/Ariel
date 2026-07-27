# RRHH Time Attendance Specification

## Purpose

Record the MVP decision for control horario and marcaje.

## Requirements

### Requirement: Control horario is deferred from MVP

The system MUST NOT expose control horario or marcaje as an MVP capability for `fase13-rrhh`.

#### Scenario: Marcaje is not available
- GIVEN an authorized RRHH user
- WHEN they search the RRHH shell for marcaje features
- THEN no MVP entry point is shown

#### Scenario: No MVP workflow exists
- GIVEN the user tries to reach a marcaje surface directly
- WHEN the request is made
- THEN the product does not present marcaje as part of this MVP

### Requirement: Future-ready namespace

The system SHOULD keep the time-attendance area available for a later change without making it part of the MVP contract.

#### Scenario: Later delivery can reuse the slot
- GIVEN a future RRHH increment
- WHEN control horario is revisited
- THEN the deferred scope can be added without changing the MVP RRHH foundations
