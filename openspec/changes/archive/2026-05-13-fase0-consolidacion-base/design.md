# Design: Fase 0 — Consolidación de Base

## Technical Approach

Establish the foundational layer across 3 PRs: (1) test harnesses for both stacks, (2) domain entities + EF configs + migration, (3) UI component library + layout extraction. Each PR delivers an independently verifiable slice. Backend entities follow the established pattern (`private set`, static `Crear()` factory, audit fields, snake_case DB columns). Frontend atoms follow the established pattern (`forwardRef`, Tailwind utility classes, `className` join). Test infrastructure enables TDD for all subsequent phases.

## Architecture Decisions

### Decision: Entity pattern — private setters + static factory

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Public setters | Simple, ORM-friendly | Rejected — no invariants |
| Private setters + static `Crear()` | Encapsulation, domain invariants | **Chosen** — matches existing `Documento`, `Usuario` |
| Constructor with params | Invariants, but awkward reconstruction from EF | Rejected — EF needs parameterless ctor |

**Rationale**: Existing codebase uses `private set` + `private Documento() { }` + `public static Documento Crear(...)`. All 7 new entities MUST follow this pattern. State transitions are methods (`Recibir()`, `Firmar()`, etc.).

### Decision: Enum storage — string conversion in EF

| Option | Tradeoff | Decision |
|--------|----------|----------|
| `int` storage | Compact, fast joins | Rejected — unreadable in DB |
| `string` storage with `HasConversion<string>()` | Human-readable, matches existing `EstadoDocumento`, `TipoFormato` | **Chosen** |

**Rationale**: All existing enums (`EstadoDocumento`, `TipoFormato`, `RolUsuario`) use `HasConversion<string>()` with `HasMaxLength()` in configurations. New enums follow suit.

### Decision: Test project structure — one per layer

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Single test project | Simpler csproj | Rejected — doesn't enforce layer boundaries |
| One project per layer | Clean separation, matches Clean Architecture | **Chosen** — `DocFlow.Domain.Tests`, `DocFlow.Application.Tests`, `DocFlow.Infrastructure.Tests`, `DocFlow.Api.Tests` |

**Rationale**: Matches the convention in `api/AGENTS.md`. Each test project references only its corresponding production project (+ Domain for cross-layer assertions).

### Decision: Frontend component pattern — forwardRef + Tailwind join

| Option | Tradeoff | Decision |
|--------|----------|----------|
| `styled-components` | CSS-in-JS, theming | Rejected — project uses Tailwind |
| Tailwind utility arrays joined by space | Matches existing `Button`, `Input`, `Badge` | **Chosen** |
| `cva` (class-variance-authority) | Type-safe variants | Rejected — overkill for this phase, adds dep |

**Rationale**: All 5 existing atoms (`Button`, `Input`, `Select`, `Badge`, `Spinner`) use `forwardRef`, `interface Props`, `className` string join, and `displayName`. New atoms follow identical pattern.

### Decision: Layout extraction — compose, don't duplicate

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Keep Header/Sidebar inline in AppLayout | Simplest, zero risk | Rejected — blocks reuse |
| Extract to organisms, AppLayout composes them | Clean separation, matches atomic design | **Chosen** |

**Rationale**: Current `AppLayout.tsx` has sidebar + header inline. Extract `Header.tsx` and `Sidebar.tsx` as organisms preserving exact same UI. `AppLayout` becomes `Header + Sidebar + Outlet`. Zero behavior change.

### Decision: AuthLayout — centered, brand-focused

| Option | Tradeoff | Decision |
|--------|----------|----------|
| Full-page layout with centered card | Clean, matches most auth patterns | **Chosen** |
| Split-screen (form + illustration) | More visually rich | Rejected — premature, AuthLayout can evolve later |

## Data Flow

```
PR0: Test Infrastructure
├── Backend: xUnit projects → DocFlow.sln
└── Frontend: vitest.config.ts → setup.ts → test-utils.tsx

PR1: Backend Entities
├── Domain/Enums/  → 5 new enums
├── Domain/Entities/ → 7 new entity classes (Crear factory)
├── Infrastructure/Data/Configurations/ → 7 EF configs
├── Infrastructure/Data/DocFlowDbContext.cs → +7 DbSets
├── Infrastructure/Data/Migrations/ → AddPhase0Entities
└── Domain.Tests + Infrastructure.Tests → entity + migration tests

PR2: Frontend Foundation
├── atoms/ → 9 new atoms + index.ts barrel
├── molecules/ → FormField, SearchBar, FileUploader + index.ts update
├── organisms/ → Header, Sidebar, TabPanel
├── templates/ → AppLayout (refactored) + AuthLayout (new)
└── Tests → component render + integration
```

