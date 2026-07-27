# Apply Progress: Fase9 Email Corporativo

## Mode

- Implementation mode: Standard
- Artifact store: Hybrid
- Delivery: auto-chain
- Chain strategy: feature-branch-chain
- Current PR boundary: PR4 API Controller (`feat/fase9-email-api`) from `feat/fase9-email-app`

## Completed Tasks (cumulative)

### Phase 1: Domain + Contracts
- [x] 1.1 Created `EmailCuenta`, `EmailMensaje`, `EmailClassificationRule`, and `EmailPollingLog` domain entities with lifecycle methods, provenance fields, protected credential reference field, duplicate identity guard, classification metadata, and polling audit counters.
- [x] 1.2 Created email lifecycle/protocol/rule enums: `EstadoEmailCuenta`, `ProtocoloEmail`, `EstadoEmailMensaje`, `TipoReglaEmail`.
- [x] 1.3 Created domain contracts `IEmailClientService`, `IEmailRepository`, `IEmailClassificationService` plus records `EmailInboxItem`, `EmailAttachmentData`, `EmailConnectionResult`, and `EmailClassificationResult`.
- [x] 1.4 Added domain tests for account active/inactive/error state, message duplicate identity and status transitions, rule ordering/activation, and polling log completion guards.

### Phase 2: Infrastructure + EF + Polling
- [x] 2.1 Added EF configurations for `EmailCuenta`, `EmailMensaje`, `EmailClassificationRule`, and `EmailPollingLog`; registered DbSets and migration `AddEmailCorporate` with unique `(cuenta_id, message_id)`.
- [x] 2.2 Added `EmailRepository` for account, message, rule, and polling-log persistence with idempotent duplicate message import.
- [x] 2.3 Added `EmailClassificationService`, `StubEmailClientService`, and a MailKit-compatible `EmailClientService` seam selected by `Email:StubMode` without adding a hard MailKit package in this slice.
- [x] 2.4 Added `EmailPollingService` with configurable disabled-by-default polling, retry/backoff, polling logs, and idempotent unread-message import; wired DI registrations.
- [x] 2.5 Added infrastructure tests for classification first-match/fallback, stub client contract, repository idempotency/rules/logs, and polling import/retry behavior.

### Phase 3: Application CQRS + Validators
- [x] 3.1 Created DTOs: `EmailCuentaDto`, `EmailCuentaListItemDto`, `EmailMensajeDto`, `EmailClassificationRuleDto`, `EmailPollingLogDto`, `EmailInboxItemDto`, `PaginatedEmailResponse<T>`, `ProcessEmailMensajeAttachmentDto`.
- [x] 3.2 Created CQRS commands and queries for account CRUD, inbox, poll, messages, process, and logs.
- [x] 3.3 Added FluentValidation validators co-located with each command/query.
- [x] 3.4 Added application tests for unread listing, inactive/unreachable blocking, idempotent import, first-rule/fallback MEMO, document creation, and attachment rejection.

### Phase 4: API Controller (this batch)
- [x] 4.1 Created `api/DocFlow.Api/Controllers/EmailController.cs` with 11 endpoints:
  - `GET /api/email/cuentas` — list accounts (optional `incluirInactivas`)
  - `GET /api/email/cuentas/{id}` — get account by id (404 if not found)
  - `POST /api/email/cuentas` — create account (201 created, 400 on validation)
  - `PUT /api/email/cuentas/{id}` — update account (200/400/404)
  - `POST /api/email/cuentas/{id}/toggle` — activate/deactivate (200/404)
  - `POST /api/email/cuentas/{id}/test` — test connection (200/404)
  - `GET /api/email/cuentas/{id}/bandeja` — unread inbox (200/400/404)
  - `POST /api/email/cuentas/{id}/poll` — poll and import (200/400/404)
  - `GET /api/email/mensajes` — paginated messages with filters (200)
  - `POST /api/email/mensajes/{id}/process` — convert to document (200/400/404)
  - `GET /api/email/polling-logs` — paginated polling logs (200)
  - Follows DocDigitalController pattern: thin controller, MediatR delegation, `GetCurrentUserId()`, error handling per convention.
  - Controller-level request DTOs: `CreateEmailCuentaRequest`, `UpdateEmailCuentaRequest`, `ToggleEmailCuentaRequest`.
