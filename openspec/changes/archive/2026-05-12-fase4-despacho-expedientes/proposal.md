# Proposal: Fase 4 — Despacho, Expedientes y Archivadores

## Intent

Completar módulos 4 (Expedientes), 7 (Despacho) y 8 (Archivadores). Despacho está al 60% (falta DespacharCommand + workflow). Expedientes y Archivadores al 0% — ni siquiera las entidades de dominio existen. Los 9 flujos especializados se postergan.

## Scope

### In Scope
- **4.1** DespacharCommand + endpoint, derivaciones paralelas (multi-destino), plazos SLA
- **4.3** Verificación de trazabilidad Movimiento + endpoint de trazabilidad completa
- **4.4** CRUD expedientes + tree view: crear/modificar/cambiar estado, vincular/desvincular docs
- **4.5** Hitos (CRUD + completado), tareas de expediente, bitácora automática, historial campo-por-campo
- **4.6** CRUD archivadores: crear/modificar, prestar/devolver, préstamos activos, alertas vencimiento
- **4.7** ExpedientesController + ArchivadoresController con todos los endpoints de specs.md

### Out of Scope
- 9 flujos especializados (Decreto pagos, subsidios, facturas, personal, licitación, transparencia, SAI, libre, DocDigital)
- Workflow de aprobación secuencial multi-paso
- Compartir expediente, referencias entre expedientes, exportación de inventario

## Capabilities

### New Capabilities
- `expediente-management`: CRUD expedientes, tree view docs, bitácora, historial, hitos, tareas
- `archivers-management`: CRUD archivadores, préstamo/devolución, control vencimientos

### Modified Capabilities
- `domain-entities-phase0`: Crear efectivamente Expediente, Hito, Archivador, Prestamo (especificados pero nunca implementados — confirmado por auditoría de filesystem: 0 archivos .cs, 0 DbSets, 0 EF configs)

## Approach

**Corrección crítica:** Las entidades de Fase 0 NO existen en el filesystem. PR1 las crea desde cero con el patrón establecido (`private set` + `static Crear()` + state machine + snake_case EF configs).

- **Despacho**: Extender BandejaController con DespacharCommand. Modelar multi-destino como `List<Guid>` en DerivarDocumentoCommand. Agregar `fechaLimite` opcional y endpoint consulta de vencidos.
- **Expedientes**: Relación M:N con Documento vía join table. Hito con FK + `Completado` flag. Bitácora = registro automático de acciones. Historial = diff campo-por-campo. Tree view = flat list con `parentId`.
- **Archivadores**: Composite unique (año+mes+caja). Préstamo con FK dual + fechas. Endpoint préstamos activos y vencidos (>30 días).

## Affected Areas

| Area | Impact | Key files |
|------|--------|-----------|
| Domain Entities | New | Expediente, Hito, Archivador, Prestamo |
| Domain Enums | New | EstadoExpediente, EstadoArchivador |
| Infrastructure | New/Mod | 4 EF configs, +4 DbSets, 1 migration |
| Application | New/Mod | Expedientes/*, Archivadores/*, DespacharCommand |
| API Controllers | New/Mod | ExpedientesController, ArchivadoresController, BandejaController |
| Frontend | New | 2 pages, 2 organisms, 2 API clients, 2 type files, 2 route registrations |

## PR Strategy

| PR | Depends | Scope | Est. lines |
|----|---------|-------|------------|
| PR1 | — | Domain entities + EF configs + migration | ~400 |
| PR2 | PR1 | Expedientes App Layer (CRUD, tree, bitácora, historial, hitos) | ~600 |
| PR3 | PR1 | Archivadores App Layer (CRUD, préstamos) | ~350 |
| PR4 | PR2+PR3 | API Controllers + Despachar endpoint | ~400 |
| PR5 | PR4 | Despacho enhancements (paralelo, SLA) | ~300 |
| PR6 | PR4 | Frontend Expedientes | ~400 |
| PR7 | PR4 | Frontend Archivadores | ~250 |

PR2∥PR3, PR5 independiente, PR6∥PR7.

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| Entidades Fase 0 nunca existieron | Confirmed | PR1 crea desde cero con tests |
| M:N Expediente-Documento complica tree view | Medium | Join table simple + parentId plano |
| Tareas dual-scope ambiguas | Low | TareaExpediente separada con ExpedienteId |
| PR2 excede 400 líneas | Medium | Se puede splitear PR2 en PR2a (CRUD) + PR2b (hitos/bitácora) |

## Rollback Plan

Cada PR atómico y revertible. PR1: revertir migración. PR2-3: eliminar carpetas Application/. PR4-5: revertir controllers. PR6-7: eliminar páginas + desregistrar rutas.

## Dependencies

- EF Core tooling, PostgreSQL (dev) / SQL Server (prod)
- Patrón CQRS establecido (MediatR + FluentValidation)
- Frontend: React 19, Vite, TypeScript, Tailwind, React Query, React Router

## Success Criteria

- [ ] Migración crea tablas expedientes, hitos, archivadores, prestamos sin errores
- [ ] CRUD expedientes + tree view funcional vía Swagger
- [ ] DespacharDocumento cambia Firmado→Despachado y registra Movimiento
- [ ] CRUD archivadores + préstamo/devolución funcional
- [ ] Frontend muestra páginas Expedientes y Archivadores con datos reales
- [ ] Todos los tests pasan (`dotnet test` + `pnpm test`)
