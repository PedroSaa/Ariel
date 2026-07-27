# Design: firma-electronica

## Technical Approach

`FirmaTicket` es un aggregate root independiente con FK a `Documento`. Los commands CQRS orquestan `IFirmaGobService` y coordinan la transacción entre ticket y documento. El contrato vive en `Application.Integraciones`; el stub sigue el patrón existente (inyectado vía DI simple, sin keyed services ni feature flags de binding).

---

## Architecture Decisions

| # | Decision | Choice | Alternatives | Rationale |
|---|----------|--------|--------------|-----------|
| 1 | **Ubicación de `IFirmaGobService`** | `DocFlow.Application/Integraciones/` (ya existe `IDocDigitalService` ahí) | `Domain.Interfaces` | Application layer ya tiene la convención de contratos de servicios externos; Domain no debe depender de conceptos de integración |
| 2 | **EF Core mapping** | Tabla separada `firma_tickets`, FK a `documentos.id` | Owned type, columna JSON | Aggregate independiente; necesita queries propias con filtros y paginación — owned type sería incómodo |
| 3 | **`TieneFirma` en queries** | LEFT JOIN en `DocumentoRepository` / Dapper query, sin columna persisted | Navigation property en `Documento`, columna computed | Evita coupling entre `Documento` y `FirmaTicket`; no rompe entidades existentes; el JOIN es barato con índice en `firma_tickets.documento_id` |
| 4 | **Coordinación atómica `ValidarFirmaCommand`** | Una única transacción EF: actualiza ticket → llama `Documento.Firmar()` → `SaveChanges` | Saga / outbox | Scope sencillo; ambas entidades están en el mismo DbContext; no hay mensajería distribuida |
| 5 | **DI del stub** | Registro estándar `services.AddScoped<IFirmaGobService, StubFirmaGobService>()` en `DependencyInjection.cs` | Keyed services, feature flag runtime | Swappable por cambio de una línea; no requiere config dinámica en esta fase |
| 6 | **`StubFirmaGobService` configuración de rechazo** | Lee `IConfiguration["FirmaGob:StubRejectFirma"]` via constructor | Propiedad setter, env variable directa | Mismo patrón que otras opciones de stub; consistente con `EmailOptions` del proyecto |

---

## Data Flow

### SolicitarFirmaCommand

```
Controller ──► SolicitarFirmaCommand
                   │
                   ├─► DocumentoRepository.GetByIdAsync()  ── 404 if missing
                   ├─► Validar estado (Recibido|EnProceso)  ── DomainException if invalid
                   ├─► FirmaTicketRepository.ExistePendienteAsync() ── ConflictException if true
                   ├─► IFirmaGobService.SolicitarTicket()
                   ├─► FirmaTicket.Crear(documentoId, solicitadoPor, externalTicketId)
                   └─► FirmaTicketRepository.AddAsync() + SaveChanges
```

### ValidarFirmaCommand (transacción única)

```
Controller ──► ValidarFirmaCommand
                   │
                   ├─► FirmaTicketRepository.GetByIdAsync()  ── 404 if missing
                   ├─► ticket.EnsureValidable()              ── DomainException if terminal state
                   ├─► IFirmaGobService.ValidarFirma(externalTicketId)
                   │       ├─ Success → ticket.Firmar(fechaValidacion)
                   │       │            Documento.Firmar()
                   │       └─ Failure → ticket.Rechazar(observacion)
                   └─► SaveChanges  (ticket + documento en mismo UoW)
```

---

## File Changes

