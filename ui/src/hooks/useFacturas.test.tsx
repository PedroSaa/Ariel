import { describe, it, expect, vi, beforeEach } from 'vitest';
import { renderHook, waitFor, act } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import React from 'react';

vi.mock('../lib/api/facturas', () => ({
  listFacturas: vi.fn(),
  getFactura: vi.fn(),
  validarFactura: vi.fn(),
  aprobarFactura: vi.fn(),
  rechazarFactura: vi.fn(),
  pagarFactura: vi.fn(),
  vincularFactura: vi.fn(),
}));

import { listFacturas, getFactura, aprobarFactura } from '../lib/api/facturas';
import { useFacturasList, useFactura, useAprobarFactura } from './useFacturas';

function createClient() {
  return new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
}

function createWrapper(client = createClient()) {
  return function Wrapper({ children }: { children: ReactNode }) {
    return React.createElement(QueryClientProvider, { client }, children);
  };
}

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(listFacturas).mockResolvedValue({ items: [], totalItems: 0, pagina: 1, totalPaginas: 1 });
  vi.mocked(getFactura).mockResolvedValue({} as never);
  vi.mocked(aprobarFactura).mockResolvedValue({} as never);
});

describe('useFacturasList', () => {
  it('fetches with the active filters', async () => {
    const { result } = renderHook(() => useFacturasList(), { wrapper: createWrapper() });

    await waitFor(() => expect(result.current.isSuccess).toBe(true));
    expect(listFacturas).toHaveBeenCalledWith(expect.objectContaining({ subBandeja: 'recibidas' }));
  });
});

describe('useFactura', () => {
  it('does not fetch without id', () => {
    const { result } = renderHook(() => useFactura(null), { wrapper: createWrapper() });
    expect(result.current.fetchStatus).toBe('idle');
    expect(getFactura).not.toHaveBeenCalled();
  });
});

describe('useAprobarFactura', () => {
  it('invalidates facturas queries on success', async () => {
    const client = createClient();
    const invalidateSpy = vi.spyOn(client, 'invalidateQueries');
    const { result } = renderHook(() => useAprobarFactura(), { wrapper: createWrapper(client) });

    await act(async () => {
      await result.current.mutateAsync({ id: 'factura-1' });
    });

    expect(invalidateSpy).toHaveBeenCalledWith({ queryKey: ['facturas'] });
  });
});
