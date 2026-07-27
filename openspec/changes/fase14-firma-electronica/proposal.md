# Proposal: firma-electronica

## Intent

Incorporar soporte de firma electrónica de documentos mediante integración con FirmaGob (Chile), habilitando que documentos en estado `Recibido` o `EnProceso` sean firmados digitalmente con trazabilidad completa. Hoy `Documento.Firmar()` existe pero no hay infraestructura de tickets, servicio externo ni UI.

## Scope

### In Scope
- Entidad `FirmaTicket` con ciclo `EstadoFirma`: Pendiente → EnProceso → Firmado / Rechazado / Expirado
- Interfaz `IFirmaGobService` + `StubFirmaGobService` (mismo patrón stub del proyecto)
- CQRS: `SolicitarFirmaCommand`, `ValidarFirmaCommand`, `GetFirmaTicketQuery`, `GetHistorialFirmasQuery`
- `FirmasController`: `POST /tickets`, `GET /{id}`, `POST /{id}/validate`, `GET /historial`
- UI: `FirmasPage` (listado) + `FirmaDetailPage` (detalle + acciones)
- RBAC restringido: Administrador, Ministro de Fe, Firmante

### Out of Scope
- Integración HTTP real con FirmaGob (stub en esta fase)
- Firma masiva
- MFA / token físico
- Webhooks de notificación
- Co-firma (múltiples firmantes simultáneos)

## Capabilities

### New Capabilities
- `firma-electronica-tickets`: Ciclo de vida de `FirmaTicket`, CQRS, API REST y UI de firma
- `firmagob-integration`: Contrato `IFirmaGobService` y stub; base para integración real futura

### Modified Capabilities
- `domain-entities-phase0`: Se agrega `FirmaTicket` y `EstadoFirma` al modelo de dominio
- `document-detail`: `TieneFirma` pasa a resolverse mediante JOIN con `FirmaTickets` en queries

## Approach

1. **Domain**: `FirmaTicket` como aggregate root con `EstadoFirma`; `Documento.Firmar()` se coordina vía `ValidarFirmaCommand`
2. **Application**: handlers CQRS orquestan `IFirmaGobService` → actualizan `FirmaTicket` → llaman `Documento.Firmar()`
3. **Infrastructure**: `StubFirmaGobService` retorna éxito configurable; EF Core map para `FirmaTicket`
4. **API**: `FirmasController` con autorización por roles
5. **UI**: páginas React 19 con container/presentational; reutiliza átomos existentes

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `src/Domain/Entities/FirmaTicket.cs` | New | Aggregate root con EstadoFirma |
| `src/Domain/Interfaces/IFirmaGobService.cs` | New | Contrato servicio externo |
| `src/Application/Firmas/` | New | Commands, queries, handlers |
| `src/Infrastructure/Services/StubFirmaGobService.cs` | New | Stub reutilizable |
| `src/Api/Controllers/FirmasController.cs` | New | REST endpoints |
| `src/Domain/Entities/Documento.cs` | Modified | TieneFirma → consulta tickets |
| `frontend/src/pages/firmas/` | New | FirmasPage + FirmaDetailPage |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Desync entre `EstadoDocumento` y `EstadoFirma` | Med | `ValidarFirmaCommand` usa transacción única; primero actualiza ticket, luego llama `Documento.Firmar()` |
| `TieneFirma` rompe queries existentes | Med | Migración sin campo persisted; ajustar repo queries con LEFT JOIN |
| JWT spec FirmaGob incompleta | High | Stub desacopla; integración real es fase siguiente |

## Rollback Plan

- `FirmaTicket` y `FirmasController` son adiciones puras — no hay breaking changes en entidades existentes
- Si `TieneFirma` causa regresión: revertir la query en `DocumentoRepository` sin tocar la entidad
- Feature flag en `appsettings.json` para deshabilitar `FirmasController` sin redespliegue

## Dependencies

- `Documento.Firmar()` ya implementado (solo desde `Recibido` / `EnProceso`)
- Patrón stub establecido (`StubSiiDteInboxService`, `StubMercadoPublicoMatcher`)
- RBAC base ya funcional con roles existentes

## Success Criteria

- [ ] `FirmaTicket` persiste y transiciona todos los estados sin inconsistencia con `Documento`
- [ ] `StubFirmaGobService` es reemplazable por implementación real sin cambiar application layer
- [ ] Todos los endpoints responden 403 a roles no autorizados
- [ ] `FirmasPage` lista tickets y `FirmaDetailPage` permite solicitar y validar firma
- [ ] `TieneFirma` retorna valor correcto en todas las queries de documentos existentes
