import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import type { ReactNode } from 'react';
import React from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import FacturasPage from './FacturasPage';

vi.mock('../hooks/useFacturas', () => ({
  useFacturasList: vi.fn(),
  useFactura: vi.fn(),
  useValidarFactura: vi.fn(),
  useAprobarFactura: vi.fn(),
  useRechazarFactura: vi.fn(),
  usePagarFactura: vi.fn(),
  useVincularFactura: vi.fn(),
}));

import { useFacturasList, useFactura, useAprobarFactura, useRechazarFactura, useValidarFactura, usePagarFactura, useVincularFactura } from '../hooks/useFacturas';

function createWrapper() {
  const client = new QueryClient({ defaultOptions: { queries: { retry: false }, mutations: { retry: false } } });
  return function Wrapper({ children }: { children: ReactNode }) {
    return React.createElement(QueryClientProvider, { client }, children);
  };
}

const listData = {
  items: [
    {
      id: 'factura-1',
      proveedorId: 'prov-1',
      proveedorRut: '76.123.456-7',
      proveedorNombre: 'Proveedor Norte',
      folio: 1234,
      tipoDte: 33,
      montoTotal: 1250000,
      estado: 'Revision',
      subBandeja: 'en-revision',
      fechaEmision: '2026-05-10',
      fechaRecepcion: '2026-05-11',
      motivoRechazo: null,
      expedienteId: null,
      contratoReferencia: null,
      tieneValidacion: true,
    },
  ],
  totalItems: 1,
  pagina: 1,
  totalPaginas: 1,
};

const detailData = {
  ...listData.items[0],
  fechaPago: null,
  validacionResultado: 'OK',
  validadoEn: '2026-05-11T10:00:00Z',
  validadoPor: 'user-1',
  aprobadoEn: null,
  aprobadoPor: null,
  rechazadoEn: null,
  rechazadoPor: null,
  creadoEn: '2026-05-11T09:00:00Z',
  creadoPor: 'user-1',
  actualizadoEn: '2026-05-11T10:00:00Z',
  historial: [
    { id: 'h1', accion: 'Validar', estadoAnterior: 'Recibido', estadoNuevo: 'Revision', usuarioId: 'user-1', ocurridoEn: '2026-05-11T10:00:00Z', detalle: 'Validación OK' },
  ],
};

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(useFacturasList).mockReturnValue({
    data: listData,
    isLoading: false,
    isError: false,
    filters: { subBandeja: 'en-revision', page: 1, pageSize: 20 },
    setFilters: vi.fn(),
    resetFilters: vi.fn(),
    setPage: vi.fn(),
    setPageSize: vi.fn(),
  } as never);
  vi.mocked(useFactura).mockImplementation((id) => ({ data: id ? detailData : undefined, isLoading: false, isError: false } as never));
  vi.mocked(useValidarFactura).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(useAprobarFactura).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(useRechazarFactura).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(usePagarFactura).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(useVincularFactura).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
});

describe('FacturasPage', () => {
  it('renders loading state', () => {
    vi.mocked(useFacturasList).mockReturnValueOnce({ data: undefined, isLoading: true, isError: false, filters: { subBandeja: 'recibidas', page: 1, pageSize: 20 }, setFilters: vi.fn(), resetFilters: vi.fn(), setPage: vi.fn(), setPageSize: vi.fn() } as never);
    render(<FacturasPage />, { wrapper: createWrapper() });
    expect(document.querySelectorAll('.animate-pulse').length).toBeGreaterThan(0);
  });

  it('opens detail and enables revision actions', async () => {
    const user = userEvent.setup();
    render(<FacturasPage />, { wrapper: createWrapper() });

    await user.click(screen.getByText('Detalle'));
    await waitFor(() => expect(screen.getByText('Detalle de factura')).toBeInTheDocument());
    expect(screen.getByRole('button', { name: 'Aprobar' })).toBeEnabled();
    expect(screen.getByRole('button', { name: 'Rechazar' })).toBeEnabled();
    expect(screen.getByRole('button', { name: 'Pagar' })).toBeDisabled();
  });
});
