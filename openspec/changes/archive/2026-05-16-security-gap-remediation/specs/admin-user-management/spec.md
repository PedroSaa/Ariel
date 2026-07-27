# Delta para admin-user-management

## MODIFIED Requirements

### Requirement: Admin Endpoints (REQ-13)

The system MUST expose admin user maintenance through routes under `/api/admin/usuarios`. Rut SHALL be included in create payload; `email` SHALL remain non-updatable. Password policy from REQ-11 MUST be enforced on create and reset-password. The `CrearUsuarioRequest` DTO DEBE incluir `rut` como `string?` — el campo `rut` en el body JSON es OBLIGATORIO para el contrato create.

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/admin/usuarios?page&pageSize&rol&departamentoId&activo` | List users (paginated, filterable) returning `{ items, total, page, totalPaginas }` |
| GET | `/api/admin/usuarios/{id}` | Get user by ID |
| POST | `/api/admin/usuarios` | Create user with `{ nombre, email, rut, rol, departamentoId, password }` |
| PUT | `/api/admin/usuarios/{id}` | Update user (nombre, rol, departamentoId) |
| PUT | `/api/admin/usuarios/{id}/activar` | Activate user |
| PUT | `/api/admin/usuarios/{id}/desactivar` | Deactivate user |
| POST | `/api/admin/usuarios/{id}/reset-password` | Admin sets new password |
| PUT | `/api/admin/usuarios/{id}/bloquear` | Block user account |

(Previously: el texto indicaba "Rut SHALL be included" pero sin especificar que el DTO `CrearUsuarioRequest` DEBE exponer `rut` como campo del contrato JSON)

#### Scenario: Create user con rut en request contract
- GIVEN admin envía `POST /api/admin/usuarios` con body `{ nombre: "Juan", email: "j@test.cl", rut: "123456789", rol: "Operador", departamentoId: 1, password: "Secure@123" }`
- WHEN handler recibe `CrearUsuarioRequest`
- THEN `CrearUsuarioRequest.Rut` NO es null; `rut` se persiste en `Usuario.Rut`

#### Scenario: Create user sin rut es válido (opcional)
- GIVEN admin envía `POST /api/admin/usuarios` sin campo `rut`
- WHEN handler recibe `CrearUsuarioRequest`
- THEN `CrearUsuarioRequest.Rut` es null; usuario se crea sin RUT (campo opcional)

#### Scenario: Create duplicate rut → 409
- GIVEN existe usuario con mismo rut
- WHEN `POST /api/admin/usuarios`
- THEN 409 Conflict

#### Scenario: Bloqueo manual emite evento
- GIVEN admin bloquea usuario activo
- WHEN `PUT /api/admin/usuarios/{id}/bloquear`
- THEN `BloquearUsuarioCommandHandler` publica `UsuarioBloqueado` con `origen="manual"` (ver REQ-12)
