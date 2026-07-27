import { useCallback, useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getDocDigitalBandeja,
  listDocDigitalDocumentos,
  registrarDocDigital,
  enviarDocDigital,
  getDocDigitalPdfUrl,
  refreshTracking,
} from '../lib/api/docdigital';
import type {
  RegistrarDocDigitalRequest,
  EnviarDocDigitalRequest,
  DocDigitalFilters,
} from '../types/docdigital';

// ─── Query keys ──────────────────────────────────────────────────────────────

const KEYS = {
  bandeja: ['docdigital', 'bandeja'] as const,
  documentos: (filtros: DocDigitalFilters) => ['docdigital', 'documentos', filtros] as const,
};

// ─── Default filters ─────────────────────────────────────────────────────────

const DEFAULT_DOC_FILTERS: DocDigitalFilters = {
  pagina: 1,
  tamanoPagina: 20,
};

// ─── Bandeja (inbox) ─────────────────────────────────────────────────────────

export function useDocDigitalBandeja() {
  return useQuery({
    queryKey: KEYS.bandeja,
    queryFn: () => getDocDigitalBandeja(),
    staleTime: 60_000, // 1 min — inbox doesn't change that fast
  });
}

// ─── Document list (paginated + filterable) ───────────────────────────────────

export function useDocDigitalDocumentos() {
  const [filtros, setFiltrosState] = useState<DocDigitalFilters>(DEFAULT_DOC_FILTERS);
  const queryKey = KEYS.documentos(filtros);

  const { data, isLoading, isError, error } = useQuery({
    queryKey,
    queryFn: () => listDocDigitalDocumentos(filtros),
  });

  const setFiltros = useCallback((partial: Partial<DocDigitalFilters>) => {
    setFiltrosState((prev) => ({ ...prev, ...partial, pagina: 1 }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltrosState(DEFAULT_DOC_FILTERS);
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

// ─── Registrar (mutation) ────────────────────────────────────────────────────

export function useRegistrarDocDigital() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: RegistrarDocDigitalRequest) => registrarDocDigital(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: KEYS.bandeja });
      queryClient.invalidateQueries({ queryKey: ['docdigital', 'documentos'] });
    },
  });
}

// ─── Enviar (mutation) ───────────────────────────────────────────────────────

export function useEnviarDocDigital() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (req: EnviarDocDigitalRequest) => enviarDocDigital(req),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['docdigital', 'documentos'] });
    },
  });
}

// ─── Download PDF (mutation) ─────────────────────────────────────────────────

export function useDocDigitalPdf() {
  return useMutation({
    mutationFn: (id: string) => getDocDigitalPdfUrl(id),
    onSuccess: (objectUrl) => {
      // Trigger browser download
      const a = document.createElement('a');
      a.href = objectUrl;
      a.download = `docdigital-${Date.now()}.pdf`;
      a.click();
      // Revoke after a short delay so the browser can start the download
      setTimeout(() => URL.revokeObjectURL(objectUrl), 1000);
    },
  });
}

// ─── Refresh tracking (mutation) ─────────────────────────────────────────────

export function useRefreshTracking() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (documentoId?: string) =>
      refreshTracking(documentoId ? { documentoId } : {}),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['docdigital', 'documentos'] });
    },
  });
}
