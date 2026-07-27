# Tasks: firma-electronica (fase14-firma-electronica)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | 700–900 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 → PR2 → PR3 (each to master) |
| Delivery strategy | auto-chain |
| Chain strategy | stacked-to-main |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Domain + Interfaces | PR 1 → master | Foundation; no app logic |
| 2 | Application + Infrastructure + API | PR 2 → master | Depends on PR 1 merged |
| 3 | Frontend + Controller tests + EF migration | PR 3 → master | Depends on PR 2 merged |

---

## Phase 1: Domain + Interfaces (PR 1)

- [x] 1.1 Crear `api/DocFlow.Domain/Enums/EstadoFirma.cs` — valores `Pendiente, EnProceso, Firmado, Rechazado, Expirado`
- [x] 1.2 Crear `api/DocFlow.Domain/Entities/FirmaTicket.cs` — aggregate root; factory `Crear()`; métodos `Firmar()`, `Rechazar()`, `Expirar()` con guards de estado terminal
- [x] 1.3 Crear `api/DocFlow.Domain/Interfaces/IFirmaTicketRepository.cs` — `GetByIdAsync`, `AddAsync`, `ExistePendienteAsync(documentoId)`, `GetPagedAsync(filter)`
- [x] 1.4 Crear `api/DocFlow.Application/Integraciones/IFirmaGobService.cs` — contrato + records `FirmaGobTicketResult`, `FirmaGobEstadoResult`, `FirmaGobValidacionResult`
- [x] 1.5 Escribir tests unitarios de `FirmaTicket`: state machine (todos los estados), guards en estados terminales (`InvalidOperationException`)

---

## Phase 2: Application + Infrastructure + API (PR 2)

- [x] 2.1 Crear `api/DocFlow.Application/Firmas/DTOs/FirmaTicketDto.cs` — campos planos ticket + documento + usuario
- [x] 2.2 Crear `api/DocFlow.Application/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommand.cs` + Validator + Handler (flujo: validar estado doc → `ExistePendiente` → `IFirmaGobService.SolicitarTicket` → `FirmaTicket.Crear` → `AddAsync`)
- [x] 2.3 Crear `api/DocFlow.Application/Firmas/Commands/ValidarFirma/ValidarFirmaCommand.cs` + Validator + Handler (transacción única: `ticket.EnsureValidable` → `IFirmaGobService.ValidarFirma` → `ticket.Firmar|Rechazar` → `Documento.Firmar()` → `SaveChanges`)
- [x] 2.4 Crear `api/DocFlow.Application/Firmas/Queries/GetFirmaTicket/GetFirmaTicketQuery.cs` + Handler — retorna `FirmaTicketDto`
- [x] 2.5 Crear `api/DocFlow.Application/Firmas/Queries/GetHistorialFirmas/GetHistorialFirmasQuery.cs` + Handler paginado
- [x] 2.6 Crear `api/DocFlow.Infrastructure/Services/StubFirmaGobService.cs` — lee `IConfiguration["FirmaGob:StubRejectFirma"]`; mismo patrón que stubs existentes
- [x] 2.7 Crear `api/DocFlow.Infrastructure/Data/Configurations/FirmaTicketConfiguration.cs` — tabla `firma_tickets`, snake_case, índices en `documento_id`, `estado`, `solicitado_por`
- [x] 2.8 Crear `api/DocFlow.Infrastructure/Repositories/FirmaTicketRepository.cs` — implementación EF Core de `IFirmaTicketRepository`
- [x] 2.9 Modificar `api/DocFlow.Infrastructure/Repositories/DocumentoRepository.cs` — agregar LEFT JOIN a `firma_tickets` en `GetDetalleAsync` para resolver `TieneFirma`
- [x] 2.10 Modificar `api/DocFlow.Infrastructure/DependencyInjection.cs` — registrar `IFirmaGobService → StubFirmaGobService` e `IFirmaTicketRepository → FirmaTicketRepository`
- [x] 2.11 Crear `api/DocFlow.Api/Controllers/FirmasController.cs` — `POST /tickets`, `GET /{id}`, `POST /{id}/validate`, `GET /historial`; `[Authorize(Roles = "Administrador,MinistroFe,Firmante")]` en mutaciones
- [x] 2.12 Escribir tests unitarios de `SolicitarFirmaHandler` — Moq `IFirmaGobService` + `IFirmaTicketRepository`; casos: 404, estado inválido, 409 pending, éxito
- [x] 2.13 Escribir tests unitarios de `ValidarFirmaHandler` — casos: éxito (Firmado), rechazo, estado terminal
- [x] 2.14 Escribir tests unitarios de `StubFirmaGobService` — flag reject true/false con `IConfiguration` in-memory

---

## Phase 3: Frontend + Controller Tests + EF Migration (PR 3)

- [x] 3.1 Crear `ui/src/types/firmas.ts` — tipos `FirmaTicket`, `EstadoFirma`, request/response shapes
- [x] 3.2 Crear hook `ui/src/hooks/useFirmas.ts` — `useFirmasList`, `useFirmaTicket`, `useSolicitarFirma`, `useValidarFirma`
- [x] 3.3 Crear `ui/src/pages/firmas/FirmasPage.tsx` + `FirmasView.tsx` — container/presentational; lista paginada con filtro por `EstadoFirma`
- [x] 3.4 Crear `ui/src/pages/firmas/FirmaDetailPage.tsx` + `FirmaDetailView.tsx` — detalle de ticket; botón `Validar` con role-gating
- [x] 3.5 Registrar rutas de firma en el router frontend (`/firmas`, `/firmas/:id`)
- [x] 3.6 Escribir tests de `FirmasController` con Moq/IMediator — cubrir 201, 400, 404, 409, 422 en POST /tickets; 200/404 en GET /{id}; 200 en validate y historial (12 tests total)
- [ ] 3.7 Escribir test de integración de `TieneFirma` LEFT JOIN — EF InMemory o Testcontainers PostgreSQL; verificar `false` sin tickets y `true` con ticket firmado
- [ ] 3.8 Generar migración EF Core `AddFirmaTickets` — PENDIENTE: requiere `dotnet build`; `DbSet<FirmaTicket> FirmaTickets` ya está en `DocFlowDbContext.cs`; snapshot: `DocFlowDbContextModelSnapshot.cs`; última migración: `20260514040000_AddEmailCorporate`
- [x] 3.9 Agregar `Features:Firmas` en `api/DocFlow.Api/appsettings.json` (feature flag)
