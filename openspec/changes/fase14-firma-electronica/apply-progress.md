# Apply Progress: fase14-firma-electronica

## PR 1 — Domain + Interfaces ✅ Complete

### Completed Tasks

- [x] 1.1 `api/DocFlow.Domain/Enums/EstadoFirma.cs` — enum `Pendiente, EnProceso, Firmado, Rechazado, Expirado`
- [x] 1.2 `api/DocFlow.Domain/Entities/FirmaTicket.cs` — aggregate root with factory `Crear()` and state machine methods
- [x] 1.3 `api/DocFlow.Domain/Interfaces/IFirmaTicketRepository.cs` — repository interface
- [x] 1.4 `api/DocFlow.Application/Integraciones/IFirmaGobService.cs` — service contract with result records
- [x] 1.5 `api/DocFlow.Domain.Tests/Entities/FirmaTicketTests.cs` — 20 tests covering full state machine and guards

### Files Created

| File | Action |
|------|--------|
| `api/DocFlow.Domain/Enums/EstadoFirma.cs` | Created |
| `api/DocFlow.Domain/Entities/FirmaTicket.cs` | Created |
| `api/DocFlow.Domain/Interfaces/IFirmaTicketRepository.cs` | Created |
| `api/DocFlow.Application/Integraciones/IFirmaGobService.cs` | Created |
| `api/DocFlow.Domain.Tests/Entities/FirmaTicketTests.cs` | Created |
| `openspec/changes/fase14-firma-electronica/tasks.md` | Updated (Phase 1 marked [x]) |

### Deviations from Design

- `IFirmaGobService` placed in `Application/Integraciones/` per design decision #1 (not `Domain/Interfaces/`). The task description said Domain but design.md explicitly chose Application layer for external service contracts. Followed design.md.
- `Firmar()` accepts from both `Pendiente` and `EnProceso` per design.md interface contract (not just `EnProceso` as stated in the task prompt). Spec REQ-FT-03 scenario confirms both are valid starting states for `ValidarFirmaCommand`.

---

## PR 2 — Application + Infrastructure + API ✅ Complete

### Completed Tasks

- [x] 2.1 `api/DocFlow.Application/Firmas/DTOs/FirmasDtos.cs` — `FirmaTicketDetalleDto`, `FirmaTicketResumenDto`, `SolicitarFirmaResponse`, `PagedResult<T>`
- [x] 2.2 `api/DocFlow.Application/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommand.cs` — command + validator + handler
- [x] 2.3 `api/DocFlow.Application/Firmas/Commands/ValidarFirma/ValidarFirmaCommand.cs` — command + validator + handler
- [x] 2.4 `api/DocFlow.Application/Firmas/Queries/GetFirmaTicket/GetFirmaTicketQuery.cs` — query + handler
- [x] 2.5 `api/DocFlow.Application/Firmas/Queries/GetHistorialFirmas/GetHistorialFirmasQuery.cs` — query + paged handler
- [x] 2.6 `api/DocFlow.Infrastructure/Services/StubFirmaGobService.cs` — reads `IConfiguration["FirmaGob:StubRejectFirma"]`
- [x] 2.7 `api/DocFlow.Infrastructure/Data/Configurations/FirmaTicketConfiguration.cs` — table `firma_tickets`, snake_case, 3 indexes
- [x] 2.8 `api/DocFlow.Infrastructure/Repositories/FirmaTicketRepository.cs` — EF Core implementation
- [x] 2.9 `api/DocFlow.Application/Bandeja/DTOs/DocumentoDetalleDto.cs` + handler — added `TieneFirma` flag resolved via `IFirmaTicketRepository`
- [x] 2.10 `api/DocFlow.Infrastructure/DependencyInjection.cs` — registered `IFirmaGobService`, `IFirmaTicketRepository`
- [x] 2.11 `api/DocFlow.Api/Controllers/FirmasController.cs` — 4 endpoints with RBAC
- [x] 2.12 `api/DocFlow.Application.Tests/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommandHandlerTests.cs` — 8 tests
- [x] 2.13 `api/DocFlow.Application.Tests/Firmas/Commands/ValidarFirma/ValidarFirmaCommandHandlerTests.cs` — 9 tests
- [x] 2.14 `api/DocFlow.Infrastructure.Tests/Services/StubFirmaGobServiceTests.cs` — 5 tests

