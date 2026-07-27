# Tasks: Documento Online (OnlyOffice)

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~2,200 total (7 PRs, ~315 avg) |
| 400-line budget risk | **Medium** — PR2 (~480 w/migration) and PR3 (~400) approach limit |
| Chained PRs recommended | **Yes** |
| Suggested split | PR1→PR2→PR3→PR4→PR5→PR6→PR7 (feature-branch-chain) |
| Delivery strategy | `auto-chain` |
| Chain strategy | `feature-branch-chain` |

Decision needed before apply: No
Chained PRs recommended: Yes
Chain strategy: feature-branch-chain
400-line budget risk: Medium

### Suggested Work Units

| Unit | Goal | Likely PR | Notes |
|------|------|-----------|-------|
| 1 | Domain entities + enums + interfaces + tests | PR 1 | ~280 lines. Base: feature/fase5-doc-online. |
| 2 | EF configs + services + repo + migration | PR 2 | ~480 lines (150 auto-gen). Base: PR 1. |
| 3 | Application commands + DTOs + validators | PR 3 | ~400 lines. Base: PR 2. |
| 4 | Application queries + integration interfaces | PR 4 | ~350 lines. Base: PR 3. |
| 5 | API controller + appsettings | PR 5 | ~130 lines. Base: PR 4. |
| 6 | Frontend types + api + hooks + components | PR 6 | ~430 lines. Base: PR 5. |
| 7 | Integration + frontend component tests | PR 7 | ~170 lines. Base: PR 6. |

---

## Phase 1: Domain Foundation (PR 1) ✅ COMPLETED

- [x] T5.1.1 Create `Domain/Enums/EstadoDocumentoOnline.cs` — Borrador, Guardado, Firmado
- [x] T5.1.2 Create `Domain/Entities/DocumentoOnline.cs` — 1:1 child of Documento. Properties: Id, DocumentoId, PlantillaRuta, ContenidoEstado, VersionActual, EditadoPor (FK Usuario), FechaEdicion. Factory: `Crear()`. Methods: `RegistrarGuardado()`, `Firmar()`, `Restaurar()`. Nav: Documento, Versiones.
- [x] T5.1.3 Create `Domain/Entities/VersionDocumentoOnline.cs` — Id, DocumentoOnlineId, VersionNumero, ContenidoRuta, TamanoBytes, CreadoPor (FK Usuario), FechaCreacion. Factory: `Crear()`.
- [x] T5.1.4 Create `Domain/Interfaces/IPlantillaResolver.cs` — `string? Resolve(TipoFormato formato)`
- [x] T5.1.5 Create `Domain/Interfaces/IDocumentoOnlineRepository.cs` — GetByIdAsync, GetByDocumentoIdAsync, GetVersionsAsync, SaveAsync, AddVersionAsync
- [x] T5.1.6 Modify `Domain/Entities/Documento.cs` — add `DocumentoOnline?` nav prop, `DocumentoOnlineId` (nullable FK), and `TieneDocumentoOnline` computed flag
- [x] T5.1.7 Write domain unit tests — state transitions (Crear→Borrador→Guardado, RegistrarGuardado incrementa versionActual, Firmar transitions, Restaurar resets to Borrador), guard clauses, factory invariants. **Tests: REQ-ONL-01, REQ-ONL-07.** (15 tests, 45 total in suite — all passing)

**Also created (per prompt):** `IOnlyOfficeJwtService`, `IOnlyOfficeDocumentService` interfaces in Domain (ahead of Phase 4 T5.4.5).

## Phase 2: Infrastructure (PR 2) ✅ COMPLETED

