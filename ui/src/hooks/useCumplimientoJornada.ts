import { useQuery } from '@tanstack/react-query';
import { getMiResumenJornada, getResumenEquipoJornada } from '../lib/api/rrhh';
import type { ResumenEquipoJornadaParams } from '../types/rrhh';

// ─── Mi resumen de jornada ────────────────────────────────────────────────────

export function useMiResumenJornada(fechaDesde: string, fechaHasta: string) {
  return useQuery({
    queryKey: ['rrhh', 'cumplimiento', 'mi-resumen', fechaDesde, fechaHasta],
    queryFn: () => getMiResumenJornada(fechaDesde, fechaHasta),
    enabled: Boolean(fechaDesde && fechaHasta),
  });
}

// ─── Resumen equipo de jornada ────────────────────────────────────────────────

export function useResumenEquipoJornada(
  params: ResumenEquipoJornadaParams,
  enabled = true,
) {
  return useQuery({
    queryKey: ['rrhh', 'cumplimiento', 'equipo', params],
    queryFn: () => getResumenEquipoJornada(params),
    enabled: enabled && Boolean(params.departamentoId && params.fecha),
  });
}
