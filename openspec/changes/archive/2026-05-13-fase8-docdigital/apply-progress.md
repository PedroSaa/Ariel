# sdd/fase8-docdigital/apply-progress

**Batch**: Apply Fix — polling expression-tree predicate compile error
**Date**: 2026-05-13
**Mode**: Standard (Strict TDD disabled)
**Delivery**: auto-chain / feature-branch-chain

## Previous Completed Batches

- [x] PR #1 Domain: EstadoSeguimiento, DocDigitalDocumento, DocDigital interfaces/repository, domain tests.
- [x] PR #2 Infrastructure: DocDigital auth/service stubs, repository, EF configuration, DbSet, DI, migration, infrastructure tests.
- [x] PR #3 Application: CQRS handlers/DTOs for bandeja, registrar, enviar, refresh tracking, list, PDF, application tests.
- [x] PR #4 API: DocDigitalController endpoints, appsettings DocDigital section, controller tests.
- [x] PR #5 Polling: DocDigitalPollingService with retry/circuit breaker/idempotent auto-registration, hosted-service DI.
- [x] PR #6 Frontend: types, API client, hooks, DocDigital page, Vitest coverage.
- [x] Apply Fix — verification gaps: DP-01 runtime poll/idempotency coverage, DP-02 auth threshold/skip/retry coverage, DD-02 auth/timeout mapping coverage, DT-02 partial failure behavior and coverage.
- [x] Apply Fix — remaining polling coverage: configured polling interval loop delay and circuit cooldown/probe/close tests with deterministic delay/clock seam.
- [x] Apply Fix — polling mediator callback signature aligned with `IRequest<DocDigitalDocumentoDto>` overload.

## Apply Fix Completed

- [x] Fixed `PollCycle_Should_Read_Bandeja_And_Auto_Register_New_Items_Idempotently` Moq setup to match the actual `IMediator.Send(IRequest<DocDigitalDocumentoDto>, CancellationToken)` overload invoked by `DocDigitalPollingService`.
- [x] Removed C# pattern matching from Moq `It.Is<IRequest<DocDigitalDocumentoDto>>` expression-tree predicates by verifying request type with `GetType()` and asserting captured command DTOs outside the expression tree.
- [x] Preserved DP-01 idempotency assertions: two poll cycles read bandeja twice and auto-register each new DocDigital document only once.

## Files Changed

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Infrastructure.Tests/BackgroundJobs/DocDigitalPollingServiceTests.cs` | Modified | Captured `RegistrarDocDigitalCommand` calls via callback and replaced pattern-matching expression-tree verify predicates with safe `GetType()` request checks plus FluentAssertions on captured commands. |
| `openspec/changes/fase8-docdigital/apply-progress.md` | Modified | Persisted cumulative apply progress for the polling expression-tree compile fix batch. |

## Test Execution

- `dotnet test "api\\DocFlow.Infrastructure.Tests\\DocFlow.Infrastructure.Tests.csproj" --no-build --filter "FullyQualifiedName~DocDigitalPollingServiceTests.PollCycle_Should_Read_Bandeja_And_Auto_Register_New_Items_Idempotently"`
  - Result: Failed against the previously built test assembly, which still contained the old callback signature.
  - Note: Full targeted validation requires rebuilding the test assembly, but project instructions say never build after changes.
- Not rerun in this batch: project instruction says never build after changes; compiling this test project requires a build.

## Deviations from Design

None — this only aligns the test double with MediatR's generic `IRequest<TResponse>` send overload.

## Verification Gaps Closed

- DP-01 polling idempotency test no longer uses a broad/invalid Moq callback signature in source.
- Infrastructure test source no longer uses C# pattern matching inside Moq expression-tree predicates.

## Remaining Tasks

- [ ] Formal `sdd-verify` should rerun the targeted infrastructure test with build allowed.
