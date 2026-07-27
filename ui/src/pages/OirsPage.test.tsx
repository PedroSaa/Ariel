import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import OirsPage from './OirsPage';

const navigateMock = vi.fn();

vi.mock('react-router-dom', async () => {
  const actual = await vi.importActual<typeof import('react-router-dom')>('react-router-dom');
  return {
    ...actual,
    useNavigate: () => navigateMock,
  };
});

vi.mock('../hooks/useOirs', () => ({
  useOirsList: vi.fn(),
}));

import { useOirsList } from '../hooks/useOirs';

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(useOirsList).mockReturnValue({
    data: {
      items: [
        {
          id: 'oirs-1',
          codigoSeguimiento: 'OIRS-2026-0001',
          solicitanteNombre: 'Vecina Demo',
          materia: 'Solicitud de información',
          unidadDestino: 'Transparencia',
          estado: 'EnGestion',
          creadoEn: '2026-05-14T12:00:00Z',
        },
      ],
      totalCount: 3,
      page: 1,
      pageSize: 20,
      totalPages: 3,
    },
    isLoading: false,
    isError: false,
    filters: { page: 1, pageSize: 20 },
    setFilters: vi.fn(),
    resetFilters: vi.fn(),
    setPage: vi.fn(),
    setPageSize: vi.fn(),
  } as never);
});

describe('OirsPage', () => {
  it('navigates to detail when the row is clicked', () => {
    render(
      <MemoryRouter>
        <OirsPage />
      </MemoryRouter>,
    );

    // DataGrid renders both a mobile card view and a desktop table, so the code appears twice.
    fireEvent.click(screen.getAllByText('OIRS-2026-0001')[0]);

    expect(navigateMock).toHaveBeenCalledWith('/oirs/oirs-1');
    expect(screen.getByText('+ Más filtros')).toBeInTheDocument();
  });

  it('updates pagination when moving to the next page', () => {
    const setPage = vi.fn();
    vi.mocked(useOirsList).mockReturnValueOnce({
      data: {
        items: [],
        totalCount: 3,
        page: 1,
        pageSize: 20,
        totalPages: 3,
      },
      isLoading: false,
      isError: false,
      filters: { page: 1, pageSize: 20 },
      setFilters: vi.fn(),
      resetFilters: vi.fn(),
      setPage,
      setPageSize: vi.fn(),
    } as never);

    render(
      <MemoryRouter>
        <OirsPage />
      </MemoryRouter>,
    );

    fireEvent.click(screen.getByLabelText('Página siguiente'));

    expect(setPage).toHaveBeenCalledWith(2);
  });
});
