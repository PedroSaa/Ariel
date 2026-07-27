import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  listEmailCuentas,
  getEmailCuenta,
  createEmailCuenta,
  updateEmailCuenta,
  toggleEmailCuenta,
  testEmailCuentaConnection,
  getBandejaEmail,
  pollEmailCuenta,
  listEmailMensajes,
  processEmailMensaje,
  listEmailPollingLogs,
} from '../lib/api/email';
import type {
  CreateEmailCuentaRequest,
  UpdateEmailCuentaRequest,
  ToggleEmailCuentaRequest,
  EmailFilters,
  EmailPollingLogFilters,
} from '../types/email';

// ─── Query keys ──────────────────────────────────────────────────────────────

const KEYS = {
  cuentas: (incluirInactivas: boolean) => ['email', 'cuentas', { incluirInactivas }] as const,
  cuenta: (id: string) => ['email', 'cuentas', id] as const,
  bandeja: (cuentaId: string) => ['email', 'bandeja', cuentaId] as const,
  mensajes: (filtros: EmailFilters) => ['email', 'mensajes', filtros] as const,
  pollingLogs: (filtros: EmailPollingLogFilters) => ['email', 'polling-logs', filtros] as const,
};

// ─── Default filters ─────────────────────────────────────────────────────────

const DEFAULT_MENSAJES_FILTERS: EmailFilters = {
  pagina: 1,
  tamanoPagina: 20,
};

const DEFAULT_POLLING_LOG_FILTERS: EmailPollingLogFilters = {
  pagina: 1,
  tamanoPagina: 20,
};

// ─── Cuentas list ────────────────────────────────────────────────────────────

export function useEmailCuentas(incluirInactivas = false) {
  return useQuery({
    queryKey: KEYS.cuentas(incluirInactivas),
    queryFn: () => listEmailCuentas(incluirInactivas),
  });
}

// ─── Cuenta by id ────────────────────────────────────────────────────────────

export function useEmailCuenta(id: string | undefined) {
  return useQuery({
    queryKey: KEYS.cuenta(id!),
    queryFn: () => getEmailCuenta(id!),
    enabled: !!id,
  });
}

// ─── Create cuenta ───────────────────────────────────────────────────────────

export function useCreateEmailCuenta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: CreateEmailCuentaRequest) => createEmailCuenta(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['email', 'cuentas'] });
    },
  });
}

// ─── Update cuenta ───────────────────────────────────────────────────────────

export function useUpdateEmailCuenta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, req }: { id: string; req: UpdateEmailCuentaRequest }) =>
      updateEmailCuenta(id, req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['email', 'cuentas'] });
    },
  });
}

// ─── Toggle cuenta ───────────────────────────────────────────────────────────

export function useToggleEmailCuenta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, req }: { id: string; req: ToggleEmailCuentaRequest }) =>
      toggleEmailCuenta(id, req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['email', 'cuentas'] });
    },
  });
}

// ─── Test connection ─────────────────────────────────────────────────────────

export function useTestEmailConnection() {
  return useMutation({
    mutationFn: (id: string) => testEmailCuentaConnection(id),
  });
}

// ─── Bandeja (inbox) ─────────────────────────────────────────────────────────

export function useBandejaEmail(cuentaId: string | undefined) {
  return useQuery({
    queryKey: KEYS.bandeja(cuentaId!),
    queryFn: () => getBandejaEmail(cuentaId!),
    enabled: !!cuentaId,
    staleTime: 30_000,
  });
}

// ─── Poll cuenta ─────────────────────────────────────────────────────────────

export function usePollEmailCuenta() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (cuentaId: string) => pollEmailCuenta(cuentaId),
    onSuccess: (_data, cuentaId) => {
      queryClient.invalidateQueries({ queryKey: ['email', 'bandeja', cuentaId] });
      queryClient.invalidateQueries({ queryKey: ['email', 'mensajes'] });
      queryClient.invalidateQueries({ queryKey: ['email', 'polling-logs'] });
    },
  });
}

// ─── Mensajes list (paginated + filterable) ──────────────────────────────────

export function useEmailMensajes() {
  const [filtros, setFiltrosState] = useState<EmailFilters>(DEFAULT_MENSAJES_FILTERS);
  const queryKey = KEYS.mensajes(filtros);

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => listEmailMensajes(filtros),
  });

  const setFiltros = useCallback((partial: Partial<EmailFilters>) => {
    setFiltrosState((prev) => ({ ...prev, ...partial, pagina: 1 }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(DEFAULT_MENSAJES_FILTERS);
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

// ─── Process mensaje ─────────────────────────────────────────────────────────

export function useProcessEmailMensaje() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (id: string) => processEmailMensaje(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['email', 'mensajes'] });
    },
  });
}

// ─── Polling logs list (paginated + filterable) ──────────────────────────────

export function useEmailPollingLogs() {
  const [filtros, setFiltrosState] = useState<EmailPollingLogFilters>(DEFAULT_POLLING_LOG_FILTERS);
  const queryKey = KEYS.pollingLogs(filtros);

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => listEmailPollingLogs(filtros),
  });

  const setFiltros = useCallback((partial: Partial<EmailPollingLogFilters>) => {
    setFiltrosState((prev) => ({ ...prev, ...partial, pagina: 1 }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(DEFAULT_POLLING_LOG_FILTERS);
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
