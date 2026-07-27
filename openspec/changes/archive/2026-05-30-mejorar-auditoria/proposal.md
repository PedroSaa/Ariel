# Proposal: Mejorar Módulo de Auditoría

## Intent

Audit log shows UUIDs instead of names, no IP/User-Agent (critical for security), free-text filters where dropdowns belong, no visual cue for security events.

## Scope

### In Scope
- DTO enrichment: UsuarioNombre via SeUsuari → SePersonal
- DireccionIp + UserAgent entity fields + migration
- Dropdown endpoint for distinct Accion/Entidad
- Name-based user search filter
- Frontend: UUID→name, dropdowns, color-coded critical actions, IP/UA in modal
- CSV export with pageSize cap + streaming
- Structured Detalle (ValorAnterior/ValorNuevo JSON)

### Out of Scope
- Full-text search, real-time monitoring, retention/archival, cross-entity EntidadId resolver

## Approach

3 slices:

1. **Backend enrichment** (low risk): Nav prop RegistroAuditoria→SeUsuari, EF config, DTO mapping, DireccionIp/UserAgent columns, distinct-values query, nombreUsuario filter, migration.

2. **Frontend overhaul** (low risk): UUID→username, dropdown filters, name input, color-coded badges by action category (security/CRUD/auth), IP/UA in detail modal.

3. **Structured Detalle + Export** (med risk): DetalleAuditoria record, update entity, JSON serialization with plain-text fallback. Export pageSize cap (10K), chunked CSV via IAsyncEnumerable.

## Affected Areas

| Area | Impact | Key Files |
|------|--------|-----------|
| Domain entity | Modified | RegistroAuditoria.cs |
| EF config | Modified | RegistroAuditoriaConfiguration.cs |
| DTO | Modified | RegistroAuditoriaDto.cs |
| Repository (intf + impl) | Modified | IAuditoriaRepository.cs, AuditoriaRepository.cs |
| Queries (List/Get/Export) | Modified | List/Get/ExportAuditoriaQuery |
| CSV service | Modified | AuditoriaCsvService.cs |
| Controller | Modified | AdminAuditoriaController.cs + new `/valores-filtro` |
| Frontend page | Modified | AdminAuditoriaPage.tsx |
| Frontend API client | Modified | adminAuditoriaApi.ts |
| Spec | Modified | openspec/specs/admin-auditoria/spec.md |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Migration conflicts | Med | Backup DB, run isolated |
| Include degrades perf | Med | Index on (UsuarioId, CreadoEn) covers join |
| IP/UA needs changes across all audit call sites | High | Middleware auto-capture via IHttpContextAccessor |
| Structured Detalle breaks existing plain-text entries | Med | Plain-text fallback; migration converts old data |

## Rollback Plan

Slice 1: revert entity/EF/DTO + migration rollback. Slice 2: revert AdminAuditoriaPage.tsx. Slice 3: revert DetalleAuditoria — old entries render as plain text.

## Dependencies

- IHttpContextAccessor registration
- EF migration for new columns + FK

## Success Criteria

- [ ] Usuario column shows full name, not UUID
- [ ] IP + User-Agent visible in detail for new entries
- [ ] Acción/Entidad filters are dropdowns from distinct DB values
- [ ] User filter accepts name substring, matches via SePersonal
- [ ] Security-critical actions (LoginFailed, CuentaBloqueada) use red/orange badges
- [ ] CSV caps at 10K rows, streamed
- [ ] Detalle renders Anterior/Nuevo when available, falls back to plain text
