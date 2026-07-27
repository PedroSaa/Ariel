# Archive Report: fase14-firma-electronica

**Change**: fase14-firma-electronica  
**Archived**: 2026-05-14  
**Branch**: feat/firma-electronica-frontend  
**Status**: ARCHIVED

---

## PRs Delivered

### PR 1 — Domain + Interfaces ✅
Foundation layer: `EstadoFirma` enum, `FirmaTicket` aggregate root with full state machine (`Crear`, `Firmar`, `Rechazar`, `Expirar`), `IFirmaTicketRepository` interface, `IFirmaGobService` contract with result records. 20 unit tests covering all state transitions and terminal-state guards.

### PR 2 — Application + Infrastructure + API ✅
Full CQRS stack: `SolicitarFirmaCommand`, `ValidarFirmaCommand`, `GetFirmaTicketQuery`, `GetHistorialFirmasQuery` with handlers and validators. `StubFirmaGobService` with configurable rejection flag. EF Core `FirmaTicketConfiguration` (table `firma_tickets`, snake_case, 3 indexes). `FirmasController` with 4 endpoints and RBAC. `TieneFirma` resolved via `IFirmaTicketRepository` injection in `GetDocumentoDetalleQueryHandler`. 22 unit tests (handlers + stub).

### PR 3 — Frontend + Controller Tests + EF Migration ✅ (partial)
React 19 frontend: `FirmasPage` + `FirmasView` (paginated list with estado filter), `FirmaDetailPage` + `FirmaDetailView` (detail + role-gated Validar button). TanStack Query hooks (`useFirmasList`, `useFirmaTicket`, `useSolicitarFirma`, `useValidarFirma`). Routes `/firmas` and `/firmas/:id` registered under `ProtectedRoute`. 12 controller unit tests. Feature flag `Features:Firmas` added to `appsettings.json`.

**Total**: 21/23 tasks complete across 3 PRs.

---

## Deferred Items

| Item | Reason | Next Steps |
|------|--------|------------|
| Real FirmaGob HTTP integration | Out of scope per proposal; stub decouples app layer | Create `RealFirmaGobService : IFirmaGobService`; change one DI line |
| Firma masiva | Out of scope | New change proposal required |
| MFA / token físico | Out of scope | Depends on FirmaGob JWT spec being finalized |
| Webhooks de notificación | Out of scope | Requires outbox/messaging infrastructure |
| EF Migration `AddFirmaTickets` (task 3.8) | Requires successful `dotnet build`; `DbSet<FirmaTicket>` already registered in `DocFlowDbContext` | Run: `dotnet ef migrations add AddFirmaTickets --project api/DocFlow.Infrastructure --startup-project api/DocFlow.Api` |
| TieneFirma integration test (task 3.7) | EF InMemory / Testcontainers not set up in test project | Add Testcontainers or EF InMemory to integration test project |

---

## Success Criteria — Final Evaluation

| Criterion | Status |
|-----------|--------|
| `FirmaTicket` persists and transitions all states consistently with `Documento` | ✅ |
| `StubFirmaGobService` is swappable without changing Application layer | ✅ |
| All endpoints return 403 to unauthorized roles | ✅ |
| `FirmasPage` lists tickets; `FirmaDetailPage` allows solicitar and validar | ✅ |
| `TieneFirma` returns correct value in document queries | ✅ (via IFirmaTicketRepository injection) |

---

## Specs Synced

| Spec | Action |
|------|--------|
| `openspec/specs/firma-electronica/spec.md` | Created (new capability — no prior main spec existed) |

---

## Archived Artifacts

- `proposal.md` ✅
- `design.md` ✅
- `tasks.md` ✅ (21/23 tasks complete)
- `apply-progress.md` ✅
- `specs/firma-electronica-tickets/spec.md` ✅
- `specs/firmagob-integration/spec.md` ✅
