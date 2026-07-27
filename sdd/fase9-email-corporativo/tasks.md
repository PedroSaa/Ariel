# Tasks: Fase9 Email Corporativo

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 1,800-2,600 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR 1 Domain → PR 2 Infrastructure → PR 3 Application → PR 4 API → PR 5 Frontend |
| Delivery strategy | auto-chain |
| Chain strategy | feature-branch-chain |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: High
Decision-needed fields: credential protection mechanism; use existing protected configuration/secret-reference pattern, escalate only if absent.

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Domain model/contracts | PR 1 | Base = feature/tracker; includes domain tests. |
| 2 | EF, MailKit/stub, polling | PR 2 | Base = PR 1 branch; no API/UI. |
| 3 | CQRS/validators | PR 3 | Base = PR 2 branch; handlers over interfaces. |
| 4 | REST API | PR 4 | Base = PR 3 branch; controller tests. |
| 5 | React page/hooks | PR 5 | Base = PR 4 branch; UI tests. |

## Phase 1: Domain + Contracts

- [x] 1.1 Create `api/DocFlow.Domain/Entities/EmailCuenta.cs`, `EmailMensaje.cs`, `EmailClassificationRule.cs`, `EmailPollingLog.cs` with lifecycle methods and provenance fields.
- [x] 1.2 Create `api/DocFlow.Domain/Enums/EstadoEmailCuenta.cs`, `ProtocoloEmail.cs`, `EstadoEmailMensaje.cs`, `TipoReglaEmail.cs`.
- [x] 1.3 Create `api/DocFlow.Domain/Interfaces/IEmailClientService.cs`, `IEmailRepository.cs`, `IEmailClassificationService.cs` matching DocDigital interface style.
- [x] 1.4 Add `api/DocFlow.Domain.Tests/Entities/Email*Tests.cs` for inactive accounts, duplicate message identity, rule ordering, and status transitions.

## Phase 2: Infrastructure + EF + Polling

- [x] 2.1 Add `api/DocFlow.Infrastructure/Data/Configurations/Email*.cs`, DbSets in `DocFlowDbContext.cs`, unique `(CuentaId, MessageId)`, and migration `AddEmailCorporate`.
- [x] 2.2 Create `api/DocFlow.Infrastructure/Repositories/EmailRepository.cs` with account, inbox, rule, message, and polling-log persistence.
- [x] 2.3 Create `api/DocFlow.Infrastructure/Services/EmailClientService.cs`, `StubEmailClientService.cs`, and `EmailClassificationService.cs`; add MailKit package/config binding.
- [x] 2.4 Create `api/DocFlow.Infrastructure/BackgroundJobs/EmailPollingService.cs` and wire DI in `DependencyInjection.cs` with polling disabled by default.
- [x] 2.5 Add infrastructure tests for repository idempotency, stub/MailKit adapter contract, classification fallback, retry/backoff, and polling log counts.

## Phase 3: Application CQRS + Validators

- [x] 3.1 Create `api/DocFlow.Application/Email/DTOs/*.cs` with account metadata excluding secrets, inbox items, messages, rules, and logs.
- [x] 3.2 Create account, bandeja, poll, message-list, process, and log commands/queries under `api/DocFlow.Application/Email/**`.
- [x] 3.3 Add FluentValidation validators for account connection fields, protected credentials, pagination, and process requests.
- [x] 3.4 Add application tests for unread listing, inactive/unreachable blocking, idempotent import, first-rule/fallback `MEMO`, document creation, and attachment rejection.

## Phase 4: API Controller

- [x] 4.1 Create `api/DocFlow.Api/Controllers/EmailController.cs` exposing cuentas, test, bandeja, poll, mensajes/process, and polling-logs endpoints.
- [x] 4.2 Add `api/DocFlow.Api.Tests/Controllers/EmailControllerTests.cs` for status codes, DTO shape without secrets, invalid account blocking, and process action dispatch.

## Phase 5: Frontend Page + Hooks

- [x] 5.1 Create `ui/src/types/email.ts`, `ui/src/lib/api/email.ts`, and `ui/src/hooks/useEmail.ts` using Proveedores/DocDigital TanStack Query patterns.
- [x] 5.2 Create `ui/src/pages/EmailPage.tsx` with account panel, inbox preview, messages, polling logs, and process action.
- [x] 5.3 Modify `ui/src/routes/index.tsx` to add the email route; add `ui/src/pages/EmailPage.test.tsx` for render, loading/error states, and process mutation.