## File Changes

| File | Action | Description |
|------|--------|-------------|
| **PR0 — Test Infrastructure** | | |
| `api/DocFlow.Domain.Tests/DocFlow.Domain.Tests.csproj` | Create | xUnit test project, references Domain |
| `api/DocFlow.Domain.Tests/DomainSmokeTests.cs` | Create | Smoke test: asserts harness compiles and runs |
| `api/DocFlow.Application.Tests/DocFlow.Application.Tests.csproj` | Create | xUnit test project, references Application |
| `api/DocFlow.Application.Tests/ApplicationSmokeTests.cs` | Create | Smoke test for Application layer |
| `api/DocFlow.Infrastructure.Tests/DocFlow.Infrastructure.Tests.csproj` | Create | xUnit test project, references Infrastructure (InMemory provider for integration) |
| `api/DocFlow.Infrastructure.Tests/InfrastructureSmokeTests.cs` | Create | Smoke test: can create DbContext with InMemory |
| `api/DocFlow.Api.Tests/DocFlow.Api.Tests.csproj` | Create | xUnit + WebApplicationFactory test project |
| `api/DocFlow.Api.Tests/ApiSmokeTests.cs` | Create | Smoke test: app builds and responds |
| `api/DocFlow.sln` | Modify | Add 4 test project references |
| `ui/vitest.config.ts` | Modify | Add react plugin, jsdom environment, setup file, path alias |
| `ui/src/test/setup.ts` | Create | MSW server setup, afterEach cleanup |
| `ui/src/test/test-utils.tsx` | Create | Custom render with ThemeProvider + QueryClientProvider wrapper |
| `ui/src/test/setup-smoke.test.tsx` | Create | Smoke test: renders component, mock API callback |
| **PR1 — Backend Entities** | | |
| `api/DocFlow.Domain/Enums/EstadoExpediente.cs` | Create | Pendiente, EnProceso, Cerrado |
| `api/DocFlow.Domain/Enums/EstadoFactura.cs` | Create | PendienteRevision, Validada, Aprobada, Rechazada, Pagada |
| `api/DocFlow.Domain/Enums/EstadoOIRS.cs` | Create | Recibido, EnProceso, Respondido, Cerrado |
| `api/DocFlow.Domain/Enums/TipoDTE.cs` | Create | Factura33, FacturaExenta34, NotaCredito56, NotaDebito61, GuiaDespacho52 |
| `api/DocFlow.Domain/Enums/EstadoArchivador.cs` | Create | Activo, EnPrestamo |
| `api/DocFlow.Domain/Entities/Expediente.cs` | Create | Entity with Crear(), state machine, audit fields |
| `api/DocFlow.Domain/Entities/Hito.cs` | Create | FK to Expediente, MarcarCompletado() |
| `api/DocFlow.Domain/Entities/Proveedor.cs` | Create | RUT unique constraint, Activar/Desactivar |
| `api/DocFlow.Domain/Entities/Factura.cs` | Create | TipoDTE, Proveedor FK, state machine |
| `api/DocFlow.Domain/Entities/Archivador.cs` | Create | anio, mes, caja, state machine |
| `api/DocFlow.Domain/Entities/Prestamo.cs` | Create | FK Archivador + Usuario, fechas |
| `api/DocFlow.Domain/Entities/SolicitudOIRS.cs` | Create | Tipo, Categoria, EstadoOIRS state machine, codigoSeguimiento |
| `api/DocFlow.Infrastructure/Data/Configurations/ExpedienteConfiguration.cs` | Create | snake_case, schema docflow, FKs, indexes |
| `api/DocFlow.Infrastructure/Data/Configurations/HitoConfiguration.cs` | Create | FK to Expediente, cascade |
| `api/DocFlow.Infrastructure/Data/Configurations/ProveedorConfiguration.cs` | Create | RUT unique index, email index |
| `api/DocFlow.Infrastructure/Data/Configurations/FacturaConfiguration.cs` | Create | Proveedor FK, estado index, folio |
| `api/DocFlow.Infrastructure/Data/Configurations/ArchivadorConfiguration.cs` | Create | Composite unique (anio+mes+caja) |
| `api/DocFlow.Infrastructure/Data/Configurations/PrestamoConfiguration.cs` | Create | FKs, date indexes |
| `api/DocFlow.Infrastructure/Data/Configurations/SolicitudOIRSConfiguration.cs` | Create | codigoSeguimiento unique, estado index |
| `api/DocFlow.Infrastructure/Data/DocFlowDbContext.cs` | Modify | Add 7 DbSets |
| `api/DocFlow.Infrastructure/Data/Migrations/<timestamp>_AddPhase0Entities.cs` | Create | EF migration for 7 new tables |
| `api/DocFlow.Domain.Tests/Enums/EstadoExpedienteTests.cs` | Create | Enum value coverage |
| `api/DocFlow.Domain.Tests/Enums/EstadoFacturaTests.cs` | Create | Enum value coverage |
| `api/DocFlow.Domain.Tests/Enums/EstadoOIRSTests.cs` | Create | Enum value coverage |
| `api/DocFlow.Domain.Tests/Enums/TipoDTETests.cs` | Create | Enum value coverage |
| `api/DocFlow.Domain.Tests/Enums/EstadoArchivadorTests.cs` | Create | Enum value coverage |
| `api/DocFlow.Domain.Tests/Entities/ExpedienteTests.cs` | Create | Crear(), state transitions |
| `api/DocFlow.Domain.Tests/Entities/ProveedorTests.cs` | Create | Crear(), Activar, Desactivar |
| `api/DocFlow.Domain.Tests/Entities/FacturaTests.cs` | Create | Crear(), state transitions |
| `api/DocFlow.Infrastructure.Tests/MigrationTests.cs` | Create | Integration: migration applies, seed+query works |
| **PR2 — Frontend Foundation** | | |
| `ui/src/components/atoms/Label.tsx` | Create | Label atom with htmlFor, required indicator |
| `ui/src/components/atoms/Icon.tsx` | Create | Icon atom wrapping SVG sprite, size variants |
| `ui/src/components/atoms/Checkbox.tsx` | Create | Checkbox atom, forwardRef, RHF-compatible |
| `ui/src/components/atoms/Radio.tsx` | Create | Radio atom, forwardRef, group support |
| `ui/src/components/atoms/Toggle.tsx` | Create | Toggle/switch atom, controlled + uncontrolled |
| `ui/src/components/atoms/Tooltip.tsx` | Create | Tooltip atom, hover trigger, ARIA |
| `ui/src/components/atoms/Avatar.tsx` | Create | Avatar atom, image or initials fallback, sizes |
| `ui/src/components/atoms/Divider.tsx` | Create | Divider atom, horizontal/vertical, spacing |
| `ui/src/components/atoms/Datepicker.tsx` | Create | Datepicker atom, native date input + Tailwind styling |
| `ui/src/components/atoms/index.ts` | Modify | Add 9 new atom exports |
| `ui/src/components/molecules/FormField.tsx` | Create | Label + Input + error, RHF register integration |
| `ui/src/components/molecules/SearchBar.tsx` | Create | Icon + Input + debounce + clear button |
| `ui/src/components/molecules/FileUploader.tsx` | Create | Drag&drop zone, max size, accept types, RHF |
| `ui/src/components/molecules/index.ts` | Modify | Add 3 new molecule exports |
| `ui/src/components/organisms/Header.tsx` | Create | Extracted from AppLayout, props: title, userName, userRole, onLogout, actions slot |
| `ui/src/components/organisms/Sidebar.tsx` | Create | Extracted from AppLayout, props: navItems, userName, userRole, brand |
| `ui/src/components/organisms/TabPanel.tsx` | Create | Controlled tabs, ARIA roles, keyboard nav |
| `ui/src/components/organisms/index.ts` | Modify | Add Header, Sidebar, TabPanel exports |
| `ui/src/components/templates/AppLayout.tsx` | Modify | Refactor to compose Header + Sidebar + Outlet |
| `ui/src/components/templates/AuthLayout.tsx` | Create | Centered layout for login, no sidebar, brand logo |
| `ui/src/components/templates/index.ts` | Modify | Add AuthLayout export |
| `ui/src/test/atoms/Label.test.tsx` | Create | Render, htmlFor, required indicator |
| `ui/src/test/atoms/Checkbox.test.tsx` | Create | Render, checked, disabled, onChange |
| `ui/src/test/atoms/Toggle.test.tsx` | Create | Render, on/off, disabled |
| `ui/src/test/atoms/Datepicker.test.tsx` | Create | Render, value, onChange |
| `ui/src/test/molecules/FormField.test.tsx` | Create | RHF integration, error display |
| `ui/src/test/molecules/SearchBar.test.tsx` | Create | Input, debounce, clear |
| `ui/src/test/organisms/Header.test.tsx` | Create | Render with props, logout callback |
| `ui/src/test/organisms/Sidebar.test.tsx` | Create | Render nav items, active state |
| `ui/src/test/organisms/TabPanel.test.tsx` | Create | Tab switching, keyboard nav, ARIA |
| `ui/src/test/templates/AuthLayout.test.tsx` | Create | Render centered, no sidebar |
| `ui/src/test/templates/AppLayout.test.tsx` | Create | Compose Header + Sidebar, Outlet renders |