- [x] 4.2 Added `api/DocFlow.Api.Tests/Controllers/EmailControllerTests.cs` with 16 tests:
  - `ListCuentas_Should_Return_200_With_Accounts`
  - `GetCuenta_Should_Return_200_With_Account`
  - `GetCuenta_Should_Return_404_When_NotFound`
  - `CreateCuenta_Should_Return_201` — verifies `CreatedAtAction` with `nameof(GetCuenta)` and route values
  - `CreateCuenta_Should_Return_400_When_ValidationFails`
  - `UpdateCuenta_Should_Return_200`
  - `UpdateCuenta_Should_Return_400_When_ValidationFails`
  - `UpdateCuenta_Should_Return_404_When_NotFound`
  - `ToggleCuenta_Should_Return_200`
  - `ToggleCuenta_Should_Return_404_When_NotFound`
  - `TestCuentaConnection_Should_Return_200`
  - `GetBandeja_Should_Return_200_With_Inbox`
  - `GetBandeja_Should_Return_400_When_Inactive`
  - `PollCuenta_Should_Return_200`
  - `PollCuenta_Should_Return_404_When_NotFound`
  - `ListMensajes_Should_Return_200_With_Paginated_Results`
  - `ProcessMensaje_Should_Return_200`
  - `ProcessMensaje_Should_Return_404_When_NotFound`
  - `ListPollingLogs_Should_Return_200`
  - Follows DocDigitalControllerTests pattern: FluentAssertions, mocked IMediator, ControllerContext with ClaimsPrincipal.

## Verification Notes

- Tests follow the existing xUnit + Moq + FluentAssertions pattern from DocDigitalControllerTests.
- Tests are not executed per project instruction (no `dotnet test` / `dotnet build` during apply phase).

## Deviations from Design

None — implementation matches design. The controller follows the exact DocDigitalController pattern.

- Endpoint naming: `GetCuentas`, `GetCuenta`, `CreateCuenta`, `UpdateCuenta`, `ToggleCuenta`, `TestCuentaConnection`, `GetBandeja`, `PollCuenta`, `ListMensajes`, `ProcessMensaje`, `ListPollingLogs`.
- CreatedAtAction on POST CreateCuenta points to `nameof(GetCuenta)` with `{ id = result.Id }`.
- InvalidOperationException from bandeja and poll endpoints mapped to 400 BadRequest per task spec.
- ListEmailMensajes endpoint parses `estado` query string to `EstadoEmailMensaje?` via `Enum.TryParse`.

### Phase 5: Frontend Page + Hooks (this batch)

- [x] 5.1 Created `ui/src/types/email.ts` (all DTOs, request types, pagination) + `ui/src/lib/api/email.ts` (11 typed API functions using http instance with `/email/` prefix) + `ui/src/hooks/useEmail.ts` (TanStack Query hooks with query keys prefixed `['email', ...]`, pagination/filter state management, mutations with invalidation).

- [x] 5.2 Created `ui/src/pages/EmailPage.tsx` with 4 sections:
  - **Cuentas de Correo**: DataGrid (nombre, host, protocolo, activa badge, ultimaVerificacion) + Test/Toggle actions per row + "Nueva Cuenta" button opening modal
  - **Bandeja de Entrada**: DataGrid (from, subject, receivedAt, hasAttachments badge), visible when cuenta row is clicked, "Poll Now" button
  - **Mensajes Importados**: Filters (cuentaId dropdown, estado dropdown) + DataGrid (from, subject, estado badge, receivedAt) + "Procesar" action per row + Pagination
  - **Historial de Polling**: Filter (cuentaId dropdown) + DataGrid (cuenta, startedAt, finishedAt, receivedCount, processedCount, errorCount) + Pagination
  - Create Cuenta Modal with form fields: nombre, host, puerto, secure checkbox, protocolo select, username, password
  - Follows DocDigitalPage pattern: useCallback handlers, AlertToast for notifications, try/catch error handling

- [x] 5.3 Modified `ui/src/routes/index.tsx` to add lazy import for EmailPage and route `{ path: 'email', ... }` under ProtectedRoute/AppLayout. Created `ui/src/pages/EmailPage.test.tsx` with 13 tests:
  - renders page title, all four sections
  - shows cuentas after loading, Activa/Inactiva badges, action buttons per row
  - empty message when no cuentas
  - error message when API fails
  - opens create cuenta modal, creates cuenta on form submit
  - shows bandeja section when cuenta selected, Poll Now button visible
  - inactive accounts toggle checkbox
  - filters mensajes by estado

## Verification Notes

- Follows DocDigitalPage/Proveedores pattern for hooks, API module, and page structure.
- Axios instance prefixes `/api`, so API paths use `/email/...` syntax.
- Tests follow Vitest + Testing Library + userEvent pattern from DocDigitalPage.test.tsx.
- Tests are not executed per project instruction (no test run during apply phase).

## Deviations from Design

None — implementation matches design. EmailPage follows DocDigitalPage section pattern with account management, inbox, messages, and polling logs as specified.

## Remaining Tasks

All tasks complete. Ready for verification and PR.
