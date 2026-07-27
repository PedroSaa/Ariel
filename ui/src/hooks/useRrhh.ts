import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listPermisos,
  getPermiso,
  crearPermiso,
  enviarPermiso,
  aprobarPermiso,
  rechazarPermiso,
  cancelarPermiso,
  listHorasExtras,
  getHorasExtra,
  crearHorasExtra,
  enviarHorasExtra,
  aprobarHorasExtra,
  rechazarHorasExtra,
  cancelarHorasExtra,
} from '../lib/api/rrhh';
import type {
  CrearPermisoRequest,
  CrearHorasExtraRequest,
  HorasExtraFilters,
  PermisoFilters,
  RechazarRequest,
} from '../types/rrhh';

// ─── Permisos ────────────────────────────────────────────────────────────────

const DEFAULT_PERMISO_FILTERS: PermisoFilters = { page: 1, pageSize: 20 };

export function usePermisosList(initial?: Partial<PermisoFilters>) {
  const [filters, setFiltersState] = useState<PermisoFilters>({
    ...DEFAULT_PERMISO_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['rrhh', 'permisos', filters],
    queryFn: () => listPermisos(filters),
  });

  const setFilters = useCallback((partial: Partial<PermisoFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  return { ...query, filters, setFilters, setPage };
}

export function usePermiso(id: string | null) {
  return useQuery({
    queryKey: ['rrhh', 'permisos', id],
    queryFn: () => getPermiso(id!),
    enabled: !!id,
  });
}

function usePermisoMutation<TArgs>(mutationFn: (args: TArgs) => Promise<unknown>) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rrhh', 'permisos'] });
    },
  });
}

export function useCrearPermiso() {
  return usePermisoMutation((req: CrearPermisoRequest) => crearPermiso(req));
}

export function useEnviarPermiso() {
  return usePermisoMutation(({ id }: { id: string }) => enviarPermiso(id));
}

export function useAprobarPermiso() {
  return usePermisoMutation(({ id }: { id: string }) => aprobarPermiso(id));
}

export function useRechazarPermiso() {
  return usePermisoMutation(({ id, req }: { id: string; req: RechazarRequest }) => rechazarPermiso(id, req));
}

export function useCancelarPermiso() {
  return usePermisoMutation(({ id }: { id: string }) => cancelarPermiso(id));
}

// ─── Horas Extras ────────────────────────────────────────────────────────────

const DEFAULT_HORAS_EXTRAS_FILTERS: HorasExtraFilters = { page: 1, pageSize: 20 };

export function useHorasExtrasList(initial?: Partial<HorasExtraFilters>) {
  const [filters, setFiltersState] = useState<HorasExtraFilters>({
    ...DEFAULT_HORAS_EXTRAS_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['rrhh', 'horas-extras', filters],
    queryFn: () => listHorasExtras(filters),
  });

  const setFilters = useCallback((partial: Partial<HorasExtraFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  return { ...query, filters, setFilters, setPage };
}

export function useHorasExtra(id: string | null) {
  return useQuery({
    queryKey: ['rrhh', 'horas-extras', id],
    queryFn: () => getHorasExtra(id!),
    enabled: !!id,
  });
}

function useHorasExtraMutation<TArgs>(mutationFn: (args: TArgs) => Promise<unknown>) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['rrhh', 'horas-extras'] });
    },
  });
}

export function useCrearHorasExtra() {
  return useHorasExtraMutation((req: CrearHorasExtraRequest) => crearHorasExtra(req));
}

export function useEnviarHorasExtra() {
  return useHorasExtraMutation(({ id }: { id: string }) => enviarHorasExtra(id));
}

export function useAprobarHorasExtra() {
  return useHorasExtraMutation(({ id }: { id: string }) => aprobarHorasExtra(id));
}

export function useRechazarHorasExtra() {
  return useHorasExtraMutation(({ id, req }: { id: string; req: RechazarRequest }) => rechazarHorasExtra(id, req));
}

export function useCancelarHorasExtra() {
  return useHorasExtraMutation(({ id }: { id: string }) => cancelarHorasExtra(id));
}
