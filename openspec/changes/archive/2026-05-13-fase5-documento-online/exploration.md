# Exploration: fase5-documento-online — Editor Embeddable

## Current State

DocFlow Infinity uses **ACEOFFIX** as the referenced .docx editor in its global specs (`specs.md`, `ui/specs.md`, `api/specs.md`). The `Documento` entity has a `Formato: TipoFormato` field (REC, PAR, MEM, DES, CIR, INF, OFI, RES, ORD, CAR) that would map to templates. The `Adjunto` entity exists for file attachments. `DocDetailPage.tsx` has 6 tabs (Info, Tareas, Adjuntos, Observaciones, Referencias, Historial) and supports lazy-loading via `?tab=` query parameter. The `RichTextEditor` molecule slot exists in the atomic design structure but has no implementation yet.

## Affected Areas

- `specs.md` L398 — ACEOFFIX named as the editor component (needs correction)
- `api/specs.md` L881 — ACEOFFIX referenced as integration
- `ui/specs.md` L470 — `RichTextEditor (o ACEOFFIX embed)` molecule spec
- `ui/src/components/molecules/RichTextEditor.tsx` — Empty slot, will receive the chosen editor
- `ui/src/pages/DocDetailPage.tsx` — Will gain 7th tab `doconline`
- `ui/src/components/organisms/DocDetailTabs.tsx` — `buildDocDetailTabs()` will add a new tab entry
- `api/DocFlow.Domain/Entities/Documento.cs` — `Formato: TipoFormato` drives template selection
- `api/DocFlow.Domain/Entities/Adjunto.cs` — Will receive auto-attached saved .docx files

---

## ACEOFFIX Investigation

### Verdict: DOES NOT EXIST

ACEOFFIX has **zero discoverable public presence**. Searches across Google, DuckDuckGo, npm, GitHub, and general web produced no results for a product, company, SDK, or documentation matching this name.

**Possible explanations:**
1. **Typographical error** — Could be a misspelling of a known editor (e.g., "OnlyOffice" → "AceOffix"? Unlikely; the phonetic distance is too large).
2. **Internal code name** — A placeholder used during early requirements gathering that was never validated.
3. **Local/regional tool** — A Chilean government-specific tool that has no public web presence and is distributed only within government networks. Searches for "ACEOFFIX chile gobierno" returned nothing.

**Conclusion**: ACEOFFIX CANNOT be integrated. The specs MUST be updated to remove this reference and replace it with a real, available product.

---

## Approaches

### 1. OnlyOffice Document Server — RECOMMENDED

OnlyOffice is an open-source collaborative office suite that provides a browser-embeddable Canvas-based WYSIWYG editor with **native .docx/.xlsx/.pptx rendering**. It is the closest functional equivalent to what ACEOFFIX was presumably meant to do.

**Integration model**:
- **Backend**: Deploy OnlyOffice Document Server (Docker container, self-hosted). The .NET backend acts as a proxy/storage layer.
- **Frontend**: Use `@onlyoffice/document-editor-react` npm package to embed the editor in a React component.
- **Data flow**: Template (.docx) stored on backend → Document Server loads it via URL → user edits → save triggers callback to backend → backend stores new version → optional PDF conversion via OnlyOffice Conversion API or LibreOffice headless.

**React component API** (from official docs):
```jsx
import { DocumentEditor } from "@onlyoffice/document-editor-react";

<DocumentEditor
  id="docxEditor"
  documentServerUrl="https://onlyoffice-server.internal/"
  config={{
    document: {
      fileType: "docx",
      key: "unique-document-key",
      title: "RESOLUCION-123.docx",
      url: "https://backend/api/documentos/123/online/template",
    },
    documentType: "word",
    editorConfig: {
      callbackUrl: "https://backend/api/documentos/123/online/callback",
      mode: "edit", // or "view" for read-only
    },
  }}
  events_onDocumentReady={onDocumentReady}
  events_onRequestHistory={onRequestHistory}
  events_onRequestRestore={onRequestRestore}
/>
```

**Key capabilities mapped to requirements**:

| Requirement | OnlyOffice Support |
|---|---|
| Load .docx template by Formato | ✅ Config `document.url` points to backend template endpoint |
| WYSIWYG editing (text, tables, images) | ✅ Full Word-compatible editor, Canvas-rendered |
| Save with versioning | ✅ Callback URL on save → backend stores new .docx |
| PDF export | ✅ Via Conversion API or LibreOffice headless |
| Dynamic field insertion | ✅ Mail Merge feature + Document Builder API |
| Version history | ✅ Built-in `events_onRequestHistory` / `events_onRequestHistoryData` |
| Restore version | ✅ `events_onRequestRestore` callback |
| Read-only mode | ✅ `editorConfig.mode: "view"` |
| Auto-attach as Adjunto | ✅ Backend handles on save callback |

