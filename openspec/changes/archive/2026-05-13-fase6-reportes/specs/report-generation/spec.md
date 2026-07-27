# report-generation Specification

## Purpose

Report generation engine: entity definition, 5 report types, filter configuration, on-demand generation via `POST /api/reportes`, and file download via `GET /api/reportes/{id}/descargar`.

## Requirements

### REQ-RPT-01: Reporte Entity

The system MUST define a `Reporte` entity with: `Id` (Guid), `Tipo` (enum: Correlativo, RangoFechas, DespachoInterno, DiarioMensual, NoRecibidos), `Filtros` (JSON string storing applied filter params), `FechaGeneracion` (DateTime), `GeneradoPorId` (Guid FK→Usuario), `FormatoExportacion` (enum: Pantalla, Excel, PDF), `ArchivoRuta` (string?, nullable).

#### Scenario: Entity creation on generation

- GIVEN a valid user and report type with filters
- WHEN a report is generated via POST /api/reportes
- THEN a Reporte record is persisted with Filtros JSON capturing all applied filters
- AND ArchivoRuta is null until file export is requested

### REQ-RPT-02: Filter Configuration

The system MUST accept nullable filters: `fechaInicio`, `fechaFin`, `formatoDocumento` (TipoFormato?), `departamentoId` (Guid?), `correlativoInicio`, `correlativoFin`. Filters SHALL only constrain the query when non-null.

#### Scenario: Partial filter application

- GIVEN only `fechaInicio=2026-01-01` and `departamentoId=abc` are provided
- WHEN a report is generated
- THEN only those two filters constrain the query; others are ignored

#### Scenario: All filters null

- GIVEN no filter values are provided at all
- WHEN POST /api/reportes is called
- THEN 400 Bad Request with "Debe especificar al menos un filtro"

### REQ-RPT-03: Correlativo Report

`POST /api/reportes` with `tipo=Correlativo` MUST return documents filtered by `correlativoInicio..correlativoFin`. Output columns: correlativo, fecha, formato, remitente, estado.

#### Scenario: Valid correlativo range

- GIVEN `correlativoInicio=100, correlativoFin=200`
- WHEN the report is generated
- THEN documents within that range are returned with the 5 specified columns
- AND results are ordered by correlativo ascending

#### Scenario: No matching correlativos

- GIVEN `correlativoInicio=99999, correlativoFin=99999` (no documents)
- WHEN the report is generated
- THEN response returns empty result set with "Sin resultados" message (HTTP 200)

### REQ-RPT-04: Rango de Fechas Report

`POST /api/reportes` with `tipo=RangoFechas` MUST return documents created between `fechaInicio` and `fechaFin`, grouped by day and format.

#### Scenario: Date range grouping

- GIVEN `fechaInicio=2026-01-01, fechaFin=2026-01-31`
- WHEN the report is generated
- THEN results are grouped by (day, TipoFormato)
- AND each group shows the document count for that day+format combination

### REQ-RPT-05: Despacho Interno Report

`POST /api/reportes` with `tipo=DespachoInterno` MUST return documents with internal movements (derivaciones), grouped by destination department.

#### Scenario: Department grouping with movements

- GIVEN department A received 5 derivaciones, department B received 3
- WHEN the report is generated
- THEN results show department A: 5, department B: 3
- AND documents with no movement history are excluded

### REQ-RPT-06: Diario/Mensual Report

`POST /api/reportes` with `tipo=DiarioMensual` MUST aggregate: total documents, breakdown by TipoFormato, breakdown by Estado, breakdown by Departamento, for the specified period.

#### Scenario: Monthly aggregation

- GIVEN `fechaInicio=2026-05-01, fechaFin=2026-05-31`
- WHEN the report is generated
- THEN response includes total count, counts by format, counts by state, counts by department
- AND aggregations are computed server-side via EF Core GroupBy

### REQ-RPT-07: No Recibidos Report

`POST /api/reportes` with `tipo=NoRecibidos` MUST return documents sent but never received — i.e., `estado=Pendiente` with no reception movement.

#### Scenario: Unreceived documents found

- GIVEN 3 documents were sent but remain in Pendiente state with no reception
- WHEN NoRecibidos report is generated
- THEN only those 3 documents appear
- AND each row shows: correlativo, fecha envío, remitente, destinatario, días pendiente

### REQ-RPT-08: Export Modes

`GET /api/reportes/{id}/descargar?formato=excel|pdf` MUST generate and return the report file on-demand. Excel SHALL use ClosedXML; PDF SHALL use QuestPDF. File generation is on-demand (not pre-cached).

#### Scenario: Excel download

- GIVEN a generated report with id=abc
- WHEN `GET /api/reportes/abc/descargar?formato=excel`
- THEN an .xlsx file is returned with Content-Type `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`

#### Scenario: PDF download

- GIVEN a generated report with id=abc
- WHEN `GET /api/reportes/abc/descargar?formato=pdf`
- THEN a PDF is returned with Content-Type `application/pdf`

#### Scenario: Invalid report id

- GIVEN report id=xyz does not exist
- WHEN `GET /api/reportes/xyz/descargar?formato=excel`
- THEN 404 Not Found is returned

### REQ-RPT-09: Validations

The system MUST validate: (a) at least one filter parameter is provided, (b) `fechaInicio ≤ fechaFin` when both dates are supplied, (c) date range does not exceed 365 days.

#### Scenario: Missing all filters

- GIVEN no filter parameters in the request body
- WHEN POST /api/reportes
- THEN 400 Bad Request with "Debe especificar al menos un filtro"

#### Scenario: Date range exceeds 365 days

- GIVEN `fechaInicio=2025-01-01, fechaFin=2026-12-31` (730 days)
- WHEN POST /api/reportes
- THEN 400 Bad Request with "El rango de fechas no puede exceder 365 días"

#### Scenario: Inverted dates

- GIVEN `fechaInicio=2026-12-31, fechaFin=2026-01-01`
- WHEN POST /api/reportes
- THEN 400 Bad Request with "fechaInicio debe ser anterior o igual a fechaFin"
