# User Profile Specification

## Purpose

Self-service profile management for authenticated users: view current information, update name/email, change password.

## Requirements

### Requirement: Profile Endpoint (REQ-11)

`PUT /api/auth/profile` MUST accept `{ nombreCompleto?, email? }` and update the authenticated user's profile. `PUT /api/auth/profile/password` SHALL accept `{ currentPassword, newPassword }` and change the password after verifying the current one.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Update name | Authenticated user with valid Bearer token | `PUT /api/auth/profile { nombreCompleto: "Nuevo Nombre" }` | 200 + updated user object, `Usuario.NombreCompleto` changed |
| Update email | Authenticated user | `PUT /api/auth/profile { email: "nuevo@docflow.cl" }` | 200, email updated |
| Change password | User knows current password | `PUT /api/auth/profile/password { currentPassword, newPassword }` | 200, password hash updated, all refresh tokens invalidated |
| Wrong current password | User provides incorrect currentPassword | `PUT /api/auth/profile/password` | 400 `{ message: "Contraseña actual incorrecta." }` |
| Weak new password | newPassword fails policy (min 8, upper, lower, digit) | `PUT /api/auth/profile/password` | 400 with validation errors |

### Requirement: ProfilePage UI (REQ-12)

The system MUST provide a `/perfil` page showing the authenticated user's info with editable name/email fields and a password change section. It SHALL use form atoms (Button, Input), FormField molecule, Zod validation, and React Hook Form.

#### Scenario: Display current info
- GIVEN an authenticated user navigating to `/perfil`
- WHEN the page loads via `GET /api/auth/me`
- THEN it displays: nombre, email, rut, rol (as Badge), departamento name
- AND the name and email fields are pre-filled and editable

#### Scenario: Update profile
- GIVEN the ProfilePage form with modified name
- WHEN the user clicks "Guardar" and the mutation succeeds
- THEN a success toast is shown, AuthContext state is updated

#### Scenario: Password change form
- GIVEN the password change section
- WHEN the user fills currentPassword + newPassword + confirmPassword
- THEN newPassword MUST match confirmPassword (Zod: refine), pass policy: min 8 chars, 1 upper, 1 lower, 1 digit
- AND on success, all active sessions are invalidated (user must re-login)
