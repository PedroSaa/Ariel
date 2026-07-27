import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getExpedientes,
  getExpediente,
  createExpediente,
  updateExpediente,
  addDocumentoToExpediente,
  removeDocumentoFromExpediente,
  getHitos,
  createHito,
  updateHito,
  getTree,
  getBitacora,
  getHistorial,
  addTarea,
  completarTarea,
} from '../lib/api/expedientes';
import type {
  ExpedienteFilters,
  CrearExpedienteRequest,
  ActualizarExpedienteRequest,
  ExpedienteDocumentoRequest,
  CrearHitoRequest,
  ActualizarHitoRequest,
  CrearTareaRequest,
} from '../types/expediente';

// ─── List ────────────────────────────────────────────────────────────────

const DEFAULT_FILTERS: ExpedienteFilters = {
  pagina: 1,
  tamanoPagina: 20,
};

export function useExpedientesList() {
  const [filtros, setFiltrosState] = useState<ExpedienteFilters>(DEFAULT_FILTERS);

  const queryKey = ['expedientes', filtros] as const;

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => getExpedientes(filtros),
  });

  const setFiltros = useCallback((partial: Partial<ExpedienteFilters>) => {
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

// ─── Detail ──────────────────────────────────────────────────────────────

export function useExpedienteDetalle(id: string) {
  return useQuery({
    queryKey: ['expedientes', id],
    queryFn: () => getExpediente(id),
    enabled: !!id,
  });
}

// ─── Tree ────────────────────────────────────────────────────────────────

export function useExpedienteTree(id: string) {
  return useQuery({
    queryKey: ['expedientes', id, 'tree'],
    queryFn: () => getTree(id),
    enabled: !!id,
  });
}

// ─── Hitos ───────────────────────────────────────────────────────────────

export function useExpedienteHitos(id: string) {
  return useQuery({
    queryKey: ['expedientes', id, 'hitos'],
    queryFn: () => getHitos(id),
    enabled: !!id,
  });
}

// ─── Bitácora ────────────────────────────────────────────────────────────

export function useExpedienteBitacora(
  id: string,
  params?: { desde?: string; hasta?: string; pagina?: number; tamanoPagina?: number },
) {
  return useQuery({
    queryKey: ['expedientes', id, 'bitacora', params],
    queryFn: () => getBitacora(id, params),
    enabled: !!id,
  });
}

// ─── Historial ───────────────────────────────────────────────────────────

export function useExpedienteHistorial(id: string) {
  return useQuery({
    queryKey: ['expedientes', id, 'historial'],
    queryFn: () => getHistorial(id),
    enabled: !!id,
  });
}

// ─── Mutations ───────────────────────────────────────────────────────────

export function useCreateExpediente() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: CrearExpedienteRequest) => createExpediente(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['expedientes'] });
    },
  });
}

export function useUpdateExpediente() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, req }: { id: string; req: ActualizarExpedienteRequest }) =>
      updateExpediente(id, req),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes'] });
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useAddDocumento() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      req,
    }: {
      id: string;
      req: ExpedienteDocumentoRequest;
    }) => addDocumentoToExpediente(id, req),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useRemoveDocumento() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, docId }: { id: string; docId: string }) =>
      removeDocumentoFromExpediente(id, docId),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useCreateHito() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, req }: { id: string; req: CrearHitoRequest }) =>
      createHito(id, req),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useUpdateHito() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      hitoId,
      req,
    }: {
      id: string;
      hitoId: string;
      req: ActualizarHitoRequest;
    }) => updateHito(id, hitoId, req),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useCreateTarea() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, req }: { id: string; req: CrearTareaRequest }) =>
      addTarea(id, req),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}

export function useCompletarTarea() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, tareaId }: { id: string; tareaId: string }) =>
      completarTarea(id, tareaId),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({ queryKey: ['expedientes', variables.id] });
    },
  });
}
