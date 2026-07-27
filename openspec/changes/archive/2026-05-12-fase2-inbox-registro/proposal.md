# Proposal: Fase 2 — Inbox y Registro

## Intent

Implementar Registro de Documentos (tasks 2.4-2.7): crear docs en 3 flujos — LLEGAN (REC,PAR), CIRCULAN (MEM,DES,CIR,INF), SALEN (OFI,RES,ORD,CAR). Inbox (2.1-2.3) ya implementado al 100% — fuera de alcance.

## Scope

### In Scope
- Expandir `Documento.cs` entity: +10 campos, 3 factory methods por flujo
- `DocumentosController` (5 endpoints: POST, GET list, GET by id, PUT, DELETE)
- CQRS handlers + validators con FluentValidation por flujo
- EF Migration + DocumentoConfiguration update
- Frontend: RegisterDocPage, FormTemplate, DocumentForm, Stepper
- Frontend: API layer (`lib/api/documentos.ts`), types, hooks, route

### Out of Scope
- Inbox features — ya implementados. Documento Online, Búsqueda avanzada, Detalle de Documento — fases posteriores.

## Capabilities

### New
- `document-registration`: Creación con validación por flujo, auto-numeración, manejo de estados.

### Modified
- `domain-entities-phase0`: Documento entity expandida (backward compatible, campos nullable).

## Approach

Split en 2 PRs (~600-800 + ~500-700 líneas).

**PR #1 — Backend:**
1. Expandir `Documento.cs`: +`DestinatarioExterno`, `FechaVencimiento`, `CategoriaId`, `SubcategoriaId`, `Clasificacion`, `Cite`, `DepartamentoOriginadorId`, `MedioEnvio`, `ContactoNombre`, `ContactoRut`, `ContactoResponsable`. Factory methods: `CrearLlegan()` (Pendiente, EsExterno=true), `CrearCirculan()` (Borrador, EsExterno=false), `CrearSalida()` (Borrador, EsExterno=true).
2. EF Migration + `DocumentoConfiguration.cs` update
3. `Application/Documentos/`: Commands (Crear, Actualizar, Eliminar) + Queries (List, Get) + DTOs + Validators
4. `IDocumentoRepository` + `DocumentoRepository` (reusa patrones de Bandeja)
5. `DocumentosController.cs`: POST `/api/documentos`, GET, GET `{id}`, PUT, DELETE

**PR #2 — Frontend:**
1. `types/documento.ts`, `lib/api/documentos.ts`, `hooks/useDocumento.ts`
2. `Stepper.tsx` (3 pasos: Tipo → Datos → Adjuntos/Refs)
3. `FormTemplate.tsx` (layout), `DocumentForm.tsx` (RHF+Zod, schema discriminado por flujo)
4. `RegisterDocPage.tsx` + ruta `/documentos/nuevo?flujo=` con lazy loading

## Affected Areas

| Area | Impact |
|------|--------|
| `Domain/Entities/Documento.cs` | Modified (+10 fields, 3 factories) |
| `Domain/Enums/TipoFormato.cs` | Unchanged (already has all 10) |
| `Infrastructure/Configurations/DocumentoConfiguration.cs` | Modified (+column mappings) |
| `Application/Documentos/` | New (Commands, Queries, DTOs, Validators) |
| `Domain/Interfaces/IDocumentoRepository.cs` | New |
| `Infrastructure/Repositories/DocumentoRepository.cs` | New |
| `Api/Controllers/DocumentosController.cs` | New |
| `ui/src/pages/RegisterDocPage.tsx` | New |
| `ui/src/components/templates/FormTemplate.tsx` | New |
| `ui/src/components/organisms/DocumentForm.tsx` + `Stepper.tsx` | New |
| `ui/src/lib/api/documentos.ts` + `types/documento.ts` + hooks | New |
| `ui/src/routes/index.tsx` | Modified (+route) |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Entity expansion breaks Bandeja queries | Low | Campos nullable, shadow props; BandejaRepository inalterado |
| Auto-número por año+formato no trivial | Med | DB sequence per año o counter app-level con retry |
| CIRCULAN/SALEN state machine difiere de entity actual | Med | Factory methods separadas, no tocar `Crear()` actual |
| Formulario dinámico complejo (3 flujos) | Med | RHF + Zod discriminated union schemas |
| PR excede budget de líneas | High | Split en 2 PRs como está recomendado |

## Rollback Plan

PR #1: `git revert` migration + controller + handlers. Restaurar `Documento.cs` original. PR #2: `git revert` page + components + route. Inbox intacto en ambos casos.

## Dependencies

- Fase 0 entities + Fase 1 auth — ✅ ready
- EF Core migration tooling disponible
- `IBandejaRepository` reusable para lecturas (no requiere repo separado inicialmente)

## Success Criteria

- [ ] POST `/api/documentos` crea documentos en 3 flujos con estado inicial correcto
- [ ] GET `/api/documentos` lista con filtros (formato, estado, fecha, materia)
- [ ] Frontend muestra campos correctos según flujo seleccionado
- [ ] Submit del form crea documento y redirige a `/inbox`
- [ ] Inbox existente funciona sin cambios
