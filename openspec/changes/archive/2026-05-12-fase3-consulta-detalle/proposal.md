# Proposal: fase3-consulta-detalle — Consulta y Detalle de Documento

## Intent

Permitir a los usuarios buscar cualquier documento del sistema (sin límite de bandeja personal), ver su detalle completo con pestañas funcionales, y exportar resultados a Excel/PDF.

## Scope

### In Scope
- **Backend**: DocumentsController con endpoint de búsqueda sin restricción de DestinatarioId, filtros avanzados, ordenamiento y paginación
- **Backend**: `GET /api/documentos/{id}` para detalle completo (adjuntos, tareas, historial, obs, refs)
- **Frontend**: SearchDocPage con FilterPanel extendido (remitente, destinatario, estado, departamento, full-text) + DataGrid con sort
- **Frontend**: DocDetailPage con TabPanel standalone + 6 pestañas (Info, Tareas, Adjuntos, Observaciones, Referencias, Historial)
- **Export**: Servicio backend (ClosedXML/QuestPDF) + descarga frontend para Excel y PDF

### Out of Scope
- Filtros guardados / búsquedas recurrentes
- Full-text search en adjuntos
- Export masivo desde bandeja
- Drag & drop de adjuntos en detalle

## Capabilities

### New Capabilities
- `document-search`: Búsqueda avanzada multi-filtro de documentos, ordenamiento por columna, paginación, sin scope de bandeja personal
- `document-detail`: Página de detalle con TabPanel y 6 pestañas funcionales
- `data-export`: Exportación de resultados de búsqueda a Excel (ClosedXML) y PDF (QuestPDF)

### Modified Capabilities
None — todas las capacidades son nuevas. FilterPanel y DataGrid existentes se extienden sin cambio de contrato.

## Approach

**Backend**: Crear `DocumentsController` con `GET /api/documentos` usando query MediatR `SearchDocumentos` + repositorio `IDocumentoRepository.SearchAsync()` sin filtro de DestinatarioId. Reutilizar `DocumentoDetalleDto` en `GET /api/documentos/{id}`. Para export, crear `IExportService` con implementaciones ClosedXML (Excel, MIT) y QuestPDF (PDF, MIT).

**Frontend**: Extender `DataGrid` con sort state (`sortKey`, `sortDir`), indicadores asc/desc, callback `onSort`. Extender `FilterPanel` con prop `mode` para añadir filtros remitente, destinatario, estado, departamento. Extraer tabs de `DocumentoDetalle` a `TabPanel` standalone reusable. Crear `SearchDocPage`, `DocDetailPage`, `DocDetailTemplate`. Hook `useDocumentSearch` (TanStack Query + filtros + sort + paginación). Rutas `/documentos` y `/documentos/:id` (después de `/documentos/nuevo`).

**PR Split** (3 PRs):
1. **PR #1 — Search Backend**: DocumentsController, SearchDocumentos query, DocumentoRepository, DTOs. ~350 líneas.
2. **PR #2 — Search + Detail Frontend**: SearchDocPage, DocDetailPage, TabPanel, DocDetailTemplate, DataGrid sorting, FilterPanel refactor, rutas. ~450 líneas. Si excede budget, dividir en 2a (search) + 2b (detail).
3. **PR #3 — Export**: IExportService, handlers Excel/PDF, endpoint `GET /api/documentos/export`, botón de descarga frontend. ~250 líneas.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `api/DocFlow.Api/Controllers/` | New | `DocumentsController.cs` — search + detail + export endpoints |
| `api/DocFlow.Application/Documentos/` | New | Queries/SearchDocumentos, DTOs, validators |
| `api/DocFlow.Application/Export/` | New | `IExportService`, handlers Excel/PDF |
| `api/DocFlow.Infrastructure/Repositories/` | New | `DocumentoRepository.cs` — búsqueda irrestricta |
| `ui/src/pages/` | New | `SearchDocPage.tsx`, `DocDetailPage.tsx` |
| `ui/src/components/organisms/DataGrid.tsx` | Modified | Sort state, asc/desc indicators, `onSort` callback |
| `ui/src/components/organisms/FilterPanel.tsx` | Modified | `mode` prop para filtros de búsqueda |
| `ui/src/components/organisms/TabPanel.tsx` | New | Standalone tab component extraído de DocumentoDetalle |
| `ui/src/components/organisms/DocumentoDetalle.tsx` | Modified | Delegar tabs a TabPanel |
| `ui/src/components/templates/DocDetailTemplate.tsx` | New | Layout de página de detalle |
| `ui/src/hooks/useDocumentSearch.ts` | New | TanStack Query hook con filtros, sort, paginación |
| `ui/src/lib/api/documentos.ts` | New | Funciones API para search, detail, export |
| `ui/src/routes/index.tsx` | Modified | Rutas `/documentos`, `/documentos/:id` |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Licencia EPPlus v5+ comercial | Low | Usar ClosedXML (MIT) y QuestPDF (MIT) |
| Rendimiento en búsqueda irrestricta | Med | Índices DB; paginación server-side; límite de resultados |
| Colisión ruta `/documentos` con `/documentos/nuevo` | Low | Router: ruta específica `/documentos/nuevo` antes de `/documentos/:id` |
| Extracción TabPanel rompe inbox expand-row | Med | DocumentoDetalle delega a TabPanel internamente, misma API de tabs |

## Rollback Plan

- Cada PR es independiente y revertible sin afectar funcionalidad existente
- BandejaController y sus endpoints no se modifican
- Remover rutas nuevas del router y lazy imports
- Remover paquetes NuGet de export del .csproj si es necesario

## Dependencies

- ClosedXML (NuGet, MIT) para Excel
- QuestPDF (NuGet, MIT) para PDF
- Sin migraciones de BD requeridas (solo lectura)

## Success Criteria

- [ ] `GET /api/documentos?remitente=X&estado=Y&sort=fecha&dir=desc` devuelve resultados paginados sin filtrar por DestinatarioId
- [ ] DataGrid soporta sort por columna con indicador visual asc/desc
- [ ] FilterPanel en modo search expone filtros remitente, destinatario, estado, departamento
- [ ] `/documentos` renderiza SearchDocPage con filtros + DataGrid ordenable + paginación
- [ ] `/documentos/:id` renderiza DocDetailPage con TabPanel y 6 pestañas con datos reales
- [ ] Botón exportar descarga Excel y PDF con los resultados de la búsqueda actual
