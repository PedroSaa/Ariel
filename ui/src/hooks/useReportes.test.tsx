import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, waitFor, act } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import React from 'react';

// ─── Mock the API module ──────────────────────────────────────────────────────

vi.mock('../lib/api/reportes', () => ({
  generarReporte: vi.fn(),
  getReporte: vi.fn(),
  descargarReporte: vi.fn(),
}));

import {
  generarReporte,
  getReporte,
  descargarReporte,
} from '../lib/api/reportes';
import {
  useGenerarReporte,
  useGetReporte,
  useDescargarReporte,
} from './useReportes';
import type { ReporteDto } from '../types/reporte';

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

const mockReporte: ReporteDto = {
  id: '11111111-1111-1111-1111-111111111111',
  tipo: 'Correlativo',
  filtros: '{"correlativoInicio":1,"correlativoFin":100}',
  fechaGeneracion: '2026-05-13T10:00:00Z',
  generadoPorId: 'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa',
  formato: 'Pantalla',
  archivoRuta: null,
  datos: [
    { columnas: { mes: 'Enero', cantidad: 45 } },
    { columnas: { mes: 'Febrero', cantidad: 32 } },
  ],
};

const mockBlob = new Blob(['binary-content'], {
  type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
});

// ─── Background mock setup ────────────────────────────────────────────────────

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(generarReporte).mockResolvedValue(mockReporte);
  vi.mocked(getReporte).mockResolvedValue(mockReporte);
  vi.mocked(descargarReporte).mockResolvedValue(mockBlob);

  // Mock URL static methods for file download tests
  globalThis.URL.createObjectURL = vi.fn(() => 'blob:mock-url');
  globalThis.URL.revokeObjectURL = vi.fn();
});

// ═══════════════════════════════════════════════════════════════════════════════
// useGenerarReporte
// ═══════════════════════════════════════════════════════════════════════════════

describe('useGenerarReporte', () => {
  it('calls generarReporte with correct payload', async () => {
    const { result } = renderHook(() => useGenerarReporte(), {
      wrapper: createWrapper(),
    });

    await act(async () => {
      result.current.mutate({
        tipo: 'Correlativo',
        filtros: { correlativoInicio: 1, correlativoFin: 100 },
        formato: 'Pantalla',
      });
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(generarReporte).toHaveBeenCalledWith({
      tipo: 'Correlativo',
      filtros: { correlativoInicio: 1, correlativoFin: 100 },
      formato: 'Pantalla',
    });
    expect(result.current.data).toEqual(mockReporte);
  });

  it('invalidates reportes queries on success', async () => {
    const queryClient = createTestQueryClient();
    const invalidateSpy = vi.spyOn(queryClient, 'invalidateQueries');

    function Wrapper({ children }: { children: ReactNode }) {
      return React.createElement(QueryClientProvider, { client: queryClient }, children);
    }

    const { result } = renderHook(() => useGenerarReporte(), {
      wrapper: Wrapper,
    });

    await act(async () => {
      result.current.mutate({
        tipo: 'Correlativo',
        filtros: {},
        formato: 'Pantalla',
      });
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(invalidateSpy).toHaveBeenCalledWith({ queryKey: ['reportes'] });
  });

  it('returns error state on API failure', async () => {
    vi.mocked(generarReporte).mockRejectedValueOnce(new Error('Error de validación'));

    const { result } = renderHook(() => useGenerarReporte(), {
      wrapper: createWrapper(),
    });

    await act(async () => {
      result.current.mutate({
        tipo: 'Correlativo',
        filtros: {},
        formato: 'Pantalla',
      });
    });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useGetReporte
// ═══════════════════════════════════════════════════════════════════════════════

describe('useGetReporte', () => {
  it('fetches report by id when enabled', async () => {
    const { result } = renderHook(
      () => useGetReporte('11111111-1111-1111-1111-111111111111'),
      { wrapper: createWrapper() },
    );

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(getReporte).toHaveBeenCalledWith('11111111-1111-1111-1111-111111111111');
    expect(result.current.data).toEqual(mockReporte);
  });

  it('does not fetch when id is null', () => {
    const { result } = renderHook(() => useGetReporte(null), {
      wrapper: createWrapper(),
    });

    expect(result.current.fetchStatus).toBe('idle');
    expect(getReporte).not.toHaveBeenCalled();
  });

  it('returns error state on not found', async () => {
    vi.mocked(getReporte).mockRejectedValueOnce(new Error('No encontrado'));

    const { result } = renderHook(
      () => useGetReporte('nonexistent-id'),
      { wrapper: createWrapper() },
    );

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});

// ═══════════════════════════════════════════════════════════════════════════════
// useDescargarReporte
// ═══════════════════════════════════════════════════════════════════════════════

describe('useDescargarReporte', () => {
  beforeEach(() => {
    vi.mocked(descargarReporte).mockResolvedValue(mockBlob);
  });

  it('calls descargarReporte with correct params and creates object URL', async () => {
    const { result } = renderHook(() => useDescargarReporte(), {
      wrapper: createWrapper(),
    });

    await act(async () => {
      result.current.mutate({
        id: '22222222-2222-2222-2222-222222222222',
        formato: 'excel',
        filename: 'reporte_rangofechas.xlsx',
      });
    });

    await waitFor(() => {
      expect(result.current.isSuccess).toBe(true);
    });

    expect(descargarReporte).toHaveBeenCalledWith(
      '22222222-2222-2222-2222-222222222222',
      'excel',
    );
    expect(globalThis.URL.createObjectURL).toHaveBeenCalledWith(mockBlob);
    expect(globalThis.URL.revokeObjectURL).toHaveBeenCalledWith('blob:mock-url');
  });

  it('handles download failure', async () => {
    vi.mocked(descargarReporte).mockRejectedValueOnce(new Error('Error de descarga'));

    const { result } = renderHook(() => useDescargarReporte(), {
      wrapper: createWrapper(),
    });

    await act(async () => {
      result.current.mutate({
        id: 'some-id',
        formato: 'pdf',
        filename: 'reporte.pdf',
      });
    });

    await waitFor(() => {
      expect(result.current.isError).toBe(true);
    });

    expect(result.current.error).toBeDefined();
  });
});
