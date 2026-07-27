# Delta for admin-departamentos

## ADDED Requirements

### Requirement: Audit on EliminarDepartamento

`EliminarDepartamentoCommandHandler` MUST inject `IAuditoriaRepository` and `ICurrentUser`. On successful deletion, it MUST write a `RegistroAuditoria` entry with Accion="EliminarDepartamento", Entidad="Departamento", EntidadId={id}, UsuarioId={authenticated admin ID}.

#### Scenario: Successful delete writes audit
- GIVEN a department with 0 users
- WHEN the handler deletes successfully
- THEN a `RegistroAuditoria` entry is written: Accion="EliminarDepartamento", Entidad="Departamento", UsuarioId={authenticated admin ID}

#### Scenario: Delete rejected by business rule skips audit
- GIVEN a department has 1+ assigned users
- WHEN the handler throws ConflictException
- THEN `IAuditoriaRepository.AddAsync` is NOT called

#### Scenario: Delete non-existent skips audit
- GIVEN a department ID does not exist
- WHEN the handler throws KeyNotFoundException
- THEN `IAuditoriaRepository.AddAsync` is NOT called