**Dynamic fields via Document Builder API**:
OnlyOffice provides a Document Builder API that can generate .docx files from templates with variable substitution. This can be used server-side to pre-populate fields (date, correlativo, número) before sending the document to the editor, OR the Mail Merge feature can be used client-side.

**Licensing**:
| Edition | License | Concurrent Connections | White Label | Cost |
|---|---|---|---|---|
| Community | AGPL v3 | Up to 20 | No | Free |
| Developer | Proprietary | Per plan | Yes | Paid (contact sales) |
| Enterprise | Proprietary | Per plan | No | Paid |

For a Chilean government system, the **Developer Edition** is the appropriate choice: it provides white labeling (remove OnlyOffice branding), unlimited connections, and dedicated support. The AGPL v3 Community Edition could be used for development/testing but caps at 20 simultaneous connections — insufficient for production government use.

**Pros**:
- Native .docx fidelity (renders OOXML directly, not HTML conversion)
- Full Word-compatible formatting preserved on round-trip
- React component available on npm
- Self-hosted (data never leaves your infrastructure)
- Built-in version history UI
- Mail Merge for dynamic fields
- Conversion API for PDF export
- Mature product (6.5k GitHub stars, 15M+ users worldwide)
- White label in Developer Edition
- Extensive API documentation

**Cons**:
- Additional infrastructure (Docker container for Document Server, ~4GB RAM minimum)
- Developer Edition requires paid license for production
- Learning curve for callback/API integration
- Community Edition connection limit (20) too low for production
- Document Server is a separate Node.js service, adding operational complexity

**Effort**: Medium

---

### 2. CKEditor 5 with Import/Export Plugins

CKEditor 5 is an HTML-based rich text editor with React support (`@ckeditor/ckeditor5-react`). It provides **Import from Word** (DOCX → HTML) and **Export to Word** (HTML → DOCX) via CKEditor Cloud Services (premium).

**How it would work**:
1. Server extracts .docx content → converts to HTML using OpenXML SDK
2. HTML loaded into CKEditor 5
3. User edits in browser (HTML-based WYSIWYG)
4. On save, CKEditor exports HTML → server converts back to .docx using OpenXML SDK
5. PDF export via LibreOffice headless on the server

**Pros**:
- Lightweight React integration
- GPL v2+ license (free)
- Rich plugin ecosystem (tables, images, comments, track changes)
- No additional server infrastructure needed
- Excellent accessibility

**Cons**:
- **NOT .docx-native**: HTML is the editing format, docx is a conversion target
- **Fidelity loss**: Complex formatting (headers/footers, page breaks, section breaks, columns, embedded objects) is lost or degraded in HTML round-trip
- **Import from Word requires premium CKEditor Cloud Services** (or custom OpenXML→HTML converter)
- **Export to Word requires premium token endpoint** (or custom HTML→OpenXML converter)
- **Government document templates** (RESOLUCION, OFICIO, DECRETO) have strict formatting — fidelity loss is unacceptable
- **No built-in version history** — must be custom-built
- **Template fields** — no native mail merge or content control support

**Effort**: High (custom HTML↔docx converters needed, plus version history UI)

---

### 3. TinyMCE with Export Plugins

TinyMCE is another HTML-based rich text editor. Similar architecture to CKEditor 5: HTML editing core, docx handled via import/export plugins.

**Pros**:
- Mature, well-documented React wrapper (`@tinymce/tinymce-react`)
- Export to PDF/Word plugins available
- Self-hosted option (TinyMCE Self-Hosted, MIT-like license for core)
- PowerPaste plugin for Word import

**Cons**:
- Same HTML-centric limitation as CKEditor 5 — NOT .docx-native
- PowerPaste (Word import) is a premium feature
- Export to Word/PDF are premium features
- Fidelity loss on round-trip for complex government templates
- No built-in version history
- Premium features require TinyMCE Cloud or Self-Hosted Premium license

**Effort**: High (same reasons as CKEditor 5)

---

### 4. OpenXML SDK Server-Side (No Visual Editor)

Generate .docx from templates using OpenXML SDK on the .NET backend. The frontend would only have a form/preview, not a visual editor. User fills fields in a form, backend injects them into the template.

This approach is NOT recommended because the proposal explicitly requires WYSIWYG editing, not just field filling. But it could be a fallback if OnlyOffice is rejected.

