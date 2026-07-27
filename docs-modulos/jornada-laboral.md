# Módulo Jornada Laboral (RRHH)

## Qué es

Gestiona la **jornada de trabajo** de los funcionarios: define plantillas de
horario, las asigna a personas o departamentos con vigencia, y calcula el
**cumplimiento diario** comparando los marcajes reales contra la jornada
esperada. Se apoya en el módulo de [Marcaje](marcaje.md).

Se organiza en tres fases:

### Fase A — Configuración de jornadas
Definición de plantillas de jornada con bloques horarios por día de la semana
(ej. lunes a viernes 08:30–17:30). Cada jornada tiene estado (activa/inactiva).

### Fase B — Asignación
Asignación de una jornada a un **funcionario** o a un **departamento** completo,
con fecha de vigencia (inicio y fin opcional). Permite finalizar o eliminar
asignaciones.

### Fase C — Cumplimiento
Cálculo del cumplimiento diario del funcionario (horas esperadas vs. marcadas,
atrasos, salidas anticipadas) y **resumen de equipo** para jefaturas.

## Entidades y dominio

- `Jornada` — plantilla de horario.
- `JornadaBloque` (value object) — bloque horario dentro de un día.
- `AsignacionJornada` — vínculo jornada ↔ funcionario/departamento con vigencia.
- `DiaSemana`, `NivelAsignacionJornada` — enums.
- `IJornadaRepository`, `IAsignacionJornadaRepository` — contratos.

Carpetas:
- `api/DocFlow.Domain/Entities/RRHH/`
- `api/DocFlow.Domain/ValueObjects/RRHH/`
- `api/DocFlow.Domain/Enums/RRHH/`
- `api/DocFlow.Domain/Interfaces/RRHH/`

## Casos de uso (Application)

- Commands: `CrearJornada`, `ActualizarJornada`, `CambiarEstadoJornada`,
  `AsignarJornada`, `FinalizarAsignacionJornada`, `EliminarAsignacionJornada`.
- Queries: `ListJornadas`, `GetJornada`, `GetAsignacionesJornada`,
  `GetAsignacionJornada`, `GetResumenJornadaDiaria`, `GetResumenEquipoJornada`.
- Servicios: `CalculadoraCumplimientoJornada`, `JornadaTimeZone`.

Carpeta: `api/DocFlow.Application/RRHH/`

## Infraestructura

- `JornadaRepository`, `AsignacionJornadaRepository`.
- Configuraciones EF Core en `Data/Configurations/RRHH/`.
- Migraciones: `AddJornadas`, `AddAsignacionesJornada`.

## API

| Método | Ruta | Descripción |
|--------|------|-------------|
| GET/POST | `/api/jornadas` | Listar / crear jornadas |
| GET/PUT | `/api/jornadas/{id}` | Obtener / actualizar una jornada |
| POST | `/api/jornadas/{id}/estado` | Activar / desactivar |
| GET/POST | `/api/jornadas/asignaciones` | Listar / crear asignaciones |
| POST | `/api/jornadas/asignaciones/{id}/finalizar` | Finalizar asignación |
| DELETE | `/api/jornadas/asignaciones/{id}` | Eliminar asignación |
| GET | `/api/jornadas/cumplimiento/mi-resumen` | Cumplimiento del funcionario |
| GET | `/api/jornadas/cumplimiento/equipo` | Resumen de equipo (jefaturas) |

Controladores: `JornadasController`, `AsignacionesJornadaController`,
`JornadaCumplimientoController` (en `api/DocFlow.Api/Controllers/`).

## Frontend

- Hooks: `useJornadas.ts`, `useAsignacionesJornada.ts`, `useCumplimientoJornada.ts`
- API: `ui/src/lib/api/rrhh.ts`
- Tipos: `ui/src/types/rrhh.ts`
- Páginas: `ui/src/pages/rrhh/jornadas/` (`JornadasPage`, `AsignacionesPage`, `CumplimientoPage`)
- Rutas UI: `/rrhh/jornadas`, `/rrhh/jornadas/asignaciones`, `/rrhh/jornadas/cumplimiento`

## Notas

- Conversión UTC → hora local de Chile centralizada en `JornadaTimeZone`
  (`America/Santiago`, maneja horario de invierno/verano vía ICU).
- El acceso a la vista de equipo requiere el permiso `rrhh.jornadas.gestionar`.
