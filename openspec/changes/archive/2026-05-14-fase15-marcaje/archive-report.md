# Archive Report: fase15-marcaje

## Summary
- PR1 delivered: domain entity, enum, repository contract, and domain tests.
- PR2 delivered: application, infrastructure, API, and relational repository verification fixes.
- PR3 delivered: frontend marcajes flow, controller/UI tests, and migration note.
- Final shipped scope: employee self-service marcajes plus `Administrador`-only team summary by department.
- Deferred items: `RRHH`/`Jefatura` expansion, real migration generation/validation, and timezone configuration for `FechaLocal`.
- Final status: ARCHIVED.

## Final Scope
- Employees can register `Entrada` and `Salida` with server-side timestamps.
- Employees can view current-day marks and paged personal history.
- Team summary shipped only as a safe admin-only department summary.
- Broader `control-horario`, reporting, and advanced attendance features remain out of scope.

## Deferred / Follow-up
- Expand review scope beyond `Administrador` only after auth normalization for `RRHH` and `Jefatura`.
- Generate and verify the real `docflow.marcajes` migration.
- Define and wire the application timezone source used for `FechaLocal`.

## Verification Gate
- Verify verdict: PASS WITH WARNINGS.
- Critical issues: None.
- Archive is allowed because verification passed without critical failures.

## Specs Synced
| Spec | Action |
|------|--------|
| `openspec/specs/marcaje-registro/spec.md` | Created from final change spec |
| `openspec/specs/marcaje-ui/spec.md` | Created from final change spec |

## Traceability
| Artifact | Source |
|----------|--------|
| exploration | filesystem only (`openspec/changes/fase15-marcaje/exploration.md`); no dedicated Engram artifact found |
| proposal | Engram #407 |
| specs | Engram #410 (`marcaje-registro`); `marcaje-ui` not found as dedicated Engram artifact |
| design | Engram #412 |
| tasks | Engram #414 |
| verify-report | Engram #425 |
| apply-progress | Engram #418 |

## Archive Result
- Change folder prepared for archive move to `openspec/changes/archive/2026-05-14-fase15-marcaje/`.
- Active change status updated to ARCHIVED before move.
