import { useCallback, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  cerrarOirs,
  derivarOirs,
  derivarOirsInterno,
  getOirs,
  getOirsTrazabilidad,
  listOirs,
  listOirsOficina,
  responderOirs,
} from '../lib/api/oirs';
import type {
  DerivarOirsRequest,
  OirsDetalleDto,
  OirsListFilters,
  OirsOficinaFilters,
  ResponderOirsRequest,
} from '../types/oirs';

const DEFAULT_LIST_FILTERS: OirsListFilters = {
  page: 1,
  pageSize: 20,
};

const DEFAULT_OFICINA_FILTERS: OirsOficinaFilters = {
  page: 1,
  pageSize: 20,
};

export function useOirsList(initial?: Partial<OirsListFilters>) {
  const [filters, setFiltersState] = useState<OirsListFilters>({
    ...DEFAULT_LIST_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['oirs', 'list', filters],
    queryFn: () => listOirs(filters),
    placeholderData: (prev) => prev,
  });

  const setFilters = useCallback((partial: Partial<OirsListFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: partial.page ?? 1 }));
  }, []);

  const resetFilters = useCallback(() => {
    setFiltersState(DEFAULT_LIST_FILTERS);
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  const setPageSize = useCallback((pageSize: number) => {
    setFiltersState((prev) => ({ ...prev, pageSize, page: 1 }));
  }, []);

  return { ...query, filters, setFilters, resetFilters, setPage, setPageSize };
}

export function useOirsOficina(initial?: Partial<OirsOficinaFilters>) {
  const [filters, setFiltersState] = useState<OirsOficinaFilters>({
    ...DEFAULT_OFICINA_FILTERS,
    ...initial,
  });

  const query = useQuery({
    queryKey: ['oirs', 'oficina', filters],
    queryFn: () => listOirsOficina(filters),
    placeholderData: (prev) => prev,
  });

  const setFilters = useCallback((partial: Partial<OirsOficinaFilters>) => {
    setFiltersState((prev) => ({ ...prev, ...partial, page: partial.page ?? 1 }));
  }, []);

  const resetFilters = useCallback(() => {
    setFiltersState(DEFAULT_OFICINA_FILTERS);
  }, []);

  const setPage = useCallback((page: number) => {
    setFiltersState((prev) => ({ ...prev, page }));
  }, []);

  const setPageSize = useCallback((pageSize: number) => {
    setFiltersState((prev) => ({ ...prev, pageSize, page: 1 }));
  }, []);

  return { ...query, filters, setFilters, resetFilters, setPage, setPageSize };
}

export function useOirsDetail(id: string | null) {
  return useQuery({
    queryKey: ['oirs', 'detail', id],
    queryFn: () => getOirs(id!),
    enabled: !!id,
  });
}

export function useOirsTrazabilidad(id: string | null) {
  return useQuery({
    queryKey: ['oirs', 'trazabilidad', id],
    queryFn: () => getOirsTrazabilidad(id!),
    enabled: !!id,
  });
}

function useOirsMutation<TArgs extends { id: string }>(mutationFn: (args: TArgs) => Promise<OirsDetalleDto>) {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn,
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['oirs', 'list'] });
      queryClient.invalidateQueries({ queryKey: ['oirs', 'oficina'] });
      queryClient.invalidateQueries({ queryKey: ['oirs', 'detail', variables.id] });
      queryClient.invalidateQueries({ queryKey: ['oirs', 'trazabilidad', variables.id] });
    },
  });
}

export function useDerivarOirs() {
  return useOirsMutation(({ id, req }: { id: string; req: DerivarOirsRequest }) => derivarOirs(id, req));
}

export function useDerivarOirsInterno() {
  return useOirsMutation(({ id, req }: { id: string; req: DerivarOirsRequest }) => derivarOirsInterno(id, req));
}

export function useResponderOirs() {
  return useOirsMutation(({ id, req }: { id: string; req: ResponderOirsRequest }) => responderOirs(id, req));
}

export function useCerrarOirs() {
  return useOirsMutation(({ id }: { id: string }) => cerrarOirs(id));
}
