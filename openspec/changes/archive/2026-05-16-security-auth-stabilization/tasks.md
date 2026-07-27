# Tasks: Security & Auth Stabilization

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 2800–3500 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | P1 → P2 → P3 → P4 (sequential) |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Base Branch | Notes |
|------|------|-------------|-------|
| P1 | Foundation (entity, lockout, password policy, hashing, DTOs, migration) | feature/security-auth-stabilization | Heaviest slice — entity changes touch Domain→Api |
| P2 | MFA/TOTP (service, 4 endpoints, login MFA flow, UI) | PR #1 branch | Depends on P1 entity fields (MfaEnabled/MfaSecretKey) |
| P3 | Admin gaps (Roles CRUD, bloqueo, 3 catalog endpoints) | PR #2 branch | Independent of P2, but needs P1 entity work |
| P4 | Observability (5 domain events, audit handlers, real ClaveÚnica OIDC) | PR #3 branch | Event handlers depend on P1 auth flow; OIDC independent |

## Phase 1 — Foundation

- [x] 1.1 `Domain/Entities/Usuario.cs` — add Rut, FailedLoginAttempts, LockedUntil, LastLogin, RefreshTokenHash, MfaEnabled, MfaSecretKey; replace SetRefreshToken with SHA256 hash; add IncrementFailedLogin/ResetFailedLogin/Bloquear methods
- [x] 1.2 `Application/Common/PasswordPolicyValidator.cs` — created shared validator (min 8, upper, lower, digit, special); updated LoginCommandValidator, ChangePasswordValidator, CrearUsuarioCommandValidator, ResetPasswordValidator; frontend Zod schemas updated
- [x] 1.3 `LoginCommand.cs` — lockout (5 fails → UTC+30min), intentosRestantes in error, failed attempts increment/lock, success reset; LoginFailedException created for error DTO
- [x] 1.4 `LoginResultDto.cs` + `UsuarioDto.cs` — added ExpiresIn, IntentosRestantes, nested DepartamentoDto, PermisosDto; updated AuthUserMapper with role→permissions mapping; AuthController returns { error, intentosRestantes }
- [x] 1.5 `CrearUsuarioCommand.cs` — hashes password via IPasswordHasher, added Rut field; `ResetPasswordUsuarioCommand.cs` — hashes password, clears refresh tokens, password policy enforced; `UsuarioAdminDto.cs` — added Rut
- [x] 1.6 Refresh token stored as SHA256 hash via `SetRefreshToken`; `RefreshTokenCommand.cs` compares hash; `UsuarioRepository.GetByRefreshTokenAsync` searches by hash
- [x] 1.7 EF migration (nullable columns for existing rows) — `AddSecurityAuthFields` created (7 new columns, 1 rename, 1 drop)

## Phase 2 — MFA/TOTP

- [x] 2.1 `Infrastructure/Auth/TotpService.cs` — wrap OtpNet, GenerateSecret/ValidateCode with -1,0,+1 window
- [x] 2.2 Create EnableMfaCommand, VerifyMfaCommand, DisableMfaCommand — generate secret, validate code, emit MFAActivado
- [x] 2.3 Create LoginMfaCommand — validate mfaToken (5-min JWT) + TOTP code, issue full JWT
- [x] 2.4 `AuthController.cs` — add POST mfa/enable, /verify, /disable, /login/mfa endpoints
- [x] 2.5 UI: `lib/api/auth.ts` MFA functions; `AuthContext.tsx` requiresMfa/mfaToken flow; `LoginPage.tsx` MFA code step; test: enable→verify→disable cycle

## Phase 3 — Admin Gaps

- [ ] 3.1 `Domain/Entities/Rol.cs` — create entity + EF config + migration (no nullable impact)
- [ ] 3.2 `Api/Controllers/RolesController.cs` — GET/POST/PUT /api/roles with validation; test unique nombre, 201, 409
- [ ] 3.3 `Api/Controllers/CatalogosController.cs` — GET /api/formatos-documento, /estados, /categorias; test auth + data
- [ ] 3.4 Create BloquearUsuarioCommand + PUT /api/admin/usuarios/{id}/bloquear endpoint; test spec scenario

## Phase 4 — Observability

- [ ] 4.1 Create 5 domain event records (INotification): UsuarioAutenticado, UsuarioBloqueado, MFAActivado, SesionCerrada, RefreshTokenRotado
- [ ] 4.2 Create 5 INotificationHandlers in `Application/Auth/EventHandlers/` — each writes to IAuditoriaRepository per spec mapping
- [ ] 4.3 Replace stub ClaveUnicaService — HttpClient POST to token endpoint, JWKS validation, map RUT_UNICO→Rut
- [ ] 4.4 Update ClaveUnicaController callback — resolve/create Usuario by Rut via IUsuarioRepository.GetByRutAsync, issue real JWT
- [ ] 4.5 Wire DI: domain event handlers, real ClaveUnicaService behind ClaveUnica:Enabled flag; appsettings update
