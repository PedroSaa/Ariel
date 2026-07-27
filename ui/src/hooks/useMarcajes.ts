import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  getMarcajesHistorial,
  getMarcajesHoy,
  getResumenEquipoMarcajes,
  registrarMarcaje,
} from '../lib/api/marcajes';
import type {
  HistorialMarcajesParams,
  RegistrarMarcajeRequest,
  ResumenEquipoMarcajesParams,
} from '../types/marcajes';

export function useMarcajesHoy() {
  return useQuery({
    queryKey: ['marcajes', 'hoy'],
    queryFn: getMarcajesHoy,
  });
}

export function useMarcajesHistorial(params: HistorialMarcajesParams) {
  return useQuery({
    queryKey: ['marcajes', 'historial', params],
    queryFn: () => getMarcajesHistorial(params),
  });
}

export function useRegistrarMarcaje() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (request: RegistrarMarcajeRequest) => registrarMarcaje(request),
    onSuccess: async () => {
      await Promise.all([
        queryClient.invalidateQueries({ queryKey: ['marcajes', 'hoy'] }),
        queryClient.invalidateQueries({ queryKey: ['marcajes', 'historial'] }),
      ]);
    },
  });
}

export function useResumenEquipoMarcajes(
  params: ResumenEquipoMarcajesParams,
  enabled = true,
) {
  return useQuery({
    queryKey: ['marcajes', 'equipo', 'resumen', params],
    queryFn: () => getResumenEquipoMarcajes(params),
    enabled,
  });
}

export function canReviewTeamMarcajes(role?: string | null) {
  return role === 'Administrador';
}
