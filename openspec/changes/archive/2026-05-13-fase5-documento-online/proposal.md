# Proposal: Módulo 6 — Documento Online

## Intent

Enable visualization and editing of .docx documents online using templates associated with document formats. Users open a document, the system loads the matching template, and an embedded editor provides WYSIWYG editing with version history, PDF export, and dynamic field insertion.

## Scope

### In Scope
- Template loading by document `Formato` (e.g., RESOLUCION.docx)
- Embedded .docx editor in browser (ACEOFFIX or alternative)
- WYSIWYG editing: text, formatting, tables, images
- Save with auto-versioning; persistent storage as full .docx copies
- PDF export and print preview
- Dynamic field insertion (date, document number, correlative)
- Version history list + restore (admin-only restore)
- Role-based edit/view permissions (reusing existing RBAC)
- Auto-attach saved .docx as Adjunto on the parent Documento

### Out of Scope
- Real-time collaborative editing (co-authoring)
- FirmaGob integration (handled by Módulo 18)
- Template management UI (admin-managed via file system/config)
- Delta-based version storage (full copies only)
- Mobile-optimized editor

## Capabilities

### New Capabilities
- **`documento-online`**: Online .docx editor module — template loading, WYSIWYG editing, save with versioning, PDF export, dynamic fields, role-based permissions

### Modified Capabilities
- **`document-detail`**: Adds a 7th "Documento Online" tab (`?tab=doconline`) to the existing six-tab detail page
- **`document-registration`**: Minor — Documento entity gains optional `DocumentoOnline` navigation property and `TieneDocumentoOnline` flag

## Approach

**Backend (Clean Architecture)**:
- **Domain**: `DocumentoOnline` entity linked to `Documento` (1:1), `VersionDocumentoOnline` entity, `PlantillaDocumento` value object linking `Formato` → template path
- **Application**: CQRS commands/queries under `Documentos/Online/` — `GetDocumentoOnline`, `CreateDocumentoOnline`, `SaveDocumentoOnline`, `ExportDocumentoOnlinePdf`, `ListVersiones`, `RestaurarVersion`
- **Infrastructure**: File system storage for templates (.docx) and version files, `IPlantillaResolver` by format, LibreOffice/OpenXML SDK for PDF conversion, EF Core configs + migration
- **Api**: Controller endpoints under `/api/documentos/{id}/online` per the api/specs.md contract

**Frontend (Atomic Design)**:
- `RichTextEditor` molecule (ACEOFFIX embed or Canvas-based fallback)
- `DocOnlineTab` organism composing editor + toolbar + version drawer
- Integrated as a lazy-loaded tab in `DocDetailPage` at `?tab=doconline`

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `DocFlow.Domain/Entities/` | New | DocumentoOnline, VersionDocumentoOnline, PlantillaDocumento |
| `DocFlow.Domain/Enums/` | New | EstadoDocumentoOnline (Borrador/Guardado/Firmado) |
| `DocFlow.Application/Documentos/Online/` | New | Commands, Queries, DTOs, Validators |
| `DocFlow.Infrastructure/Data/Configurations/` | New | EF Core configs for new entities |
| `DocFlow.Infrastructure/FileStorage/` | Modified | Template resolver, version file storage |
| `DocFlow.Api/Controllers/` | New | DocumentoOnlineController (6 endpoints) |
| `ui/src/components/molecules/RichTextEditor.tsx` | New/Modified | ACEOFFIX integration or Canvas editor |
| `ui/src/components/organisms/DocOnlineTab.tsx` | New | Editor + toolbar + version drawer |
| `ui/src/pages/DocDetailPage.tsx` | Modified | Adds 7th tab `doconline` |
| `ui/src/lib/api/documentos.ts` | Modified | New API functions for online module |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| ACEOFFIX unknown product/API — no public SDK or docs found | High | Research ACEOFFIX. If unavailable, fallback to OnlyOffice Document Server (open-source, self-hosted, .docx-native) or CKEditor with docx import/export |
| PDF conversion fidelity (complex .docx layouts) | Medium | Use LibreOffice headless for server-side conversion; accept minor fidelity loss for edge cases |
| Large .docx files causing upload timeouts | Low | Enforce 50 MB limit, use chunked upload if needed, show progress indicator |
| Template resolution ambiguity when Documento has no Formato | Low | Default to blank editor with warning toast; allow manual template selection |

## Rollback Plan

- **Database**: Migration is additive (new tables only). Rollback via `dotnet ef database update <previous-migration>`.
- **Frontend**: The `doconline` tab is conditionally rendered. Removing the route registration and tab entry reverts to the existing six-tab detail page.
- **File storage**: Version files are isolated in a `documentos-online/` directory. No existing files affected.

## Dependencies

- **LibreOffice** (headless) or **OpenXML SDK** for docx → PDF conversion
- **ACEOFFIX** (to be verified) or **OnlyOffice Document Server** as alternative editor
- Existing `Documento` entity with `Formato` property (already exists)
- Existing `Adjunto` entity for auto-attachment (already exists)
- Existing RBAC roles: Administrador, Usuario, Operador (reused)
- Fase 5 (Detalle de Documento) — must be completed first since DocOnline integrates as a tab

## Success Criteria

- [ ] User opens a Documento, navigates to "Documento Online" tab, template loads by Formato
- [ ] Editor allows WYSIWYG editing (text, format, tables, images)
- [ ] Save creates a new version; version history lists all versions with dates/users
- [ ] Admin can restore any previous version (confirmation required)
- [ ] Export to PDF produces a downloadable file
- [ ] Dynamic fields (fecha, número, correlativo) insert correctly into the document
- [ ] Unauthorized users see read-only mode with badge
- [ ] Auto-save creates an Adjunto linked to the parent Documento
- [ ] All 6 API endpoints return correct responses per api/specs.md contract
