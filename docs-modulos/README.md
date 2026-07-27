# Módulos DocFlow Infinity

Esta rama contiene el **proyecto DocFlow Infinity completo** (backend .NET 9 con
Clean Architecture + frontend React) junto con la documentación de los tres
módulos entregados en este hito.

> **Importante:** DocFlow es un monolito modular. Los módulos comparten el mismo
> `Domain`, `Infrastructure`, `DbContext` y contenedor de dependencias, por lo que
> el código se entrega completo: cada módulo necesita el núcleo compartido
> (autenticación, personal, departamentos, EF Core, etc.) para funcionar.

## Módulos documentados

| Módulo | Descripción | Documento |
|--------|-------------|-----------|
| **Marcaje** | Registro de entrada/salida de la jornada de los funcionarios | [marcaje.md](marcaje.md) |
| **Jornada Laboral (RRHH)** | Definición de jornadas, asignación y cumplimiento diario | [jornada-laboral.md](jornada-laboral.md) |
| **Portal Ciudadano / OIRS** | Portal público y gestión de solicitudes ciudadanas (OIRS) | [portal-oirs.md](portal-oirs.md) |

## Arquitectura general

El backend sigue **Clean Architecture** con cuatro capas:

- `DocFlow.Domain` — entidades, value objects, enums e interfaces (sin dependencias externas).
- `DocFlow.Application` — casos de uso con CQRS (MediatR): Commands, Queries, DTOs.
- `DocFlow.Infrastructure` — EF Core (PostgreSQL), repositorios, servicios externos.
- `DocFlow.Api` — controladores ASP.NET Core, autenticación JWT, middleware.

El frontend (`ui/`) es React + TypeScript, con hooks por módulo (`src/hooks`),
clientes de API (`src/lib/api`), tipos (`src/types`) y páginas (`src/pages`).

## Puesta en marcha (resumen)

1. Backend: configurar `ConnectionStrings:DefaultConnection` y `Jwt:Secret`
   (los valores de producción se inyectan por entorno; los archivos versionados
   solo traen defaults de desarrollo).
2. Aplicar migraciones EF Core y levantar `DocFlow.Api`.
3. Frontend: `npm install` y `npm run dev` dentro de `ui/`.
