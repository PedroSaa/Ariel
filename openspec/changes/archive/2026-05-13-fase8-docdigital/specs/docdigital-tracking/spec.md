# docdigital-tracking Specification

## Purpose

Lifecycle tracking for documents sent to DocDigital. EstadoSeguimiento transitions: Pendiente→Entregado→Lectura→Archivado. Manual refresh endpoint to force status update from DocDigital API.

## Requirements

| REQ | Concept | Behavior | Scenarios |
|-----|---------|----------|-----------|
| DT-01 | EstadoSeguimiento lifecycle | SHALL follow ordered transitions: Pendiente→Entregado→Lectura→Archivado. Skipping states or backwards transitions prohibited. Each transition updates FechaUltimaActualizacion. Polling service checks DocDigital API for status updates. | 1. DocDigital confirms delivery → Entregado 2. Recipient opens → Lectura 3. Recipient archives → Archivado 4. Invalid transition rejected |
| DT-02 | Force tracking refresh | POST /api/docdigital/tracking/refresh — optional {DocumentoId} or bulk refresh of all non-Archivado documents. Queries DocDigital API for current status, updates EstadoSeguimiento. Returns count of updated documents. | 1. Refresh single document → 200 with updated estado 2. Bulk refresh → 200 with updated count 3. API failure → partial results, error logged |
