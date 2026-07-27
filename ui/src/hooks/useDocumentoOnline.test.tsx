import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import React from 'react';

// ─── Mock the API module ──────────────────────────────────────────────────────

vi.mock('../lib/api/documento-online', () => ({
  getDocumentoOnlineConfig: vi.fn(),
  getDocumentoOnlineState: vi.fn(),
  getDocumentoOnlineVersions: vi.fn(),
  getDocumentoOnlineFields: vi.fn(),
  exportDocumentoOnline: vi.fn(),
  restoreVersion: vi.fn(),
  downloadFile: vi.fn(),
}));

import {
  getDocumentoOnlineConfig,
  getDocumentoOnlineState,
  getDocumentoOnlineVersions,
  getDocumentoOnlineFields,
  exportDocumentoOnline,
  restoreVersion,
  downloadFile,
} from '../lib/api/documento-online';
import {
  useDocumentoOnlineConfig,
  useDocumentoOnlineState,
  useDocumentoOnlineVersions,
  useDocumentoOnlineFields,
  useExportDocumentoOnline,
  useRestoreVersion,
} from './useDocumentoOnline';
import type {
  DocumentoOnlineConfig,
  DocumentoOnlineState,
  VersionDocumentoOnline,
  CampoDinamico,
  RestoreResult,
} from '../types/documento-online';

// ─── Test helpers ─────────────────────────────────────────────────────────────

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function createWrapper() {
  const queryClient = createTestQueryClient();
  return function Wrapper({ children }: { children: ReactNode }) {
    return React.createElement(QueryClientProvider, { client: queryClient }, children);
  };
}

// ─── Mock data ────────────────────────────────────────────────────────────────

const mockConfig: DocumentoOnlineConfig = {
  document: {
    key: 'doc-online-1_3',
    title: 'OFI-2024-0001.docx',
    url: 'https://onlyoffice.example.com/cache/files/doc-1/output.docx',
    fileType: 'docx',
  },
  editorConfig: {
    callbackUrl: 'https://api.example.com/api/documentos/doc-1/online/callback',
    lang: 'es-CL',
    mode: 'edit',
    user: {
      id: 'user-1',
      name: 'Juan Pérez',
    },
  },
  documentType: 'word',
  type: 'desktop',
  token: 'mock-jwt-token',
};

const mockState: DocumentoOnlineState = {
  documentoOnlineId: 'don-1',
  documentoId: 'doc-1',
  estado: 'Guardado',
  versionActual: 3,
  editadoPor: 'user-1',
  nombreEditor: 'Juan Pérez',
  fechaEdicion: '2024-03-15T16:30:00Z',
  editorUrl: 'https://onlyoffice.example.com/editor/doc-1',
};

const mockVersions: VersionDocumentoOnline[] = [
  {
    id: 'v-3',
    versionNumero: 3,
    tamanoBytes: 51200,
    creadoPor: 'user-1',
    nombreCreador: 'Juan Pérez',
    fechaCreacion: '2024-03-16T14:00:00Z',
  },
  {
    id: 'v-2',
    versionNumero: 2,
    tamanoBytes: 48000,
    creadoPor: 'user-1',
    nombreCreador: 'Juan Pérez',
    fechaCreacion: '2024-03-15T16:30:00Z',
  },
  {
    id: 'v-1',
    versionNumero: 1,
    tamanoBytes: 45000,
    creadoPor: null,
    nombreCreador: null,
    fechaCreacion: '2024-03-15T10:00:00Z',
  },
];

const mockFields: CampoDinamico[] = [
  { nombre: 'fecha', valor: '', tipo: 'date' },
  { nombre: 'numeroDocumento', valor: '', tipo: 'text' },
  { nombre: 'remitente', valor: '', tipo: 'text' },
  { nombre: 'destinatario', valor: '', tipo: 'text' },
  { nombre: 'formato', valor: '', tipo: 'text' },
];

const mockRestoreResult: RestoreResult = {
  success: true,
  newVersion: 4,
  message: 'Versión restaurada correctamente.',
};

// ─── Background mock setup ────────────────────────────────────────────────────

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(getDocumentoOnlineConfig).mockResolvedValue(mockConfig);
  vi.mocked(getDocumentoOnlineState).mockResolvedValue(mockState);
  vi.mocked(getDocumentoOnlineVersions).mockResolvedValue(mockVersions);
  vi.mocked(getDocumentoOnlineFields).mockResolvedValue(mockFields);
  vi.mocked(exportDocumentoOnline).mockResolvedValue(new Blob(['pdf-content'], { type: 'application/pdf' }));
  vi.mocked(restoreVersion).mockResolvedValue(mockRestoreResult);
  vi.mocked(downloadFile).mockImplementation(() => {});
});

// ═══════════════════════════════════════════════════════════════════════════════
// useDocumentoOnlineConfig
// ═══════════════════════════════════════════════════════════════════════════════

