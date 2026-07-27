# oirs-oficina-virtual Specification

## Purpose

Internal office virtual for OIRS request management — receive, derive, respond, and track citizen requests through the municipal workflow. Extends the core OIRS module with office-virtual capabilities.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| OV-01 | SolicitudOirs entity | Full request entity: Id, Materia, Descripcion, Estado lifecycle (Recibido→EnGestion→Derivado→Respondido→Cerrado), CodigoSeguimiento (owned: Anio + Secuencia, unique), Solicitante (owned: Nombre, Email, Telefono), UnidadDestino, RespuestaOficial, audit trail (CreadoPor/En, DerivadoPor/En, RespondidoPor/En, CerradoPor/En). Historial owned collection with state transitions. Respuestas owned collection. | 1. Citizen submits → Recibido with tracking code 2. Internal derivation → Derivado with unidad 3. Response → Respondido with RespuestaOficial 4. Closure → Cerrado |
| OV-02 | OIRS office bandeja | GET /api/oirs/oficina/bandeja — internal office queue with filters (unidad destino, estado, búsqueda). Paginated. | 1. Load bandeja → paginated list with filters 2. Filter by unidad → filtered results |
| OV-03 | Internal derivation | POST /api/oirs/{id}/derivar-interno — derive request to another internal unit with observacion. Creates historial entry. | 1. Derive → estado changed, historial created |
| OV-04 | Respond to request | POST /api/oirs/{id}/responder — record official response (RespuestaOficial + ReferenciaDocumentoRespuesta). Creates Respuesta entry. Estado → Respondido. | 1. Respond → response recorded, estado changed |
| OV-05 | Traceability | GET /api/oirs/{id}/trazabilidad — full historial with timestamps, actions, and users. | 1. Load traceability → ordered historial |
| OV-06 | IOirsRepository | Full repository: GetListAsync with OirsQueryFilters (busqueda, estado, fecha range), GetOficinaBandejaAsync with OirsOficinaFilters (busqueda, estado, unidadDestinoId), GetByCodigoSeguimientoAsync, CRUD. Tracking code format: OIRS-YYYY-NNNN. | 1. Search by tracking code 2. List with filters 3. Office bandeja with unidad filter |
| OV-07 | Frontend office pages | UI at /oirs (list), /oirs/oficina (office bandeja), /oirs/:id (detail). Detail page shows full historial and allows derive/respond actions. | 1. OIRS list with search 2. Office bandeja view 3. Detail with actions |

## Entities
SolicitudOirs, SolicitudOirsHistorialEntry (owned), SolicitudOirsRespuestaEntry (owned)

## Enums
EstadoOIRS (Recibido/EnGestion/Derivado/Respondido/Cerrado)

## Value Objects
CodigoSeguimientoOirs (Anio, Secuencia), SolicitanteInfo (Nombre, Email, Telefono)

## Status
⚠️ Partial — Entity, Repository, Frontend (3 pages) complete. Controller endpoints may be undeveloped. Notifications are stub-only (IOirsNotificationDispatcher → StubOirsNotificationDispatcher).
