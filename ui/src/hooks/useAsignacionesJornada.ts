import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listAsignacionesJornada,
  crearAsignacionJornada,
  finalizarAsignacionJornada,
  eliminarAsignacionJornada,
} from '../lib/api/rrhh';
import type {
  AsignacionJornadaFilters,
  CrearAsignacionJornadaRequest,
  FinalizarAsignacionJornadaRequest,
} from '../types/rrhh';

// ─── Asignaciones Jornada ─────────────────────────────────────────────────────

const DEFAULT_ASIGNACION_FILTERS: AsignacionJornadaFilters = { page: 1, pageSize: 20 };

export function useAsignacionesJornadaList(initial?: Partial<AsignacionJornadaFilters>) {
  const [filters, setFiltersState] = useState<AsignacionJornadaFilters>({
    ...DEFAULT_ASIGNACION_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['rrhh', 'asignaciones-jornada', filters],
    queryFn: () => listAsignacionesJornada(filters),
  });

  const setFilters = useCallback((partial: Partial<AsignacionJornadaFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  return { ...query, filters, setFilters, setPage };
}

function useAsignacionMutation<TArgs>(mutationFn: (args: TArgs) => Promise<unknown>) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rrhh', 'asignaciones-jornada'] });
    },
  });
}

export function useCrearAsignacionJornada() {
  return useAsignacionMutation((req: CrearAsignacionJornadaRequest) =>
    crearAsignacionJornada(req),
  );
}

export function useFinalizarAsignacionJornada() {
  return useAsignacionMutation(({ id, req }: { id: string; req: FinalizarAsignacionJornadaRequest }) =>
    finalizarAsignacionJornada(id, req),
  );
}

export function useEliminarAsignacionJornada() {
  return useAsignacionMutation((id: string) => eliminarAsignacionJornada(id));
}
