import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import OirsOficinaPage from './OirsOficinaPage';

vi.mock('../hooks/useOirs', () => ({
  useOirsOficina: vi.fn(),
}));

vi.mock('../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

import { useOirsOficina } from '../hooks/useOirs';
import { useAuth } from '../contexts/AuthContext';

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(useOirsOficina).mockReturnValue({
    data: { items: [], totalItems: 0, page: 1, totalPages: 1 },
    isLoading: false,
    isError: false,
    filters: { estado: 'EnProceso', page: 1, pageSize: 20 },
    setFilters: vi.fn(),
    resetFilters: vi.fn(),
    setPage: vi.fn(),
    setPageSize: vi.fn(),
  } as never);
  vi.mocked(useAuth).mockReturnValue({
    state: { user: { permisos: ['bandeja.recibir', 'bandeja.derivar', 'bandeja.reenviar', 'bandeja.devolver', 'bandeja.archivar'] } },
  } as never);
});

describe('OirsOficinaPage', () => {
  it('shows the empty state when the queue is empty', () => {
    render(
      <MemoryRouter>
        <OirsOficinaPage />
      </MemoryRouter>,
    );

    expect(screen.getByText('No hay solicitudes en la oficina para los filtros seleccionados.')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Derivar' })).toBeInTheDocument();
  });
});
