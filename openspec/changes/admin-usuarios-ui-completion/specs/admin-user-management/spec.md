# Delta for admin-user-management

## MODIFIED Requirements

### Requirement: UsuariosPage UI (REQ-14)

The system MUST provide a `/admin/usuarios` page with DataGrid displaying **Nombre, Email, RUT, Rol, Departamento, Activo, Acciones**; filter controls for rol (dropdown), departamento (dropdown populated from `/catalogos/departamentos`), and activo (toggle); pagination; and ModalDialog for create/edit with departamento sourced from `/catalogos/departamentos`. The interface MUST expose a **Bloquear** action with confirmation dialog.

(Previously: DataGrid lacked RUT column, filters lacked explicit catalog source, departamento was a plain select without API backing, and bloquear action was absent from UI.)

#### Scenario: List with filters and RUT column

- GIVEN an admin on `/admin/usuarios`
- WHEN page loads
- THEN DataGrid shows columns: **Nombre, Email, RUT, Rol, Departamento, Activo, Acciones**
- WHEN admin selects a rol filter
- THEN list updates to show only users of that rol
- WHEN admin selects a departamento filter
- THEN list updates to show only users of that departamento
- WHEN admin toggles the activo filter
- THEN list updates to show only active/inactive users accordingly

#### Scenario: Create user modal with RUT and departamento catalog

- GIVEN admin clicks "Nuevo Usuario"
- WHEN ModalDialog opens with fields: **nombre, email, RUT (required), rol (Select), departamento (Select populated from `/catalogos/departamentos`)**, password
- THEN on submit, `POST /api/admin/usuarios` is called with RUT in payload; DataGrid refreshes

#### Scenario: Edit user modal with read-only RUT

- GIVEN admin clicks edit icon on a row
- WHEN ModalDialog opens pre-filled (no email field, no password field, **RUT displayed as read-only text**)
- THEN on submit, `PUT /api/admin/usuarios/{id}` is called (RUT excluded from payload); DataGrid refreshes

#### Scenario: Toggle active

- GIVEN a row with Toggle switch
- WHEN admin toggles it off and confirms the dialog
- THEN `PUT /api/admin/usuarios/{id}/desactivar` is called; toggle updates

#### Scenario: Bloquear user with confirmation

- GIVEN a row with a **Bloquear** button
- WHEN admin clicks Bloquear and confirms the dialog
- THEN `PUT /api/admin/usuarios/{id}/bloquear` is called; user's `LockedUntil` is set; DataGrid refreshes
- AND the user cannot authenticate for the lock duration

#### Scenario: Departamento catalog offline degrades gracefully

- GIVEN `/catalogos/departamentos` returns an error or is unreachable
- WHEN admin opens the create/edit modal or loads the filter bar
- THEN the departamento selector shows a placeholder with a tooltip indicating the catalog is unavailable
- AND the form SHALL still be submittable with an empty/null departamento
