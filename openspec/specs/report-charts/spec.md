# report-charts Specification

## Purpose

Visual charts for report data using Recharts: bar chart for document distribution by format/state, and pie chart for proportional breakdowns by department/format. Charts render on screen (HTML) only, never embedded in PDF or Excel exports.

## Requirements

### REQ-CHT-01: Bar Chart — Documents by Format/State

The system MUST render a Recharts `<BarChart>` showing document counts by TipoFormato and by Estado for the active report period. Charts SHALL use Recharts (MIT license).

#### Scenario: Bar chart with data

- GIVEN a generated report with documents: OFI=10, NOTA=5, HOJA_RUTA=3
- WHEN ReportsPage renders the bar chart section
- THEN 3 bars display with heights proportional to counts
- AND tooltips show format name and exact count on hover

#### Scenario: Bar chart empty

- GIVEN a report returns zero documents
- WHEN ReportsPage renders the bar chart section
- THEN the chart area shows "Sin datos para mostrar" instead of an empty chart

### REQ-CHT-02: Pie Chart — Distribution by Department/Format

The system MUST render a Recharts `<PieChart>` showing proportional distribution of documents by department or by format, selectable by the user.

#### Scenario: Pie chart by department

- GIVEN a generated report with departments: RRHH=40%, Legal=35%, IT=25%
- WHEN ReportsPage renders the pie chart
- THEN 3 slices display with distinct colors and percentage labels
- AND a legend maps each color to the department name

#### Scenario: Pie chart empty

- GIVEN a report returns zero documents
- WHEN ReportsPage renders the pie chart
- THEN "Sin datos para mostrar" is displayed

### REQ-CHT-03: Screen-Only Rendering

Charts SHALL render only in the browser via React/Recharts. Charts MUST NOT be embedded in PDF or Excel exports. Table data is exported separately via `GET /api/reportes/{id}/descargar`.

#### Scenario: Export excludes charts

- GIVEN a report with bar and pie charts visible on the ReportsPage
- WHEN the user exports to PDF or Excel via the download endpoint
- THEN the exported file contains only the tabular data — no chart images or embedded graphics
