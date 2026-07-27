# docdigital-integration Specification

## Purpose

OAuth2-authenticated REST integration with Chile's DocDigital platform — authenticate, read inbox, register incoming documents, send signed documents, list tracked documents, download official PDFs.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| DD-01 | DocDigitalDocumento entity | Links Documento to DocDigital metadata. Fields: Id, DocumentoId (FK), DocDigitalId (external ref), Cite, EstadoSeguimiento (Pendiente→Entregado→Lectura→Archivado), FechaUltimaActualizacion. FechaUltimaActualizacion auto-updates on estado change. | 1. Document registered → DocDigitalDocumento created with estado=Pendiente 2. Estado changes → FechaUltimaActualizacion updated |
| DD-02 | Read DocDigital inbox | GET /api/docdigital/bandeja — authenticate via OAuth2 Client Credentials, return pending government documents. Auto-refresh token on 401. On unrecoverable auth failure: 502. On API timeout: 504. | 1. Valid token → 200 with inbox items 2. Auth failure → 502 "DocDigital authentication failed" |
| DD-03 | Register document from DocDigital | POST /api/docdigital/registrar — receive {DocDigitalId, Cite}. Create Documento (Formato=REC, estado=Pendiente) + DocDigitalDocumento. Reject duplicates by DocDigitalId (409). | 1. New DocDigitalId → 201, Documento + DocDigitalDocumento created 2. Duplicate → 409 "Documento ya registrado" 3. Missing fields → 400 |
| DD-04 | Send signed document | POST /api/docdigital/enviar — receive {DocumentoId}. MUST verify Firma exists. Reject if unsigned (422), not found (404), already sent (409). On success: upload to DocDigital, set estado=Entregado. | 1. Signed document → 200, estado=Entregado 2. No firma → 422 "Documento requiere firma" 3. Not found → 404 |
| DD-05 | List registered documents | GET /api/docdigital/documentos — paginated list with tracking state. Supports estado filter and date range query params. | 1. No filter → 200 with paginated results 2. Filter by estado → matching documents |
| DD-06 | Download official PDF | GET /api/docdigital/documentos/{id}/pdf — download PDF from DocDigital, store as Adjunto, return file. Cache hit: return stored Adjunto. | 1. First download → fetch, store Adjunto, 200 + PDF 2. Cached → 200 with stored Adjunto |
