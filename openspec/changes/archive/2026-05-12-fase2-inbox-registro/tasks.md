# Tasks: Fase 2 — Inbox y Registro

## Review Workload Forecast

| Field | Value |
|-------|-------|
| Estimated changed lines | ~2,200 (PR1 ~1,250 + PR2 ~975) |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1a: Domain+Infra → PR1b: Application → PR1c: Controller+Tests → PR2a: Types+Hooks → PR2b: Components → PR2c: Page |
| Delivery strategy | ask-on-risk |
| Chain strategy | stacked-to-main |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: stacked-to-main
400-line budget risk: High

### Work Units

| Unit | Goal | Lines | Base |
|------|------|-------|------|
| PR1a | Entity expansion + FlowType enums + IDocumentoRepository + config + repo + DI + migration | ~300 | main |
| PR1b | 5 CQRS handlers + 3 flow validators + DTOs | ~450 | main |
| PR1c | DocumentosController (multipart POST) + Api integration tests | ~350 | main |
| PR2a | TS types + API functions + useDocumento hook | ~200 | main |
| PR2b | Stepper + FormTemplate + DocumentForm (RHF+Zod) | ~450 | main |
| PR2c | RegisterDocPage + routing + component tests | ~325 | main |

---

## PR1 — Backend (T2.1.x)

- [x] **T2.1.1** — `Documento.cs`: add 14 nullable fields + CrearLlegan/Crearcirculan/CrearSalida factories. Tests: factory state asserts
- [x] **T2.1.2** — `FlowType.cs` + `TipoDocumentoEnum.cs` enums
- [x] **T2.1.3** — `IDocumentoRepository.cs`: AddAsync, UpdateAsync, DeleteAsync, ListAsync, GetByIdAsync, GetCorrelativoAsync
- [x] **T2.1.4** — `DocumentoConfiguration.cs`: 14 column maps + JSON converter for ParaDestinatarios
- [x] **T2.1.5** — `DocumentoRepository.cs`: EF implementation with paginated filterable ListAsync
- [x] **T2.1.6** — `DependencyInjection.cs`: register IDocumentoRepository
- [x] **T2.1.7** — `CrearDocumento/`: Command + Handler + 3 validators (Llegan/Circulan/Salen). Tests: per-flow rejection
- [x] **T2.1.8** — `ActualizarDocumento/`: partial update command. Tests: partial update + 404
- [x] **T2.1.9** — `EliminarDocumento/`: soft delete command. Tests: sets flag, list excludes
- [x] **T2.1.10** — `GetDocumento/`: query + handler + DTO. Tests: full DTO returned
- [x] **T2.1.11** — `ListDocumentos/`: query with flow/fecha/estado filters + pagination. Tests: flow filter
- [x] **T2.1.12** — DTOs: CrearDocumentoRequest, DocumentoResponse, DocumentoListResponse
- [x] **T2.1.13** — `DocumentosController`: POST (multipart, 201), GET list (filters), GET {id} (200/404), PUT (204), DELETE (204). Integration tests
- [ ] **T2.1.14** — EF migration: `AddDocumentoFlowFields` (requires DB connection — run `dotnet ef migrations add AddDocumentoFlowFields` on target)

## PR2 — Frontend (T2.2.x)

- [x] **T2.2.1** — `types/documento.ts`: FlowType union, CrearDocumentoRequest, DocumentoResponse
- [x] **T2.2.2** — `lib/api/documentos.ts`: createDocumento (multipart), getDocumentos, getDocumento, updateDocumento, deleteDocumento
- [ ] **T2.2.3** — `hooks/useDocumento.ts`: TanStack Query mutations + queries (skipped — logic inlined in RegisterDocPage via useMutation)
- [x] **T2.2.4** — `Stepper.tsx`: configurable steps per flow (LLEGAN=3, CIRC/SAL=2). Tests: step count per flow ✓
- [x] **T2.2.5** — `FormTemplate.tsx`: layout composing Stepper + DocumentForm sections ✓
- [x] **T2.2.6** — `DocumentForm.tsx`: RHF+Zod discriminated union, 3 flow sections, FileUploader, FormData submit ✓
- [x] **T2.2.7** — `RegisterDocPage.tsx`: flow selection → stepper → form → redirect /inbox. Tests: flow switch ✓
- [x] **T2.2.8** — `routes/index.tsx`: add `/documentos/nuevo` lazy route ✓
