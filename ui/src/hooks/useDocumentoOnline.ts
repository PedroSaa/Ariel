import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getDocumentoOnlineConfig,
  getDocumentoOnlineState,
  getDocumentoOnlineVersions,
  getDocumentoOnlineFields,
  exportDocumentoOnline,
  restoreVersion,
  downloadFile,
} from '../lib/api/documento-online';

// ─── Config ──────────────────────────────────────────────────────────────────

export function useDocumentoOnlineConfig(documentoId: string | undefined) {
  return useQuery({
    queryKey: ['documento-online', documentoId, 'config'],
    queryFn: () => getDocumentoOnlineConfig(documentoId!),
    enabled: !!documentoId,
    staleTime: 60_000,
  });
}

// ─── Current State ───────────────────────────────────────────────────────────

export function useDocumentoOnlineState(documentoId: string | undefined) {
  return useQuery({
    queryKey: ['documento-online', documentoId, 'state'],
    queryFn: () => getDocumentoOnlineState(documentoId!),
    enabled: !!documentoId,
    staleTime: 30_000,
    refetchInterval: 60_000,
  });
}

// ─── Versions ────────────────────────────────────────────────────────────────

export function useDocumentoOnlineVersions(documentoId: string | undefined) {
  return useQuery({
    queryKey: ['documento-online', documentoId, 'versions'],
    queryFn: () => getDocumentoOnlineVersions(documentoId!),
    enabled: !!documentoId,
    staleTime: 30_000,
  });
}

// ─── Fields ──────────────────────────────────────────────────────────────────

export function useDocumentoOnlineFields(documentoId: string | undefined) {
  return useQuery({
    queryKey: ['documento-online', documentoId, 'fields'],
    queryFn: () => getDocumentoOnlineFields(documentoId!),
    enabled: !!documentoId,
    staleTime: 5 * 60_000,
  });
}

// ─── PDF Export Mutation ─────────────────────────────────────────────────────

export function useExportDocumentoOnline() {
  return useMutation({
    mutationFn: ({
      documentoId,
      filename,
    }: {
      documentoId: string;
      filename: string;
    }) => exportDocumentoOnline(documentoId),
    onSuccess: (blob, { filename }) => {
      downloadFile(blob, filename);
    },
  });
}

// ─── Restore Version Mutation ────────────────────────────────────────────────

export function useRestoreVersion() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentoId,
      version,
    }: {
      documentoId: string;
      version: number;
    }) => restoreVersion(documentoId, version),
    onSuccess: (_data, variables) => {
      queryClient.invalidateQueries({
        queryKey: ['documento-online', variables.documentoId],
      });
    },
  });
}
