# data-export Specification

## Purpose

Export search results from the Consulta de Documentos page to Excel (.xlsx) and PDF formats. The export applies the user's current filters in SearchDocPage so exported data matches what the user sees.

## Requirements

### REQ-11: Excel Export

The system MUST provide `GET /api/documentos/export?format=excel` supporting the same query filters as `GET /api/documentos` (remitente, destinatario, estado, departamento, fechaDesde, fechaHasta, formato, materia). The response SHALL be an `.xlsx` file with Content-Type `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` and Content-Disposition `attachment; filename="documentos-export.xlsx"`. Columns SHALL match the search result columns (Correlativo, Fecha ingreso, Formato, Número, Remitente, Destinatario, Estado, Fecha documento). Excel generation SHALL use ClosedXML (MIT license).

#### Scenario: Export filtered results

- GIVEN the user has applied filters: formato=OFI, estado=Pendiente
- WHEN the user clicks "Exportar → Excel"
- THEN a `.xlsx` file downloads containing only documents matching those filters
- AND the file opens correctly in Excel with column headers in the first row

#### Scenario: Export empty results

- GIVEN filters match zero documents
- WHEN export is triggered
- THEN the Excel file contains only the header row (no data rows)
- AND a warning toast "Exportación vacía: 0 documentos" is shown

### REQ-12: PDF Export

The system MUST provide `GET /api/documentos/export?format=pdf` supporting the same query filters as Excel export. The response SHALL be a PDF file with Content-Type `application/pdf` and Content-Disposition `attachment; filename="documentos-export.pdf"`. The PDF SHALL include a title ("Reporte de Documentos"), generation timestamp, applied filter summary, and a table of results with page numbers. PDF generation SHALL use QuestPDF (MIT license).

#### Scenario: Export PDF with filters

- GIVEN the user has applied filters: departamento=RRHH
- WHEN the user clicks "Exportar → PDF"
- THEN a PDF file downloads with title, timestamp, applied filter summary, and data table
- AND long tables span multiple pages with headers repeated

#### Scenario: PDF with many results

- GIVEN filters return 500+ documents
- WHEN PDF export is triggered
- THEN the file generates without timeout or memory errors
- AND results are paginated in the PDF with proper page breaks

### REQ-13: Export Button in SearchDocPage

The SearchDocPage MUST include an "Exportar" button, implemented as a DropdownMenu with two items: "Excel (.xlsx)" and "PDF". The button SHALL be disabled during export in progress. The export SHALL use the current filter state from SearchDocPage. A success toast SHALL confirm download start; an error toast SHALL report failures.

#### Scenario: Export button states

- GIVEN the user is on `/documentos?estado=Pendiente`
- WHEN no export is in progress
- THEN the "Exportar" button is enabled and shows a dropdown on click
- WHEN export is in progress
- THEN the button is disabled with a loading spinner
- WHEN export completes
- THEN a success toast "Descarga iniciada" appears and the button re-enables

#### Scenario: Export error handling

- GIVEN the export API returns a 500 error
- WHEN the user triggers export
- THEN an error toast "Error al exportar. Intente nuevamente." is shown
- AND the export button re-enables for retry

#### Acceptance Criteria

- [ ] `GET /api/documentos/export?format=excel` returns valid .xlsx file matching current filters
- [ ] `GET /api/documentos/export?format=pdf` returns valid PDF with title, timestamp, filters, and table
- [ ] Export button in SearchDocPage shows dropdown (Excel/PDF), disables during export, shows toast feedback
- [ ] Excel and PDF use MIT-licensed libraries (ClosedXML, QuestPDF)
- [ ] Empty result export produces valid file with only headers
