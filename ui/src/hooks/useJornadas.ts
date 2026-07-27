import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listJornadas,
  getJornada,
  crearJornada,
  actualizarJornada,
  cambiarEstadoJornada,
} from '../lib/api/rrhh';
import type {
  JornadaFilters,
  CrearJornadaRequest,
  ActualizarJornadaRequest,
} from '../types/rrhh';

// ─── Jornadas ────────────────────────────────────────────────────────────────

const DEFAULT_JORNADA_FILTERS: JornadaFilters = { page: 1, pageSize: 20 };

export function useJornadasList(initial?: Partial<JornadaFilters>) {
  const [filters, setFiltersState] = useState<JornadaFilters>({
    ...DEFAULT_JORNADA_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['rrhh', 'jornadas', filters],
    queryFn: () => listJornadas(filters),
  });

  const setFilters = useCallback((partial: Partial<JornadaFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  return { ...query, filters, setFilters, setPage };
}

export function useJornada(id: string | null) {
  return useQuery({
    queryKey: ['rrhh', 'jornadas', id],
    queryFn: () => getJornada(id!),
    enabled: !!id,
  });
}

function useJornadaMutation<TArgs>(mutationFn: (args: TArgs) => Promise<unknown>) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rrhh', 'jornadas'] });
    },
  });
}

export function useCrearJornada() {
  return useJornadaMutation((req: CrearJornadaRequest) => crearJornada(req));
}

export function useActualizarJornada() {
  return useJornadaMutation(({ id, req }: { id: string; req: ActualizarJornadaRequest }) =>
    actualizarJornada(id, req),
  );
}

export function useCambiarEstadoJornada() {
  return useJornadaMutation(({ id, activa }: { id: string; activa: boolean }) =>
    cambiarEstadoJornada(id, { activa }),
  );
}
