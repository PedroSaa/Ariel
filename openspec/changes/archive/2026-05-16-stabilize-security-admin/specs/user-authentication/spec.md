# Delta for User Authentication

## MODIFIED Requirements

### Requirement: Login Endpoint (REQ-04)

`POST /api/auth/login` MUST accept `{ email, password }` and return `{ accessToken, refreshToken, user }`. `user` SHALL match `/api/auth/me` and profile responses: `{ id, nombre, email, rut, rol, departamentoId, activo }`. Invalid or inactive credentials MUST return `401` without revealing account state.
(Previously: login did not require contract parity with `/me` and profile responses.)

#### Scenario: Valid login returns canonical session contract
- GIVEN an active user with valid credentials
- WHEN `POST /api/auth/login` succeeds
- THEN the response includes `accessToken`, `refreshToken`, and canonical `user`

#### Scenario: Invalid or inactive login is rejected safely
- GIVEN invalid credentials or an inactive account
- WHEN `POST /api/auth/login` is submitted
- THEN the response is `401` without exposing whether the account exists

### Requirement: /me Endpoint (REQ-05)

`GET /api/auth/me` MUST return `{ id, nombre, email, rut, rol, departamentoId, activo }` and SHALL remain the session source of truth.
(Previously: `/me` parity with login/profile flows was not explicit.)

#### Scenario: Session profile stays canonical
- GIVEN a valid Bearer token
- WHEN `GET /api/auth/me` is requested
- THEN the response returns the canonical authenticated-user shape

#### Scenario: Unauthorized session is rejected
- GIVEN a missing or invalid token
- WHEN `GET /api/auth/me` is requested
- THEN the response is `401 Unauthorized`

### Requirement: Refresh Token Endpoint (REQ-06)

`POST /api/auth/refresh` MUST accept `{ refreshToken }`, rotate one-time tokens, and return `{ accessToken, refreshToken, user }` with the same authenticated-user shape. Expired, replayed, or invalid refresh tokens MUST return `401` and MUST NOT mint replacement tokens.
(Previously: refresh returned only token values.)

#### Scenario: Refresh rotates and preserves session contract
- GIVEN a valid stored refresh token
- WHEN `POST /api/auth/refresh` succeeds
- THEN a new `accessToken`, new `refreshToken`, and canonical `user` are returned

#### Scenario: Replay or expired refresh is denied
- GIVEN a replayed, expired, or invalid refresh token
- WHEN `POST /api/auth/refresh` is requested
- THEN the response is `401` and no new session tokens are issued

### Requirement: Logout Endpoint (REQ-07)

`POST /api/auth/logout` MUST invalidate the active refresh session so later refresh attempts fail. It SHALL keep the same basic RBAC boundary and MUST NOT introduce granular permissions.
(Previously: logout cleared refresh data without defining the post-logout session contract.)

#### Scenario: Logout ends refreshable session
- GIVEN an authenticated user with an active refresh session
- WHEN `POST /api/auth/logout` succeeds
- THEN the refresh session is invalidated

#### Scenario: Logged-out session cannot refresh again
- GIVEN a session that already called logout
- WHEN the old refresh token is sent to `POST /api/auth/refresh`
- THEN the response is `401 Unauthorized`
