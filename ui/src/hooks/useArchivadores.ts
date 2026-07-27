import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getArchivadores,
  createArchivador,
  registrarPrestamo,
  registrarDevolucion,
} from '../lib/api/archivadores';
import type {
  ArchiverFilters,
  CrearArchivadorRequest,
  PrestarRequest,
} from '../types/archivador';

// ─── List ────────────────────────────────────────────────────────────────

const DEFAULT_FILTERS: ArchiverFilters = {
  pagina: 1,
  tamanoPagina: 20,
};

export function useArchivadoresList() {
  const [filtros, setFiltrosState] = useState<ArchiverFilters>(DEFAULT_FILTERS);

  const queryKey = ['archivadores', filtros] as const;

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => getArchivadores(filtros),
  });

  const setFiltros = useCallback((partial: Partial<ArchiverFilters>) => {
    setFiltrosState((prev) => ({ ...prev, ...partial, pagina: 1 }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(DEFAULT_FILTERS);
  }, []);

  const handlePaginaChange = useCallback((pagina: number) => {
    setFiltrosState((prev) => ({ ...prev, pagina }));
  }, []);

  const handleTamanoPaginaChange = useCallback((tamanoPagina: number) => {
    setFiltrosState((prev) => ({ ...prev, tamanoPagina, pagina: 1 }));
  }, []);

  return {
    data,
    isLoading,
    isError,
    error,
    filtros,
    setFiltros,
    resetFiltros,
    handlePaginaChange,
    handleTamanoPaginaChange,
  };
}

// ─── Mutations ───────────────────────────────────────────────────────────

export function useCreateArchivador() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: CrearArchivadorRequest) => createArchivador(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['archivadores'] });
    },
  });
}

export function useRegistrarPrestamo() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      req,
    }: {
      id: string;
      req: PrestarRequest;
    }) => registrarPrestamo(id, req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['archivadores'] });
    },
  });
}

export function useRegistrarDevolucion() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => registrarDevolucion(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['archivadores'] });
    },
  });
}