## Interfaces / Contracts

### Domain Enums

```csharp
// DocFlow.Domain/Enums/EstadoExpediente.cs
namespace DocFlow.Domain.Enums;
public enum EstadoExpediente { Pendiente, EnProceso, Cerrado }

// DocFlow.Domain/Enums/EstadoFactura.cs
namespace DocFlow.Domain.Enums;
public enum EstadoFactura { PendienteRevision, Validada, Aprobada, Rechazada, Pagada }

// DocFlow.Domain/Enums/EstadoOIRS.cs
namespace DocFlow.Domain.Enums;
public enum EstadoOIRS { Recibido, EnProceso, Respondido, Cerrado }

// DocFlow.Domain/Enums/TipoDTE.cs
namespace DocFlow.Domain.Enums;
public enum TipoDTE { Factura33, FacturaExenta34, NotaCredito56, NotaDebito61, GuiaDespacho52 }

// DocFlow.Domain/Enums/EstadoArchivador.cs
namespace DocFlow.Domain.Enums;
public enum EstadoArchivador { Activo, EnPrestamo }
```

### Domain Entities (key fields)

```csharp
// Expediente — FK to Usuario (creador), ICollection<Hito>
public class Expediente {
    public Guid Id, string Nombre, string? Descripcion,
    EstadoExpediente Estado, Guid CreadoPor,
    DateTime CreadoEn, DateTime ActualizadoEn,
    ICollection<Hito> Hitos
    // Crear(), IniciarProceso(), Cerrar()
}

// Hito — FK to Expediente
public class Hito {
    public Guid Id, Guid ExpedienteId, string Nombre,
    string? Descripcion, DateOnly Fecha, bool Completado,
    DateTime CreadoEn
    // Crear(), MarcarCompletado()
}

// Proveedor — RUT unique, soft toggle active/inactive
public class Proveedor {
    public Guid Id, string Rut, string Nombre, string? Giro,
    string? Direccion, string? Telefono, string? Email,
    string? Contacto, bool Activo,
    DateTime CreadoEn, DateTime ActualizadoEn
    // Crear(), Activar(), Desactivar()
}

// Factura — FK to Proveedor, TipoDTE, state machine
public class Factura {
    public Guid Id, TipoDTE TipoDTE, int Folio,
    Guid ProveedorId, decimal Monto,
    EstadoFactura Estado, DateTime FechaEmision,
    DateTime CreadoEn, DateTime ActualizadoEn,
    Proveedor Proveedor
    // Crear(), Validar(), Aprobar(), Rechazar(motivo), RegistrarPago()
}

// Archivador — composite unique (anio+mes+caja)
public class Archivador {
    public Guid Id, int Anio, int Mes, int Caja,
    string? Descripcion, EstadoArchivador Estado,
    DateTime CreadoEn, DateTime ActualizadoEn,
    ICollection<Prestamo> Prestamos
    // Crear(), Prestar(), Devolver()
}

// Prestamo — FK to Archivador + Usuario
public class Prestamo {
    public Guid Id, Guid ArchivadorId, Guid UsuarioId,
    DateTime FechaPrestamo, DateTime? FechaDevolucion,
    string? Observacion, DateTime CreadoEn
    // Crear(), RegistrarDevolucion()
}

// SolicitudOIRS — auto codigoSeguimiento, 20-day plazo
public class SolicitudOIRS {
    public Guid Id, string Tipo, string Categoria,
    string NombreSolicitante, string EmailSolicitante,
    string Materia, string? Descripcion,
    EstadoOIRS Estado, string CodigoSeguimiento,
    DateOnly FechaPlazoLegal, string? Respuesta,
    DateTime CreadoEn, DateTime ActualizadoEn,
    Guid? AsignadoAId, Usuario? AsignadoA
    // Crear(), Derivar(), Responder(), Cerrar()
}
```

