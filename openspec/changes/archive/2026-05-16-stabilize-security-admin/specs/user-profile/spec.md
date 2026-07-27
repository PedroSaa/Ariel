# Delta for User Profile

## MODIFIED Requirements

### Requirement: Profile Endpoint (REQ-11)

`PUT /api/auth/profile` MUST update editable profile fields and return the canonical authenticated-user shape. `PUT /api/auth/profile/password` MUST verify `currentPassword`, enforce the existing password policy, and invalidate active refresh sessions. The capability SHALL use this single profile contract only.
(Previously: the single canonical profile contract was not explicit.)

#### Scenario: Profile update returns canonical user
- GIVEN an authenticated user updating name or email
- WHEN `PUT /api/auth/profile` succeeds
- THEN the response returns the canonical authenticated-user shape

#### Scenario: Password change rejects bad current password
- GIVEN an authenticated user with an incorrect `currentPassword`
- WHEN `PUT /api/auth/profile/password` is submitted
- THEN the response is `400` and the password is unchanged

### Requirement: ProfilePage UI (REQ-12)

The system MUST expose exactly one authenticated profile surface at `/perfil`. Duplicate profile pages or routes MUST NOT remain active. The page SHALL use the canonical auth/profile contract.
(Previously: duplicate profile surfaces were not explicitly forbidden.)

#### Scenario: Canonical profile page loads current session data
- GIVEN an authenticated user navigating to `/perfil`
- WHEN the page loads
- THEN it shows the current canonical profile data for that session

#### Scenario: Duplicate profile surface is not active
- GIVEN the application routing for authenticated profile access
- WHEN profile navigation is resolved
- THEN only `/perfil` remains active or reachable as the canonical profile surface
