# RRHH RBAC Extension Specification

## Purpose

Expand authorization so RRHH users can reach the new back-office surfaces safely.

## Requirements

### Requirement: RRHH role access

The system MUST add RRHH and Jefatura as first-class roles for the RRHH MVP.

#### Scenario: RRHH role accesses RRHH
- GIVEN an authenticated user with role RRHH
- WHEN they access `/rrhh` or RRHH APIs
- THEN access is allowed

#### Scenario: Jefatura role accesses RRHH
- GIVEN an authenticated user with role Jefatura
- WHEN they access `/rrhh` or RRHH APIs
- THEN access is allowed

### Requirement: Authorization boundaries

The system MUST deny RRHH surfaces to users without RRHH access.

#### Scenario: Unauthorized role is blocked
- GIVEN an authenticated user with a non-RRHH role
- WHEN they access the RRHH shell or RRHH APIs
- THEN the request is forbidden or redirected by the app guard pattern

#### Scenario: Guarded navigation remains safe
- GIVEN the sidebar or route tree is rendered
- WHEN the current user lacks RRHH access
- THEN RRHH navigation is hidden or disabled