describe('useDocumentoOnlineConfig', () => {
  it('returns config on success', async () => {
    const { result } = renderHook(() => useDocumentoOnlineConfig('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(result.current.data).toEqual(mockConfig);
    expect(getDocumentoOnlineConfig).toHaveBeenCalledWith('doc-1');
  });

  it('handles API error gracefully', async () => {
    vi.mocked(getDocumentoOnlineConfig).mockRejectedValueOnce(new Error('Network Error'));

    const { result } = renderHook(() => useDocumentoOnlineConfig('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });

  it('is disabled when documentoId is undefined', () => {
    const { result } = renderHook(() => useDocumentoOnlineConfig(undefined), {
      wrapper: createWrapper(),
    });

    expect(result.current.fetchStatus).toBe('idle');
    expect(getDocumentoOnlineConfig).not.toHaveBeenCalled();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useDocumentoOnlineState
// ═══════════════════════════════════════════════════════════════════════════════

describe('useDocumentoOnlineState', () => {
  it('returns state on success', async () => {
    vi.mocked(getDocumentoOnlineState).mockResolvedValue(mockState);

    const { result } = renderHook(() => useDocumentoOnlineState('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(result.current.data).toEqual(mockState);
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useDocumentoOnlineVersions
// ═══════════════════════════════════════════════════════════════════════════════

describe('useDocumentoOnlineVersions', () => {
  it('returns version list on success', async () => {
    const { result } = renderHook(() => useDocumentoOnlineVersions('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(result.current.data).toEqual(mockVersions);
    expect(result.current.data).toHaveLength(3);
    expect(getDocumentoOnlineVersions).toHaveBeenCalledWith('doc-1');
  });

  it('returns empty array when no versions', async () => {
    vi.mocked(getDocumentoOnlineVersions).mockResolvedValue([]);

    const { result } = renderHook(() => useDocumentoOnlineVersions('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(result.current.data).toEqual([]);
    expect(result.current.data).toHaveLength(0);
  });

  it('handles API error', async () => {
    vi.mocked(getDocumentoOnlineVersions).mockRejectedValueOnce(new Error('Server Error'));

    const { result } = renderHook(() => useDocumentoOnlineVersions('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useDocumentoOnlineFields
// ═══════════════════════════════════════════════════════════════════════════════

describe('useDocumentoOnlineFields', () => {
  it('returns 5 fields on success', async () => {
    const { result } = renderHook(() => useDocumentoOnlineFields('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(result.current.data).toEqual(mockFields);
    expect(result.current.data).toHaveLength(5);
    expect(getDocumentoOnlineFields).toHaveBeenCalledWith('doc-1');
  });

  it('contains expected field names', async () => {
    const { result } = renderHook(() => useDocumentoOnlineFields('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    const fieldNames = result.current.data!.map((f) => f.nombre);
    expect(fieldNames).toContain('fecha');
    expect(fieldNames).toContain('numeroDocumento');
    expect(fieldNames).toContain('remitente');
    expect(fieldNames).toContain('destinatario');
    expect(fieldNames).toContain('formato');
  });

  it('handles API error', async () => {
    vi.mocked(getDocumentoOnlineFields).mockRejectedValueOnce(new Error('Not Found'));

    const { result } = renderHook(() => useDocumentoOnlineFields('doc-1'), {
      wrapper: createWrapper(),
    });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useExportDocumentoOnline (useExportPdfMutation)
// ═══════════════════════════════════════════════════════════════════════════════

describe('useExportDocumentoOnline', () => {
  it('triggers download on success', async () => {
    const mockBlob = new Blob(['pdf-content'], { type: 'application/pdf' });
    vi.mocked(exportDocumentoOnline).mockResolvedValue(mockBlob);

    const { result } = renderHook(() => useExportDocumentoOnline(), {
      wrapper: createWrapper(),
    });

    result.current.mutate({ documentoId: 'doc-1', filename: 'OFI-2024-0001.pdf' });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(exportDocumentoOnline).toHaveBeenCalledWith('doc-1');
    expect(downloadFile).toHaveBeenCalledWith(mockBlob, 'OFI-2024-0001.pdf');
  });

  it('returns error state on API failure', async () => {
    vi.mocked(exportDocumentoOnline).mockRejectedValueOnce(new Error('Conversion failed'));

    const { result } = renderHook(() => useExportDocumentoOnline(), {
      wrapper: createWrapper(),
    });

    result.current.mutate({ documentoId: 'doc-1', filename: 'test.pdf' });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
    expect(downloadFile).not.toHaveBeenCalled();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useRestoreVersion (useRestoreVersionMutation)
// ═══════════════════════════════════════════════════════════════════════════════

describe('useRestoreVersion', () => {
  it('calls restore on mutation', async () => {
    const { result } = renderHook(() => useRestoreVersion(), {
      wrapper: createWrapper(),
    });

    result.current.mutate({ documentoId: 'doc-1', version: 2 });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(restoreVersion).toHaveBeenCalledWith('doc-1', 2);
    expect(result.current.data).toEqual(mockRestoreResult);
  });

  it('invalidates queries on success', async () => {
    const queryClient = createTestQueryClient();
    const invalidateSpy = vi.spyOn(queryClient, 'invalidateQueries');

    function Wrapper({ children }: { children: ReactNode }) {
      return React.createElement(QueryClientProvider, { client: queryClient }, children);
    }

    const { result } = renderHook(() => useRestoreVersion(), {
      wrapper: Wrapper,
    });

    result.current.mutate({ documentoId: 'doc-1', version: 2 });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(invalidateSpy).toHaveBeenCalled();
    // The invalidateQueries should target the document's query keys
    const calls = invalidateSpy.mock.calls;
    const hasDocQueryInvalidation = calls.some(
      (call) =>
        call[0] &&
        typeof call[0] === 'object' &&
        'queryKey' in call[0] &&
        Array.isArray(call[0].queryKey) &&
        call[0].queryKey[0] === 'documento-online' &&
        call[0].queryKey[1] === 'doc-1',
    );
    expect(hasDocQueryInvalidation).toBe(true);
  });

  it('handles restore error', async () => {
    vi.mocked(restoreVersion).mockRejectedValueOnce(new Error('Unauthorized'));

    const { result } = renderHook(() => useRestoreVersion(), {
      wrapper: createWrapper(),
    });

    result.current.mutate({ documentoId: 'doc-1', version: 2 });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});
