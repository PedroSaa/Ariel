# Delta for claveunica-oidc

## ADDED Requirements

### Requirement: ClaveUnicaId Storage on User Resolution

When ClaveÚnica callback resolves or creates a Usuario, the system MUST store the `sub` claim from the id_token as `Usuario.ClaveUnicaId`. This enables linking the ClaveÚnica identity across sessions.
(Previously: users were resolved by RUT only; no ClaveUnicaId was stored.)

#### Scenario: Existing user linked with ClaveUnicaId
- GIVEN a Usuario exists with matching RUT
- WHEN ClaveÚnica callback completes successfully
- THEN `Usuario.ClaveUnicaId` is set to the `sub` claim value

#### Scenario: New user created with ClaveUnicaId
- GIVEN no Usuario exists for the RUT
- WHEN ClaveÚnica callback creates a new user
- THEN the new Usuario has `ClaveUnicaId` set from the `sub` claim
