# Delta for data-export

## ADDED Requirements

### REQ-EXP-MOD-01: Report Export — Excel

The system MUST extend `ExcelExportService` to support report-specific column layouts. `GET /api/reportes/{id}/descargar?formato=excel` SHALL reuse the same ClosedXML infrastructure as document export (REQ-11). Column headers SHALL match the report type's output schema (e.g., Correlativo report: correlativo, fecha, formato, remitente, estado). The file SHALL include a title row with the report type name and generation timestamp.

#### Scenario: Correlativo report Excel export

- GIVEN a generated Correlativo report with 50 documents
- WHEN `GET /api/reportes/{id}/descargar?formato=excel`
- THEN the .xlsx file contains a title row "Reporte por Correlativos — {timestamp}"
- AND data rows match the 5 output columns (correlativo, fecha, formato, remitente, estado)

#### Scenario: DiarioMensual report Excel export

- GIVEN a generated DiarioMensual report with aggregation data
- WHEN Excel is downloaded
- THEN column headers reflect aggregation schema (total, by format, by state, by department)
- AND file Content-Type is `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`

### REQ-EXP-MOD-02: Report Export — PDF

The system MUST extend `PdfExportService` to support report-specific PDF generation. `GET /api/reportes/{id}/descargar?formato=pdf` SHALL reuse the same QuestPDF infrastructure as document export (REQ-12). PDF SHALL include: report title, generation timestamp, applied filter summary, and a data table with report-type-specific columns.

#### Scenario: Report PDF with filter summary

- GIVEN a generated report with filters: departamento=RRHH, fechaInicio=2026-01-01
- WHEN `GET /api/reportes/{id}/descargar?formato=pdf`
- THEN the PDF includes "Filtros aplicados: Departamento=RRHH, Desde=2026-01-01"
- AND data table follows the report type's column layout

#### Scenario: Long report pagination

- GIVEN a report with 300+ result rows
- WHEN PDF is generated
- THEN the file spans multiple pages with headers repeated on each page
- AND page numbers are included in the footer

### REQ-EXP-MOD-03: Service Extensibility

`ExcelExportService` and `PdfExportService` SHALL expose report-aware overloads accepting report metadata (title, filter summary, column definitions). Existing document export methods (REQ-11, REQ-12) MUST remain unchanged and fully functional.

#### Scenario: Document export unaffected

- GIVEN the existing `GET /api/documentos/export?format=excel` endpoint
- WHEN called with document search filters
- THEN behavior is identical to pre-report implementation
- AND report-specific overloads do not alter document export paths in any way
