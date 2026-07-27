# Despacho Workflow Specification

## Purpose

Final dispatch (despacho) workflow for documents, SLA deadline tracking on derivations, and alert queries for overdue or imminent deadlines.

## Requirements

| # | Requirement | Strength | Endpoint |
|---|------------|----------|----------|
| 16 | Despachar Command | MUST | POST /api/despacho |
| 17 | SLA & Plazo Alerts | MUST | GET /api/despacho/alertas-plazo |

### Requirement: Despachar Command (REQ-16)

The system MUST provide a DespacharDocumento command and POST /api/despacho endpoint to finalize the despacho workflow. The command SHALL transition the Documento from Firmado to Despachado state and record a Movimiento with Tipo=Despacho. Only documents in Firmado state SHALL be despachable.

#### Scenario: Successful despacho

- GIVEN a Documento in Firmado state
- WHEN POST /api/despacho with documentoId, fechaDespacho, and viaEnvio (Correo/Courier/OficinaPartes/Presencial)
- THEN estado changes to Despachado, a Movimiento is created with Tipo=Despacho
- AND returns 200

#### Scenario: Despacho rejected on non-Firmado document

- GIVEN a Documento in EnProceso state
- WHEN POST /api/despacho
- THEN returns 422 Unprocessable Entity with "Solo documentos firmados pueden despacharse"

#### Scenario: Despacho with observacion

- GIVEN a Firmado document
- WHEN POST /api/despacho with observacion="Enviado por correo certificado #12345"
- THEN the Movimiento record includes the observacion

### Requirement: SLA and Plazo Alerts (REQ-17)

The system MUST track SLA deadlines on derivations and dispatch. Movimiento records with Tipo=Derivacion SHALL include a fechaPlazo. A GET /api/despacho/alertas-plazo endpoint SHALL return derivaciones where fechaPlazo is past due or within 24 hours.

#### Scenario: SLA alert for overdue derivation

- GIVEN a derivation Movimiento with fechaPlazo = yesterday
- WHEN GET /api/despacho/alertas-plazo
- THEN the derivation appears with estadoAlerta=Vencido

#### Scenario: SLA alert for imminent deadline

- GIVEN a derivation Movimiento with fechaPlazo in 4 hours
- WHEN GET /api/despacho/alertas-plazo
- THEN the derivation appears with estadoAlerta=PorVencer

#### Scenario: No alert for distant deadline

- GIVEN a derivation Movimiento with fechaPlazo in 7 days
- WHEN GET /api/despacho/alertas-plazo
- THEN it is NOT included in results

### Requirement: Derivación with SLA (REQ-DESP-01)

When a document is derived via POST /api/bandeja/{id}/derivar, the Movimiento record MUST include a fechaPlazo calculated as NOW + plazoDias (configurable, default=3 business days). The Movimiento projection SHALL expose fechaPlazo for frontend display.

#### Scenario: Derivation with default SLA

- GIVEN a document
- WHEN POST /api/bandeja/{id}/derivar with destinatarioId (no plazoDias specified)
- THEN Movimiento is created with fechaPlazo = NOW + 3 business days

#### Scenario: Derivation with custom SLA

- GIVEN a document and plazoDias=5
- WHEN POST /api/bandeja/{id}/derivar with plazoDias=5
- THEN Movimiento fechaPlazo = NOW + 5 business days