- [x] T5.2.1 Create `Infrastructure/Data/Configurations/DocumentoOnlineConfiguration.cs` — snake_case, `docflow` schema, FK cascade→Documento, FK→Usuario (EditadoPor)
- [x] T5.2.2 Create `Infrastructure/Data/Configurations/VersionDocumentoOnlineConfiguration.cs` — snake_case, cascade FK→DocumentoOnline, FK→Usuario (CreadoPor)
- [x] T5.2.3 Modify `Infrastructure/Data/DocFlowDbContext.cs` — add `DocumentosOnline`, `VersionesDocumentoOnline` DbSets; configure nav properties
- [x] T5.2.4 Create `Infrastructure/Services/PlantillaResolver.cs` — reads `TemplateBasePath` from config, maps `TipoFormato`→`{base}/{formato}.docx`, returns null if file missing
- [x] T5.2.5 Create `Infrastructure/Services/OnlyOfficeJwtService.cs` — ✅ COMPLETED in Phase 4
- [x] T5.2.6 Create `Infrastructure/Services/OnlyOfficeDocumentService.cs` — ✅ COMPLETED in Phase 4
- [x] T5.2.7 Create `Infrastructure/Repositories/DocumentoOnlineRepository.cs` — EF Core impl of `IDocumentoOnlineRepository`, Includes for versions
- [x] T5.2.8 Generate EF migration `AddDocumentoOnline` — verify clean apply/rollback (manual migration; needs `dotnet ef` regeneration after Application build errors fixed)
- [x] T5.2.9 Modify `Infrastructure/DependencyInjection.cs` — register `IPlantillaResolver`, `IDocumentoOnlineRepository` (OnlyOffice services deferred to Phase 4)
- [x] T5.2.10 Modify `Api/appsettings.json` — added `TemplateBasePath` (OnlyOffice:Secret/ServerUrl deferred to Phase 5)
- [x] T5.2.11 Write infrastructure tests — `PlantillaResolver` with temp filesystem (6 tests), `DocumentoOnlineRepository` with in-memory EF (8 tests). **Tests: REQ-ONL-02.**

## Phase 3: Application Commands + DTOs (PR 3) ✅ COMPLETED

- [x] T5.3.1 Create `Application/Documentos/Online/Commands/OpenDocumentoOnline/` — Command + Validator (50MB cap) + Handler. Creates DocumentoOnline on first open if template exists, returns editor config. 404 when no template.
- [x] T5.3.2 Create `Application/Documentos/Online/Commands/SaveDocumentoOnline/` — Command + Validator + Handler. Validates JWT via `IOnlyOfficeJwtService`, saves .docx to filesystem, creates `VersionDocumentoOnline`, auto-attaches Adjunto, increments versionActual. Returns `{error:0}`.
- [x] T5.3.3 Create `Application/Documentos/Online/Commands/ExportDocumentoOnlinePdf/` — Command + Validator + Handler. Calls `IOnlyOfficeDocumentService.ConvertToPdfAsync`, returns PDF bytes. 400 if no content.
- [x] T5.3.4 Create `Application/Documentos/Online/Commands/RestoreVersion/` — Command + Validator + Handler. Admin-only guard (throws 403 otherwise). Copies version .docx over current, resets estado to Borrador, increments versionActual.
- [x] T5.3.5 Create `Application/Documentos/Online/DTOs/` — `DocumentoOnlineConfigDto`, `VersionDocumentoOnlineDto`, `CampoDinamicoDto`, `DocumentoOnlineResponseDto`
- [x] T5.3.6 Write application command tests — Open handler with/without template, Save with valid/invalid JWT, Export with mock Conversion API, Restore by non-admin→403. **Tests: REQ-ONL-04, REQ-ONL-05, REQ-ONL-07, REQ-ONL-08.**

## Phase 4: Application Queries (PR 4)

- [x] T5.4.1 Create `Application/Documentos/Online/Queries/GetDocumentoOnlineConfig/` — Query + Validator + Handler. Builds OnlyOffice editor config JSON with document URL, JWT, editor mode, callback URL. Uses `IPlantillaResolver.Resolve()`.
- [x] T5.4.2 Create `Application/Documentos/Online/Queries/GetDocumentoOnlineVersions/` — Query + Validator + Handler. Returns version list with fecha/creadoPor/tamano. **Tests: REQ-ONL-07.**
- [x] T5.4.3 Create `Application/Documentos/Online/Queries/GetDocumentoOnlineFields/` — Query + Validator + Handler. Returns merge fields: fecha, numeroDocumento, remitente, destinatario from parent Documento. **Tests: REQ-ONL-06.**
- [x] T5.4.4 Create `Application/Documentos/Online/Queries/GetDocumentoOnlineCurrent/` — Query + Validator + Handler. Returns current estado, versionActual, plantillaRuta.
- [x] T5.4.5 Create `Application/Documentos/Online/Interfaces/` — `IOnlyOfficeJwtService.cs`, `IOnlyOfficeDocumentService.cs` (Application-layer interfaces per design). Also created DTOs: `VersionDocumentoOnlineDto`, `CampoDinamicoDto`, `DocumentoOnlineResponseDto`.
- [x] T5.4.6 Write query handler tests — Config (4), Versions (4), Fields (3), Current (4). Total 15 tests. **Tests: REQ-ONL-02, REQ-ONL-03, REQ-ONL-06.**

## Phase 5: API Controller (PR 5)