**Effort**: Medium (but doesn't meet requirements)

---

## Recommendation

**Use OnlyOffice Document Server (Developer Edition)** as the embedded editor for Módulo 6 — Documento Online.

### Rationale

1. **ACEOFFIX does not exist** — there is no choice but to use an alternative.
2. **OnlyOffice is the ONLY option that provides native .docx editing** in the browser with full format fidelity. CKEditor 5 and TinyMCE are HTML editors that convert to/from docx with significant fidelity loss.
3. **Government document templates require pixel-perfect rendering** — headers, footers, page numbers, watermarks, margins, and tables must survive round-trip editing. Only OnlyOffice guarantees this.
4. **Self-hosted** — data stays within the organization's infrastructure, critical for Chilean government compliance.
5. **Built-in version history** — matches the spec requirement exactly.
6. **Mail Merge / Document Builder** — enables dynamic field insertion (fecha, número, correlativo).
7. **React component** — first-class npm package with typed API.

### Editor Comparison Summary

| Criterion | OnlyOffice | CKEditor 5 | TinyMCE | OpenXML SDK |
|---|---|---|---|---|
| Native .docx editing | ✅ Canvas/OOXML | ❌ HTML conversion | ❌ HTML conversion | ❌ No visual editing |
| Fidelity (complex formats) | ✅ High | ⚠️ Medium-Low | ⚠️ Medium-Low | ✅ Perfect (no editing) |
| React component | ✅ npm package | ✅ npm package | ✅ npm package | N/A |
| Version history | ✅ Built-in | ❌ Custom | ❌ Custom | N/A |
| Dynamic fields | ✅ Mail Merge | ❌ Custom | ❌ Custom | ✅ OpenXML |
| PDF export | ✅ Conversion API | ⚠️ Premium plugin | ⚠️ Premium plugin | ✅ LibreOffice |
| Self-hosted | ✅ Docker | ✅ | ✅ (core) | ✅ |
| License cost | Paid (Developer) | Paid (premium features) | Paid (premium features) | Free (MIT) |
| Additional infra | Yes (Document Server) | No | No | No |

### Data Flow (OnlyOffice)

```
User opens Documento → ?tab=doconline
  → GET /api/documentos/{id}/online → returns config (template URL, permissions, key)
  → RichTextEditor mounts <DocumentEditor> with config
  → OnlyOffice Document Server fetches .docx from backend URL
  → User edits in browser (Canvas WYSIWYG)
  → On save, Document Server POSTs to callback URL → backend receives .docx
  → Backend stores new VersionDocumentoOnline + creates Adjunto
  → PDF export: POST /api/documentos/{id}/online/exportar → OnlyOffice Conversion API → return PDF
  → Version restore: POST /api/documentos/{id}/online/versiones/{versionId}/restaurar
```

---

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| **OnlyOffice Developer Edition cost** — unknown pricing, could be barrier for government procurement | Medium | Contact OnlyOffice sales for LATAM/government pricing. Community Edition (free, AGPL) usable for dev/staging but limited to 20 connections. |
| **OnlyOffice Document Server operational complexity** — separate Docker container, Node.js stack, needs monitoring | Medium | Use existing Docker infrastructure. Add health checks. Document setup in DevOps runbook. |
| **Document Server RAM usage** — minimum 4GB recommended, more for concurrent users | Medium | Provision adequate server resources. Monitor usage. Consider clustering for scale. |
| **ACEOFFIX removal from specs** — global specs reference a non-existent product | High | SPECS MUST BE CORRECTED in sdd-spec phase. Update `specs.md`, `ui/specs.md`, `api/specs.md` to reference OnlyOffice. |
| **Mail Merge vs Dynamic Fields** — OnlyOffice Mail Merge uses CSV/JSON recipients, may not align with "insert dynamic field at cursor" UX | Low | Use Document Builder API server-side to pre-populate fields before loading. Alternatively, implement custom plugin. |
| **Callback security** — Document Server callback must be authenticated to prevent unauthorized saves | Medium | Use JWT token validation in callback endpoint. OnlyOffice supports document server ↔ storage server JWT signing. |
| **Large .docx performance** — Canvas rendering of 50MB .docx could be slow | Low | Enforce the proposed 50MB limit. OnlyOffice handles large documents reasonably well per their load test reports. |

---

## Ready for Proposal

**Yes**. The exploration resolves the HIGH risk identified in the proposal (ACEOFFIX unknown). The recommendation is clear: OnlyOffice Document Server (Developer Edition) as the embedded editor. All integration points are documented, the React component exists, and the data flow is defined.

### Specs that MUST be updated in sdd-spec phase
- `specs.md` L398: Replace "ACEOFFIX" with "OnlyOffice Document Server"
- `api/specs.md` L881: Replace "ACEOFFIX" with "OnlyOffice"  
- `ui/specs.md` L470: Replace "ACEOFFIX embed" with "OnlyOffice Document Editor React component"