### Frontend Atoms (key interfaces)

```typescript
// Label
interface LabelProps extends LabelHTMLAttributes<HTMLLabelElement> {
  required?: boolean;
}

// Icon
interface IconProps {
  name: string; size?: 'sm' | 'md' | 'lg'; className?: string;
}

// Checkbox
interface CheckboxProps extends InputHTMLAttributes<HTMLInputElement> {
  label?: string; error?: boolean;
}

// Radio
interface RadioOption { value: string; label: string; }
interface RadioProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'onChange'> {
  name: string; options: RadioOption[]; value?: string; onChange?: (value: string) => void;
}

// Toggle
interface ToggleProps { checked: boolean; onChange: (checked: boolean) => void;
  label?: string; disabled?: boolean; className?: string; }

// Tooltip
interface TooltipProps { content: string; children: React.ReactNode; position?: 'top' | 'bottom' | 'left' | 'right'; }

// Avatar
interface AvatarProps { src?: string; alt?: string; name?: string; size?: 'sm' | 'md' | 'lg'; className?: string; }

// Divider
interface DividerProps { orientation?: 'horizontal' | 'vertical'; spacing?: 'sm' | 'md' | 'lg'; className?: string; }

// Datepicker
interface DatepickerProps extends Omit<InputHTMLAttributes<HTMLInputElement>, 'type'> {
  value?: string; onChange?: (value: string) => void; error?: boolean;
}
```

