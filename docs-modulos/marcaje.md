# Módulo Marcaje

## Qué es

Permite a cada funcionario **registrar su entrada y salida** durante la jornada
laboral. Es la base de captura de tiempo sobre la que se apoya el módulo de
Jornada Laboral para calcular el cumplimiento.

## Funcionalidades

- Registro de marcaje del tipo **Entrada** o **Salida**.
- Consulta de los marcajes **del día** para el usuario autenticado.
- **Historial** de marcajes por rango de fechas.
- **Resumen por departamento** para jefaturas (vista de equipo).

## Entidades y dominio

- `Marcaje` — registro individual (funcionario, tipo, fecha/hora).
- `TipoMarcaje` — enum (Entrada / Salida).
- `IMarcajeRepository` — contrato de persistencia.

Archivos:
- `api/DocFlow.Domain/Entities/Marcaje.cs`
- `api/DocFlow.Domain/Enums/TipoMarcaje.cs`
- `api/DocFlow.Domain/Interfaces/IMarcajeRepository.cs`

## Casos de uso (Application)

- `RegistrarMarcaje` (Command)
- `GetMarcajesHoy`, `GetMarcajesHistorial`, `GetResumenDepartamentoMarcajes` (Queries)

Carpeta: `api/DocFlow.Application/Marcajes/`

## Infraestructura

- `MarcajeRepository` y `MarcajeConfiguration` (mapeo EF Core).

Carpeta: `api/DocFlow.Infrastructure/{Repositories,Data/Configurations}`

## API (`/api/marcajes`)

| Método | Ruta | Descripción |
|--------|------|-------------|
| POST | `/api/marcajes` | Registra un marcaje (entrada/salida) |
| GET | `/api/marcajes/hoy` | Marcajes del día del usuario |
| GET | `/api/marcajes/historial` | Historial por rango de fechas |
| GET | `/api/marcajes/equipo/resumen` | Resumen del equipo (jefaturas) |

Controlador: `api/DocFlow.Api/Controllers/MarcajesController.cs`

## Frontend

- Hook: `ui/src/hooks/useMarcajes.ts`
- API: `ui/src/lib/api/marcajes.ts`
- Tipos: `ui/src/types/marcajes.ts`
- Páginas: `ui/src/pages/marcajes/` (`MarcajesPage`, `MarcajesHoyPage`, `MarcajesEquipoPage`, `MarcajesView`)

## Notas

- Las fechas se almacenan en UTC y se muestran en hora local de Chile
  (`America/Santiago`).
