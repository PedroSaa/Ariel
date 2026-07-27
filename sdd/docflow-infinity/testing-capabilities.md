# Testing Capabilities

**Project**: docflow-infinity
**Detected**: 2026-05-28
**Strict TDD Mode**: enabled (default fallback; no override marker found)

## Frontend (`ui`)

### Test Runner
- Command: `npm --prefix ui run test`
- Framework: Vitest

### Test Layers
| Layer | Available | Tool |
|-------|-----------|------|
| Unit | ✅ | Vitest |
| Integration | ✅ | Testing Library + jsdom + router/context wrappers |
| E2E | ❌ | — |

### Coverage
- Available: ⚠️ partial
- Command: no dedicated script; coverage provider is not wired into package scripts

### Quality Tools
| Tool | Available | Command |
|------|-----------|---------|
| Linter | ✅ | `npm --prefix ui run lint` |
| Type checker | ✅ | `npm --prefix ui exec tsc -b` (also part of `npm --prefix ui run build`) |
| Formatter | ❌ | — |

## Backend (`api`)

### Test Runner
- Command: `dotnet test api/DocFlow.sln`
- Framework: xUnit

### Test Layers
| Layer | Available | Tool |
|-------|-----------|------|
| Unit | ✅ | xUnit + Moq + FluentAssertions |
| Integration | ✅ | WebApplicationFactory, EF Core InMemory/Sqlite |
| E2E | ❌ | — |

### Coverage
- Available: ✅
- Command: `dotnet test api/DocFlow.sln --collect:"XPlat Code Coverage"`

### Quality Tools
| Tool | Available | Command |
|------|-----------|---------|
| Linter | ❌ | — |
| Type checker | ✅ | `dotnet build api/DocFlow.sln` |
| Formatter | ❌ | — |

## Persistence / Notes

- `openspec/` already exists; no `openspec/config.yaml` was present, so strict TDD is using the default fallback.
- Frontend Vitest uses `jsdom`, `@` path aliases, an OnlyOffice stub, and `src/test/utils.tsx` wrappers for BrowserRouter + QueryClient + AuthProvider.
- `ui/package.json` exposes `dev`, `build`, `lint`, `test`, and `preview`; backend test projects use xUnit + coverlet + InMemory/SQLite.