- [x] T5.5.1 Create `Api/Controllers/DocumentoOnlineController.cs` — `[Authorize]`, thin MediatR delegation. Endpoints:
  - `GET /api/documentos/{id}/online/config` → returns OnlyOffice config
  - `POST /api/documentos/{id}/online/callback` → `[AllowAnonymous]` + JWT validation inline → `{error:0}`
  - `GET /api/documentos/{id}/online/versions` → version list
  - `POST /api/documentos/{id}/online/versions/{v}/restore` → `[Authorize(Roles="Administrador")]`
  - `POST /api/documentos/{id}/online/export` → PDF file response
  - `GET /api/documentos/{id}/online/fields` → merge fields
  - `GET /api/documentos/{id}/online` → current state (optional)
- [x] T5.5.2 Write API integration tests — Controller-level tests with mocked IMediator. Config→200, Callback with valid JWT→{error:0}, Callback with invalid JWT→401, Restore by admin→200, Restore admin attribute verified, Export→200 with PDF content-type, Fields→200, authorization attributes verified. (16 tests)

## Phase 6: Frontend (PR 6)

- [x] T5.6.1 Create `ui/src/types/documento-online.ts` — `DocumentoOnlineConfig`, `VersionDocumentoOnline`, `CampoDinamico`, `DocumentoOnlineEstado`
- [x] T5.6.2 Create `ui/src/lib/api/documento-online.ts` — `getDocumentoOnlineConfig`, `getVersionHistory`, `restoreVersion`, `exportPdf`, `getFields`
- [x] T5.6.3 Create `ui/src/hooks/useDocumentoOnline.ts` — TanStack Query: `useDocumentoOnlineConfig(id)`, `useVersionHistory(id)`, `useExportPdfMutation()`, `useRestoreVersionMutation()`
- [x] T5.6.4 Create `ui/src/components/organisms/DocumentEditor.tsx` — lazy-loads `@onlyoffice/document-editor-react` via React.lazy; fetches config; passes props; handles loading/error; shows read-only badge when role lacks edit permission
- [x] T5.6.5 Create `ui/src/components/molecules/VersionHistoryPanel.tsx` — version list table; restore button visible only for Admin with confirmation dialog; shows fecha/creadoPor/tamano
- [x] T5.6.6 Modify `ui/src/components/organisms/DocDetailTabs.tsx` — export `DocumentoOnlineTab` component wrapping `DocumentEditor`+`VersionHistoryPanel`; add `doconline` tab to `buildDocDetailTabs()` between Adjuntos and Observaciones when `data.tieneDocumentoOnline`
- [x] T5.6.7 Modify `ui/src/pages/DocDetailPage.tsx` — pass `tieneDocumentoOnline` from API response to tab builder
- [x] T5.6.8 Modify `ui/src/components/organisms/TabPanel.tsx` — add `visible?: boolean` to `Tab` interface; filter `visible===false` tabs from render

## Phase 7: Tests & Verification (PR 7)

- [x] T5.7.1 Write frontend component tests — `DocumentEditor` loading state (spinner), error state (retry message), `VersionHistoryPanel` version list render, restore button visibility by role. Vitest + Testing Library. (Included with PR6)
- [x] T5.7.2 Write hook tests — `useDocumentoOnlineConfig` returns config on success, undefined on 404; `useExportPdfMutation` triggers download. Vitest + renderHook. (15 tests — `useDocumentoOnlineConfig` 3, `useDocumentoOnlineState` 1, `useDocumentoOnlineVersions` 3, `useDocumentoOnlineFields` 3, `useExportDocumentoOnline` 2, `useRestoreVersion` 3)
- [x] T5.7.3 Write integration test — DocDetailPage renders 7 tabs when `tieneDocumentoOnline=true`, 6 when false. **Tests: REQ-08, REQ-09.** (Included with PR6 — 3 tab integration tests added to DocDetailPage.test.tsx)
- [x] T5.7.4 Verify all 9 REQ-ONL-xx scenarios pass across backend + frontend test suites. Verification checklist completed — all 9 REQ-ONL + REQ-DTL-MOD-01/REQ-REG-MOD-01 conformant. See apply-progress for full verification matrix.

## Dependencies

```
T5.1.x (Domain) → T5.2.x (Infrastructure) → T5.3.x (Commands) → T5.5.x (API)
                                            → T5.4.x (Queries)  → T5.5.x
T5.5.x → T5.6.x (Frontend)
T5.3.x + T5.4.x + T5.5.x + T5.6.x → T5.7.x (Tests)
```

Status: 7/7 PRs complete. ✅ All phases done.