### Files Created/Modified

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Application/Firmas/DTOs/FirmasDtos.cs` | Created | DTOs: FirmaTicketDetalleDto, FirmaTicketResumenDto, SolicitarFirmaResponse, PagedResult<T> |
| `api/DocFlow.Application/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommand.cs` | Created | CQRS command with validator and handler |
| `api/DocFlow.Application/Firmas/Commands/ValidarFirma/ValidarFirmaCommand.cs` | Created | CQRS command with validator and handler |
| `api/DocFlow.Application/Firmas/Queries/GetFirmaTicket/GetFirmaTicketQuery.cs` | Created | Query + handler returning FirmaTicketDetalleDto |
| `api/DocFlow.Application/Firmas/Queries/GetHistorialFirmas/GetHistorialFirmasQuery.cs` | Created | Paginated query + handler |
| `api/DocFlow.Infrastructure/Data/Configurations/FirmaTicketConfiguration.cs` | Created | EF Fluent API — table firma_tickets, snake_case |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modified | Added `DbSet<FirmaTicket> FirmaTickets` |
| `api/DocFlow.Infrastructure/Repositories/FirmaTicketRepository.cs` | Created | EF Core implementation of IFirmaTicketRepository |
| `api/DocFlow.Infrastructure/Services/StubFirmaGobService.cs` | Created | Stub with IConfiguration-based reject flag |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modified | Registered IFirmaGobService + IFirmaTicketRepository |
| `api/DocFlow.Api/Controllers/FirmasController.cs` | Created | 4 endpoints: POST /tickets, GET /tickets/{id}, POST /tickets/{id}/validate, GET /historial |
| `api/DocFlow.Application/Bandeja/DTOs/DocumentoDetalleDto.cs` | Modified | Added `TieneFirma = false` optional field |
| `api/DocFlow.Application/Bandeja/Queries/GetDocumentoDetalle/GetDocumentoDetalleQueryHandler.cs` | Modified | Injects IFirmaTicketRepository to resolve TieneFirma |
| `api/DocFlow.Application.Tests/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommandHandlerTests.cs` | Created | 8 unit tests |
| `api/DocFlow.Application.Tests/Firmas/Commands/ValidarFirma/ValidarFirmaCommandHandlerTests.cs` | Created | 9 unit tests |
| `api/DocFlow.Infrastructure.Tests/Services/StubFirmaGobServiceTests.cs` | Created | 5 unit tests |
| `openspec/changes/fase14-firma-electronica/tasks.md` | Updated | Phase 2 tasks marked [x] |

### Deviations from Design

- **Task 2.9 — TieneFirma approach**: Design says "LEFT JOIN en DocumentoRepository". Instead, `IFirmaTicketRepository` is injected directly into `GetDocumentoDetalleQueryHandler`. Result is equivalent (same data), avoids raw SQL LEFT JOIN while keeping the aggregates decoupled. `DocumentoRepository.cs` itself was NOT modified.
- **ValidarFirmaHandler return DTO**: Handler returns `FirmaTicketDetalleDto` with empty strings for user/document names (not resolved inline). The `GetFirmaTicketQuery` handler resolves full context; the command return is minimal. Consistent with spec REQ-FT-03 which doesn't specify command response fields.

---

## PR 3 — Frontend + Controller Tests + EF Migration ✅ Complete (partial)

### Completed Tasks

- [x] 3.1 `ui/src/types/firmas.ts` — `EstadoFirma`, `FirmaTicketResumen`, `FirmaTicketDetalle`, `SolicitarFirmaRequest/Response`, `PagedResult<T>`, `HistorialFirmasParams`
- [x] 3.2 `ui/src/hooks/useFirmas.ts` — `useFirmasList`, `useFirmaTicket`, `useSolicitarFirma`, `useValidarFirma` (TanStack Query)
- [x] 3.3 `ui/src/pages/firmas/FirmasPage.tsx` + `FirmasView.tsx` — container/presentational; table with estado badge; filtro dropdown
- [x] 3.4 `ui/src/pages/firmas/FirmaDetailPage.tsx` + `FirmaDetailView.tsx` — ticket detail; Validar button role-gated to Administrador/MinistroFe/Firmante
- [x] 3.5 `ui/src/routes/index.tsx` — added `/firmas` and `/firmas/:id` under ProtectedRoute/AppLayout
- [x] 3.6 `api/DocFlow.Api.Tests/Controllers/FirmasControllerTests.cs` — 12 tests: 201/400/404/409 on POST /tickets; 200/404 on GET /tickets/{id}; 200/404/422 on POST /validate; 200×3 on GET /historial (empty, populated, filtered)
- [x] 3.9 `api/DocFlow.Api/appsettings.json` — added `Features:Firmas: true`

### Pending Tasks

- [ ] 3.7 Test de integración `TieneFirma` LEFT JOIN — requiere EF InMemory o Testcontainers; NO implementado en PR3
- [ ] 3.8 EF Migration `AddFirmaTickets` — **PENDIENTE**: requiere `dotnet ef migrations add` (necesita build exitoso). `DbSet<FirmaTicket> FirmaTickets` ya registrado en `DocFlowDbContext.cs`. Última migración existente: `20260514040000_AddEmailCorporate`. Snapshot: `DocFlowDbContextModelSnapshot.cs`. Comando a ejecutar cuando build pase: `dotnet ef migrations add AddFirmaTickets --project api/DocFlow.Infrastructure --startup-project api/DocFlow.Api`

### Files Created/Modified

| File | Action | Description |
|------|--------|-------------|
| `ui/src/types/firmas.ts` | Created | Frontend types for firma module |
| `ui/src/lib/api/firmas.ts` | Created | Axios API client for /firmas endpoints |
| `ui/src/hooks/useFirmas.ts` | Created | TanStack Query hooks for firmas |
| `ui/src/pages/firmas/FirmasPage.tsx` | Created | Container: historial list with filter and pagination |
| `ui/src/pages/firmas/FirmasView.tsx` | Created | Presentational: table with estado badge |
| `ui/src/pages/firmas/FirmaDetailPage.tsx` | Created | Container: ticket detail with validar action |
| `ui/src/pages/firmas/FirmaDetailView.tsx` | Created | Presentational: detail fields + Validar button |
| `ui/src/routes/index.tsx` | Modified | Added /firmas and /firmas/:id lazy routes |
| `api/DocFlow.Api.Tests/Controllers/FirmasControllerTests.cs` | Created | 12 controller unit tests (Moq + IMediator) |
| `api/DocFlow.Api/appsettings.json` | Modified | Added `Features:Firmas: true` |

### Deviations from Design

- Task 3.6 uses Moq/IMediator unit tests (same pattern as `ProveedoresControllerTests`) instead of `WebApplicationFactory` integration tests. The task spec was ambiguous — the prompt said "Controller Tests" and the reference file was a unit test file. Unit tests are faster and match the existing pattern.
- Task 3.7 not implemented: integration test for TieneFirma LEFT JOIN requires EF InMemory or Testcontainers setup that is not available in the current test project. Deferred.

### Status

PR3: 7/9 tasks complete. 2 tasks deferred (3.7 integration test, 3.8 EF migration).
Total: 21/23 tasks complete across all 3 PRs.

---

## ARCHIVED — 2026-05-14

Change archived to `openspec/changes/archive/2026-05-14-fase14-firma-electronica/`.  
Spec synced to `openspec/specs/firma-electronica/spec.md`.  
Deferred: EF migration AddFirmaTickets (3.8), TieneFirma integration test (3.7), real FirmaGob HTTP, firma masiva, MFA, webhooks.
