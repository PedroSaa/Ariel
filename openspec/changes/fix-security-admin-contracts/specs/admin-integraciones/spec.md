# Delta for admin-integraciones

## ADDED Requirements

### Requirement: Route by Service Name

`PUT /api/admin/integraciones/{servicio}` MUST accept a string service name (`docdigital`, `firmagob`, `sii`, `email`, `claveunica`) in addition to the existing GUID route. Backend SHALL resolve the service name to its entity ID. The GUID route MUST remain as an alias.

#### Scenario: Update by service name
- GIVEN an integration with Nombre="DocDigital"
- WHEN `PUT /api/admin/integraciones/docdigital` with `{ baseUrl, activo }`
- THEN 200 + integration updated

#### Scenario: Non-existent service name
- GIVEN no integration matches "nonexistent"
- WHEN `PUT /api/admin/integraciones/nonexistent`
- THEN 404 Not Found

#### Scenario: GUID route still works (alias)
- GIVEN existing GUID-based client
- WHEN `PUT /api/admin/integraciones/{guid}` with valid data
- THEN 200 + integration updated (unchanged behavior)
