import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listProveedores,
  getProveedor,
  createProveedor,
  updateProveedor,
  activateProveedor,
  deactivateProveedor,
  verifyChileProveedor,
} from '../lib/api/proveedores';
import type {
  CrearProveedorRequest,
  ActualizarProveedorRequest,
  VerificarRequest,
  ProveedorFilters,
} from '../types/proveedor';

// ─── List ──────────────────────────────────────────────────────────────────────

const DEFAULT_FILTERS: ProveedorFilters = {
  page: 1,
  pageSize: 20,
  incluirInactivos: false,
};

export function useProveedoresList() {
  const [filtros, setFiltrosState] = useState<ProveedorFilters>(DEFAULT_FILTERS);

  const queryKey = ['proveedores', filtros] as const;

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => listProveedores(filtros),
  });

  const setFiltros = useCallback((partial: Partial<ProveedorFilters>) => {
    setFiltrosState((prev) => ({ ...prev, ...partial, page: 1 }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(DEFAULT_FILTERS);
  }, []);

  const handlePaginaChange = useCallback((pagina: number) => {
    setFiltrosState((prev) => ({ ...prev, page: pagina }));
  }, []);

  const handleTamanoPaginaChange = useCallback((tamanoPagina: number) => {
    setFiltrosState((prev) => ({ ...prev, pageSize: tamanoPagina, page: 1 }));
  }, []);

  const toggleInactivos = useCallback(() => {
    setFiltrosState((prev) => ({
      ...prev,
      incluirInactivos: !prev.incluirInactivos,
      page: 1,
    }));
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
    toggleInactivos,
  };
}

// ─── Detail (single query) ─────────────────────────────────────────────────────

export function useProveedor(id: string | null) {
  return useQuery({
    queryKey: ['proveedores', id],
    queryFn: () => getProveedor(id!),
    enabled: !!id,
  });
}

// ─── Create ────────────────────────────────────────────────────────────────────

export function useCrearProveedor() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: CrearProveedorRequest) => createProveedor(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['proveedores'] });
    },
  });
}

// ─── Update ────────────────────────────────────────────────────────────────────

export function useActualizarProveedor() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      req,
    }: {
      id: string;
      req: ActualizarProveedorRequest;
    }) => updateProveedor(id, req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['proveedores'] });
    },
  });
}

// ─── Toggle (activate / deactivate) ────────────────────────────────────────────

export function useToggleProveedor() {
  const queryClient = useQueryClient();

  const activate = useMutation({
    mutationFn: (id: string) => activateProveedor(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['proveedores'] });
    },
  });

  const deactivate = useMutation({
    mutationFn: (id: string) => deactivateProveedor(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['proveedores'] });
    },
  });

  return { activate, deactivate };
}

// ─── ChileProveedor verification ───────────────────────────────────────────────

export function useVerificarChileProveedor() {
  return useMutation({
    mutationFn: (req: VerificarRequest) => verifyChileProveedor(req),
  });
}
