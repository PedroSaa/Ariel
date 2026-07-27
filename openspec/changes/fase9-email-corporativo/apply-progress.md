# Apply Progress: Fase9 Email Corporativo

## Mode

- Implementation mode: Standard
- Artifact store: Hybrid
- Delivery: auto-chain
- Chain strategy: feature-branch-chain
- Current PR boundary: PR3 Application (`feat/fase9-email-app`) from `feat/fase9-email-infra`

## Completed Tasks

- [x] 1.1 Created `EmailCuenta`, `EmailMensaje`, `EmailClassificationRule`, and `EmailPollingLog` domain entities with lifecycle methods, provenance fields, protected credential reference field, duplicate identity guard, classification metadata, and polling audit counters.
- [x] 1.2 Created email lifecycle/protocol/rule enums: `EstadoEmailCuenta`, `ProtocoloEmail`, `EstadoEmailMensaje`, `TipoReglaEmail`.
- [x] 1.3 Created domain contracts `IEmailClientService`, `IEmailRepository`, `IEmailClassificationService` plus records `EmailInboxItem`, `EmailAttachmentData`, `EmailConnectionResult`, and `EmailClassificationResult`.
- [x] 1.4 Added domain tests for account active/inactive/error state, message duplicate identity and status transitions, rule ordering/activation, and polling log completion guards.
- [x] 2.1 Added EF configurations for `EmailCuenta`, `EmailMensaje`, `EmailClassificationRule`, and `EmailPollingLog`; registered DbSets and migration `AddEmailCorporate` with unique `(cuenta_id, message_id)`.
- [x] 2.2 Added `EmailRepository` for account, message, rule, and polling-log persistence with idempotent duplicate message import.
- [x] 2.3 Added `EmailClassificationService`, `StubEmailClientService`, and a MailKit-compatible `EmailClientService` seam selected by `Email:StubMode` without adding a hard MailKit package in this slice.
- [x] 2.4 Added `EmailPollingService` with configurable disabled-by-default polling, retry/backoff, polling logs, and idempotent unread-message import; wired DI registrations.
- [x] 2.5 Added infrastructure tests for classification first-match/fallback, stub client contract, repository idempotency/rules/logs, and polling import/retry behavior.
- [x] 3.1 Created DTOs: `EmailCuentaDto`, `EmailCuentaListItemDto`, `EmailMensajeDto`, `EmailClassificationRuleDto`, `EmailPollingLogDto`, `EmailInboxItemDto`, `PaginatedEmailResponse<T>`, `ProcessEmailMensajeAttachmentDto` under `api/DocFlow.Application/Email/DTOs/`.
- [x] 3.2 Created CQRS commands and queries:
  - `ListEmailCuentasQuery` / `GetEmailCuentaQuery` — account listing and detail
  - `CreateEmailCuentaCommand` / `UpdateEmailCuentaCommand` / `ToggleEmailCuentaCommand` / `TestEmailCuentaConnectionCommand` — account CRUD
  - `GetBandejaEmailQuery` — unread inbox listing with active-account guard
  - `PollEmailCuentaCommand` — idempotent unread import with polling log
  - `ListEmailMensajesQuery` / `ProcessEmailMensajeCommand` — message list and document conversion
  - `ListEmailPollingLogsQuery` — paginated polling log listing
  All follow DocDigital pattern: record + validator + handler in same file.
- [x] 3.3 Added FluentValidation validators co-located with each command/query:
  - `CreateEmailCuentaValidator` — host/port/username/password/protocol validation
  - `UpdateEmailCuentaValidator` — same as create but password optional
  - `ToggleEmailCuentaValidator` — cuentaId required
  - `TestEmailCuentaConnectionValidator` — cuentaId required
  - `PollEmailCuentaCommandValidator` — cuentaId required
  - `ProcessEmailMensajeCommandValidator` — mensajeId + usuarioId required
  - `GetBandejaEmailQueryValidator` — cuentaId required
  - `ListEmailMensajesQueryValidator` — pagina >= 1, tamanoPagina 1-100
  - `ListEmailPollingLogsQueryValidator` — pagina >= 1, tamanoPagina 1-100
- [x] 3.4 Added application tests:
  - `CreateEmailCuentaCommandValidatorTests` — validates all required fields, port boundaries, protocol enum
  - `CreateEmailCuentaHandlerTests` — creates account via repo, verifies DTO shape
  - `GetBandejaEmailQueryHandlerTests` — returns unread items for active account
  - `GetBandejaEmailQueryTests_BloqueaInactiva` — blocks inactive/error/not-found accounts
  - `PollEmailCuentaHandlerTests` — imports messages idempotently, skips duplicates, handles errors, blocks inactive
  - `ProcessEmailMensajeHandlerTests` — creates Documento + Observacion + Adjuntos with MEMO fallback, first-rule classification, and pre- processed guard
  - `ProcessEmailMensajeHandlerTests_RechazaAdjuntoInseguro` — rejects blocked extensions (.exe, .bat, .cmd, .com, .msi, .scr, .vbs, .ps1), rejects oversized (>25MB), accepts safe attachments

## Verification

- All tests follow existing xUnit + Moq + FluentAssertions pattern from DocDigital and Proveedores tests.
- Tests not run in apply phase because project instruction says not to build after changes; `dotnet test` would build new C# files.

## Deviations / Notes

- **ProcessEmailMensajeCommand** accepts optional `IReadOnlyList<ProcessEmailMensajeAttachmentDto>? Adjuntos` parameter so the handler can validate extension/size and create Adjunto entities. This is needed because attachment data (filename, content, size) comes from the polling `EmailInboxItem` and must be passed through to the conversion command.
- Attachment validation uses hardcoded defaults (MaxBytes = 25MB, BlockedExtensions = .exe/.bat/.cmd/.com/.msi/.scr/.vbs/.ps1) as specified in the task. Config integration deferred to the infrastructure layer.
- `UpdateEmailCuentaHandler` uses `EmailCuenta.Crear` to reconstruct the entity with updated values rather than an update method. This is consistent with the existing pattern where the domain entity uses static factory methods.
- No design deviations from the spec/design artifacts. All command/query/validator/test scope matches the Phase 3 task definitions.

## Remaining Tasks

- [ ] Phase 4 API controller.
- [ ] Phase 5 Frontend page + hooks.
