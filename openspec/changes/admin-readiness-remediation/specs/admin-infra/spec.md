# Admin Infrastructure Specification

## Purpose

Persistence infrastructure for the admin DbContext: migration strategy and source-of-truth discipline.

## Requirements

### Requirement: Single Canonical Migration Directory

EF Core migrations for the admin module MUST reside in a single `Infrastructure/Migrations/` directory. The DbContext MUST be configured with an explicit `MigrationsAssembly` to prevent convention-based split-brain.

#### Scenario: MigrationsAssembly configured
- GIVEN the Infrastructure `DependencyInjection` setup
- WHEN DbContext options are built
- THEN `MigrationsAssembly` is set to `DocFlow.Infrastructure`

#### Scenario: No duplicate migration directories
- GIVEN the project has been consolidated
- WHEN `dotnet ef migrations list` executes
- THEN all migrations are listed from `Infrastructure/Migrations/`
- AND `Data/Migrations/` does not exist

### Requirement: Post-Consolidation Snapshot Validity

After moving migration files, the snapshot file MUST be regenerated from the canonical location. The build MUST pass and the migration list MUST be consistent.

#### Scenario: Build succeeds after consolidation
- GIVEN migration files have been moved to `Infrastructure/Migrations/`
- WHEN `dotnet build` runs
- THEN build succeeds with no EF Core warnings about ambiguous locations

#### Scenario: Migration list is consistent
- GIVEN the consolidated directory
- WHEN `dotnet ef migrations list` executes
- THEN the output matches the expected migration history
