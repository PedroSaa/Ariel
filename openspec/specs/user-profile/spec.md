# User Profile Specification

## Purpose

Self-service profile management for authenticated users: view current information (including MFA status), update name/email, change password, and manage MFA.

## Requirements

### Requirement: Profile Endpoint (REQ-11)

`PUT /api/auth/profile` MUST update editable profile fields and return the canonical authenticated-user shape (`{ id, nombre, email, rut, rol, departamentoId, activo }`). `PUT /api/auth/profile/password` MUST verify `currentPassword`, enforce the existing password policy, and invalidate active refresh sessions (and thus the `access_token` cookie, which becomes invalid when the refresh token is cleared). The capability SHALL use this single profile contract only. Requires valid authentication (cookie or Bearer fallback).

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Update name | Authenticated user with valid cookie or Bearer | `PUT /api/auth/profile { nombreCompleto: "Nuevo Nombre" }` | 200 + canonical user shape, `Usuario.NombreCompleto` changed |
| Update email | Authenticated user | `PUT /api/auth/profile { email: "nuevo@docflow.cl" }` | 200, email updated |
| Change password | User knows current password | `PUT /api/auth/profile/password { currentPassword, newPassword }` | 200, password hash updated, all refresh tokens invalidated, access_token cookie becomes invalid on next refresh attempt |
| Wrong current password | User provides incorrect currentPassword | `PUT /api/auth/profile/password` | 400 `{ message: "Contraseña actual incorrecta." }` |
| Weak new password | newPassword fails policy (min 8, upper, lower, digit) | `PUT /api/auth/profile/password` | 400 with validation errors |

### Requirement: ProfilePage UI (REQ-12)

The system MUST expose exactly one authenticated profile surface at `/perfil`, and `/perfil` SHALL be discoverable from the application's primary navigation. Duplicate profile pages or routes MUST NOT remain active. The page MUST display authenticated user information including MFA status (enabled/disabled), and SHALL use the canonical auth/profile contract with form atoms (Button, Input), FormField molecule, Zod validation, and React Hook Form.

#### Scenario: Display current info with MFA status
- GIVEN an authenticated user navigating to `/perfil`
- WHEN the page loads via `GET /api/auth/me`
- THEN it displays: nombre, email, rut, rol (as Badge), departamento name, and MFA status (enabled/disabled Badge)
- AND the name and email fields are pre-filled and editable

#### Scenario: Discoverable navigation
- GIVEN an authenticated user with access to the application sidebar
- WHEN the user views the primary navigation items
- THEN a link to `/perfil` MUST be present, and clicking it navigates to the profile page

#### Scenario: Update profile
- GIVEN the ProfilePage form with modified name
- WHEN the user clicks "Guardar" and the mutation succeeds
- THEN a success toast is shown, AuthContext state is updated

#### Scenario: Password change form
- GIVEN the password change section
- WHEN the user fills currentPassword + newPassword + confirmPassword
- THEN newPassword MUST match confirmPassword (Zod: refine), pass policy: min 8 chars, 1 upper, 1 lower, 1 digit
- AND on success, all active sessions are invalidated (user must re-login)

#### Scenario: Duplicate profile surface is not active
- GIVEN the application routing for authenticated profile access
- WHEN profile navigation is resolved
- THEN only `/perfil` remains active or reachable as the canonical profile surface

### Requirement: MFA Self-Service (REQ-13)

The system MUST allow authenticated users to manage MFA from their profile page. The capability SHALL support viewing current MFA status, enabling MFA via QR code + verification code, and disabling MFA with password confirmation.

| Scenario | GIVEN | WHEN | THEN |
|----------|-------|------|------|
| Enable MFA | Authenticated user with MFA disabled, viewing profile section | Clicks "Activar MFA" and sees QR code | 200, secret generated, QR rendered with `qrcode.react` |
| Verify code (happy) | QR scanned, code entry shown | User enters valid 6-digit code from authenticator app | 200, MFA enabled, badge shows "Activado", success toast |
| Verify code (wrong) | QR scanned, invalid code entered | User submits incorrect 6-digit code | 400 `{ message: "Código inválido." }`, MFA remains off |
| Disable MFA | Authenticated user with MFA enabled | Clicks "Desactivar MFA", confirms with current password | 200, MFA disabled, badge shows "Desactivado" |
| Disable with wrong password | User provides incorrect current password | Submits disable MFA confirmation | 400 `{ message: "Contraseña actual incorrecta." }`, MFA stays enabled |
