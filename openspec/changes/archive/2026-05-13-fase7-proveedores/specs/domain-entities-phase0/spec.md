# Delta for Domain Entities Phase 0

## MODIFIED Requirements

### Requirement: Proveedor Entity (REQ-ENT-MOD-01)

The system MUST provide a Proveedor entity using a Rut value object (modulo-11 validated) instead of a raw string. Entity SHALL expose: Rut (Rut VO), RazónSocial, Giro, Dirección, Teléfono, Email, Contacto, Estado (Activo/Inactivo). Static `Crear()` factory SHALL set Estado=Activo. RUT MUST be unique at database level via unique constraint.
(Previously: Proveedor entity stored RUT as raw string without domain-level modulo-11 validation. Rut value object was not part of the domain model.)

#### Scenario: Create via factory with Rut VO

- GIVEN a valid Rut value object "12345678-5", razónSocial "Acme SA", and giro "Construcción"
- WHEN `Proveedor.Crear(rut, "Acme SA", "Construcción")` is called
- THEN a new Proveedor is created with Estado=Activo, CreadoEn=UTC now

#### Scenario: Activate proveedor

- GIVEN an inactive Proveedor
- WHEN `Activar()` is called
- THEN Estado changes to Activo

#### Scenario: Deactivate proveedor

- GIVEN an active Proveedor
- WHEN `Desactivar()` is called
- THEN Estado changes to Inactivo

#### Scenario: Duplicate RUT rejected

- GIVEN a Proveedor with RUT "11111111-1" already persisted
- WHEN another Proveedor with the same RUT is saved
- THEN the database unique constraint prevents creation

#### Scenario: Invalid RUT rejected at domain level

- GIVEN a RUT with incorrect modulo-11 checksum
- WHEN `Rut.Create("12345678-9")` is called
- THEN a domain validation error is raised before persistence