| File | Action | Description |
|------|--------|-------------|
| `api/DocFlow.Domain/Entities/FirmaTicket.cs` | Create | Aggregate root; factory `Crear()`; métodos `Firmar()`, `Rechazar()`, `Expirar()` |
| `api/DocFlow.Domain/Enums/EstadoFirma.cs` | Create | `Pendiente, EnProceso, Firmado, Rechazado, Expirado` |
| `api/DocFlow.Application/Integraciones/IFirmaGobService.cs` | Create | Contrato con result records (`FirmaGobTicketResult`, `FirmaGobEstadoResult`, `FirmaGobValidacionResult`) |
| `api/DocFlow.Application/Firmas/Commands/SolicitarFirma/SolicitarFirmaCommand.cs` | Create | Command + Validator + Handler |
| `api/DocFlow.Application/Firmas/Commands/ValidarFirma/ValidarFirmaCommand.cs` | Create | Command + Validator + Handler |
| `api/DocFlow.Application/Firmas/Queries/GetFirmaTicket/GetFirmaTicketQuery.cs` | Create | Query + Handler; retorna `FirmaTicketDto` |
| `api/DocFlow.Application/Firmas/Queries/GetHistorialFirmas/GetHistorialFirmasQuery.cs` | Create | Query paginada + Handler |
| `api/DocFlow.Application/Firmas/DTOs/FirmaTicketDto.cs` | Create | DTO plano con campos de ticket + documento + usuario |
| `api/DocFlow.Domain/Interfaces/IFirmaTicketRepository.cs` | Create | `GetByIdAsync`, `AddAsync`, `ExistePendienteAsync(documentoId)`, `GetPagedAsync(filter)` |
| `api/DocFlow.Infrastructure/Repositories/FirmaTicketRepository.cs` | Create | Implementación EF Core |
| `api/DocFlow.Infrastructure/Data/Configurations/FirmaTicketConfiguration.cs` | Create | Fluent API; tabla `firma_tickets`; snake_case; índices en `documento_id`, `estado`, `solicitado_por` |
| `api/DocFlow.Infrastructure/Services/StubFirmaGobService.cs` | Create | Stub con `IConfiguration` para `FirmaGob:StubRejectFirma` |
| `api/DocFlow.Infrastructure/DependencyInjection.cs` | Modify | Registrar `IFirmaGobService → StubFirmaGobService` y `IFirmaTicketRepository` |
| `api/DocFlow.Api/Controllers/FirmasController.cs` | Create | 4 endpoints; `[Authorize(Roles = "Administrador,MinistroFe,Firmante")]` en mutaciones |
| `api/DocFlow.Infrastructure/Data/Migrations/` | Create | Migración `AddFirmaTickets` |
| `api/DocFlow.Infrastructure/Repositories/DocumentoRepository.cs` | Modify | `GetDetalleAsync` agrega LEFT JOIN a `firma_tickets` para `TieneFirma` |
| `frontend/src/pages/firmas/FirmasPage.tsx` | Create | Container/Presentational; lista paginada con filtro por estado |
| `frontend/src/pages/firmas/FirmaDetailPage.tsx` | Create | Detalle de ticket; botones role-gated |

---

## Interfaces / Contracts

```csharp
// DocFlow.Application/Integraciones/IFirmaGobService.cs
public interface IFirmaGobService
{
    Task<FirmaGobTicketResult>     SolicitarTicket(Guid documentoId, Guid solicitadoPor, CancellationToken ct = default);
    Task<FirmaGobEstadoResult>     ConsultarEstado(string externalTicketId, CancellationToken ct = default);
    Task<FirmaGobValidacionResult> ValidarFirma(string externalTicketId, CancellationToken ct = default);
}

public record FirmaGobTicketResult(string ExternalTicketId, bool Success, string? Error);
public record FirmaGobEstadoResult(string Estado, bool Success);
public record FirmaGobValidacionResult(bool Firmado, bool Success, string? Error);
```

```csharp
// FirmaTicket — métodos de estado (misma estructura que Permiso)
public static FirmaTicket Crear(Guid documentoId, Guid solicitadoPor, string externalTicketId, DateTime? refTime = null);
public void Firmar(DateTime fechaValidacion);     // Pendiente|EnProceso → Firmado
public void Rechazar(string observacion);         // Pendiente|EnProceso → Rechazado
public void Expirar();                            // Pendiente|EnProceso → Expirado
// Guards internos lanzan InvalidOperationException si estado es terminal
```

---

## Testing Strategy

| Layer | What | Approach |
|-------|------|----------|
| Unit | `FirmaTicket` state machine; guard clauses | xUnit directo, sin mocks |
| Unit | `SolicitarFirmaHandler`, `ValidarFirmaHandler` | Moq `IFirmaGobService` + `IFirmaTicketRepository` |
| Unit | `StubFirmaGobService` reject flag | xUnit con `IConfiguration` in-memory |
| Integration | `FirmasController` endpoints (401/403/409/200) | `WebApplicationFactory` |
| Integration | `TieneFirma` LEFT JOIN correcto | EF InMemory o Testcontainers PostgreSQL |

---

## Migration / Rollout

1. Migración `AddFirmaTickets` agrega tabla `firma_tickets` — no toca tablas existentes.
2. `DocumentoRepository` modifica query `GetDetalleAsync` — el LEFT JOIN retorna `false` si no hay tickets (compatibilidad garantizada).
3. Feature flag `Features:Firmas=false` en `appsettings.json` puede desactivar `FirmasController` sin redespliegue (ya previsto en proposal).

---

## Open Questions

- [ ] ¿La migración se aplica en el mismo PR o en un PR previo de infraestructura?
- [ ] ¿`FirmaDetailPage` navega desde `FirmasPage` o también desde `DocumentoDetallePage`?
