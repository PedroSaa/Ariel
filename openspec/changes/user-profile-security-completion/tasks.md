# Tasks: Completar perfil y autogestión MFA

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~160-200 |
| 400-line budget risk | Low |
| Chained PRs recommended | No |
| Suggested split | Single PR |
| Delivery strategy | single-pr |
| Chain strategy | size-exception |

Decision needed before apply: No
Chained PRs recommended: No
Chain strategy: size-exception
400-line budget risk: Low

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | User profile + MFA self-service | PR 1 | Single PR ~160-200 lines; backend DTO, DisableMfa command, frontend nav + MFA section + tests |

## Phase 1: Foundation — DTO + Types + Nav

- [x] 1.1 Add `bool MfaEnabled` to `UsuarioDto` record in `api/DocFlow.Application/Auth/DTOs/UsuarioDto.cs`
- [x] 1.2 Map `usuario.MfaEnabled` in `AuthUserMapper.ToDto` at `api/DocFlow.Application/Auth/DTOs/AuthUserMapper.cs`
- [x] 1.3 Add `mfaEnabled?: boolean` to `User` interface in `ui/src/types/auth.ts`
- [x] 1.4 Add `/perfil` nav link to `baseNavItems` in `ui/src/components/templates/AppLayout.tsx`

## Phase 2: Core — DisableMfa password + MFA Section UI

- [x] 2.1 Add `string CurrentPassword` to `DisableMfaCommand` + validate against user's password hash in handler; add error response for wrong/missing password
- [x] 2.2 Implement MFA section in `ui/src/pages/ProfilePage.tsx`: enable flow (POST `/api/auth/mfa/enable` → QR render → POST `/api/auth/mfa/verify`) + disable flow (modal with password input → POST `/api/auth/mfa/disable`)

## Phase 3: Testing

- [x] 3.1 Backend: Verify `UsuarioDto` serialization includes `MfaEnabled`
- [x] 3.2 Backend: Test `DisableMfaCommand` rejects wrong/missing `currentPassword` (REQ-13 scenarios 4-5)
- [x] 3.3 Frontend: Test MFA enable flow — QR renders after click, valid code gets 200, invalid code shows error (REQ-13 scenarios 1-3)
- [x] 3.4 Frontend: Test MFA disable flow — modal opens, correct password disables, wrong password shows error (REQ-13 scenarios 4-5)
- [x] 3.5 Frontend: Test MFA badge renders "Activado"/"Desactivado" based on `user.mfaEnabled`

## Phase 4: Documentation

- [x] 4.1 Merge REQ-13 delta into `openspec/specs/user-profile/spec.md`