### Frontend Molecules

```typescript
// FormField — wraps RHF register
interface FormFieldProps {
  label: string; name: string; type?: string; error?: string;
  register?: UseFormRegister<any>; required?: boolean;
  placeholder?: string; className?: string;
}

// SearchBar
interface SearchBarProps {
  value: string; onChange: (value: string) => void;
  placeholder?: string; debounceMs?: number; className?: string;
}

// FileUploader
interface FileUploaderProps {
  onFiles: (files: File[]) => void; maxFileSizeMB?: number;
  accept?: string; maxFiles?: number; className?: string;
}
```

## Testing Strategy

| Layer | What to Test | Approach |
|-------|-------------|----------|
| Domain Unit | Enum values, entity Crear(), state transitions, validations | xUnit + FluentAssertions, one test class per entity |
| Infrastructure Integration | Migration applies, seed+query, FK constraints | InMemory SQLite or Testcontainers, one test class |
| Frontend Unit | Each atom renders, variants, disabled, accessibility props | Vitest + Testing Library, one test per component |
| Frontend Integration | FormField + RHF register, SearchBar debounce, FileUploader drag, AppLayout composition | Vitest + Testing Library + user-event |
| API Smoke | App starts, health endpoint | WebApplicationFactory, single smoke test |

## Migration / Rollout

**PR0 (test infra)**: No migration. Additive only — test projects and config files.

**PR1 (backend entities)**:
- Generate single EF Core migration `AddPhase0Entities` — **additive only**, no data loss
- 7 new tables in `docflow` schema: `expedientes`, `hitos`, `proveedores`, `facturas`, `archivadores`, `prestamos`, `solicitudes_oirs`
- Foreign keys to existing `usuarios` table — PostgreSQL compatible (dev), SQL Server compatible (prod)
- Run `dotnet ef database update` in dev environment after merge

**PR2 (frontend)**: No migration. Component files only — zero impact on existing UI behavior (AppLayout refactor preserves identical output).

## Open Questions

- [ ] Should `Datepicker` use a third-party calendar library (e.g., `react-day-picker`) for range selection, or native `<input type="date">` for Phase 0? **Recommendation**: native for now, defer range picker to Phase 1.
- [ ] Should `Icon` use inline SVGs or a sprite sheet? **Recommendation**: inline SVG function map in `Icon.tsx` for Phase 0, migrate to sprite sheet if performance warrants.