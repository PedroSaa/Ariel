import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import JornadasPage from '../JornadasPage';

vi.mock('../../../../hooks/useJornadas', () => ({
  useJornadasList: vi.fn(),
  useJornada: vi.fn(),
  useCrearJornada: vi.fn(),
  useActualizarJornada: vi.fn(),
  useCambiarEstadoJornada: vi.fn(),
}));

import {
  useJornadasList,
  useJornada,
  useCrearJornada,
  useActualizarJornada,
  useCambiarEstadoJornada,
} from '../../../../hooks/useJornadas';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderPage(ui: React.ReactElement) {
  const client = createTestQueryClient();
  return render(
    <QueryClientProvider client={client}>
      <BrowserRouter>{ui}</BrowserRouter>
    </QueryClientProvider>,
  );
}

const sampleJornadas = [
  {
    id: 'jornada-1',
    nombre: 'Jornada Completa',
    activa: true,
    toleranciaAtrasoMinutos: 10,
    horasSemanalesTeoricas: 45,
    cantidadBloques: 5,
  },
  {
    id: 'jornada-2',
    nombre: 'Jornada Parcial',
    activa: false,
    toleranciaAtrasoMinutos: 5,
    horasSemanalesTeoricas: 20,
    cantidadBloques: 3,
  },
];

const sampleJornadaDetalle = {
  id: 'jornada-1',
  nombre: 'Jornada Completa',
  descripcion: 'Descripción de prueba',
  activa: true,
  toleranciaAtrasoMinutos: 10,
  horasSemanalesTeoricas: 45,
  creadoPor: 'admin',
  creadoEn: '2026-01-01T00:00:00Z',
  actualizadoEn: '2026-01-01T00:00:00Z',
  bloques: [
    {
      diaSemana: 'Lunes',
      horaInicio: '08:00',
      horaFin: '17:00',
      minutosColacion: 60,
      minutosLaborales: 480,
    },
  ],
};

beforeEach(() => {
  vi.clearAllMocks();

  vi.mocked(useJornadasList).mockReturnValue({
    data: { items: sampleJornadas, totalItems: 2, pagina: 1, totalPaginas: 1 },
    isLoading: false,
    filters: { page: 1, pageSize: 20 },
    setPage: vi.fn(),
    setFilters: vi.fn(),
  } as unknown as ReturnType<typeof useJornadasList>);

  vi.mocked(useJornada).mockReturnValue({
    data: undefined,
    isLoading: false,
  } as unknown as ReturnType<typeof useJornada>);

  vi.mocked(useCrearJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useCrearJornada>);

  vi.mocked(useActualizarJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useActualizarJornada>);

  vi.mocked(useCambiarEstadoJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useCambiarEstadoJornada>);
});

describe('JornadasPage', () => {
  it('shows loading state while data is pending', () => {
    vi.mocked(useJornadasList).mockReturnValue({
      data: undefined,
      isLoading: true,
      filters: { page: 1, pageSize: 20 },
      setPage: vi.fn(),
      setFilters: vi.fn(),
    } as unknown as ReturnType<typeof useJornadasList>);

    renderPage(<JornadasPage />);

    expect(screen.getByText('Cargando jornadas...')).toBeInTheDocument();
  });

  it('renders the page heading', () => {
    renderPage(<JornadasPage />);

    expect(screen.getByText('Jornadas Laborales')).toBeInTheDocument();
  });

  it('shows empty state when no jornadas exist', () => {
    vi.mocked(useJornadasList).mockReturnValue({
      data: { items: [], totalItems: 0, pagina: 1, totalPaginas: 1 },
      isLoading: false,
      filters: { page: 1, pageSize: 20 },
      setPage: vi.fn(),
      setFilters: vi.fn(),
    } as unknown as ReturnType<typeof useJornadasList>);

    renderPage(<JornadasPage />);

    expect(screen.getByText('No hay jornadas registradas todavía.')).toBeInTheDocument();
  });

  it('renders jornada list with nombre, horas and bloques', () => {
    renderPage(<JornadasPage />);

    expect(screen.getByText('Jornada Completa')).toBeInTheDocument();
    expect(screen.getByText('Jornada Parcial')).toBeInTheDocument();
    expect(screen.getByText('45 hrs/sem')).toBeInTheDocument();
    expect(screen.getByText('5 bloques')).toBeInTheDocument();
  });

  it('shows Activa badge for active jornadas', () => {
    renderPage(<JornadasPage />);

    expect(screen.getByText('Activa')).toBeInTheDocument();
    expect(screen.getByText('Inactiva')).toBeInTheDocument();
  });

  it('shows "Nueva jornada" button', () => {
    renderPage(<JornadasPage />);

    expect(screen.getByRole('button', { name: 'Nueva jornada' })).toBeInTheDocument();
  });

  it('opens create form when "Nueva jornada" is clicked', () => {
    renderPage(<JornadasPage />);

    fireEvent.click(screen.getByRole('button', { name: 'Nueva jornada' }));

    expect(screen.getByLabelText('Nombre')).toBeInTheDocument();
    expect(screen.getByLabelText('Tolerancia atraso (minutos)')).toBeInTheDocument();
  });

  it('shows edit button for each jornada in the list', () => {
    renderPage(<JornadasPage />);

    const editButtons = screen.getAllByRole('button', { name: 'Editar' });
    expect(editButtons).toHaveLength(2);
  });

  it('opens bloques editor when edit button is clicked', () => {
    vi.mocked(useJornada).mockReturnValue({
      data: sampleJornadaDetalle,
      isLoading: false,
    } as unknown as ReturnType<typeof useJornada>);

    renderPage(<JornadasPage />);

    const editButtons = screen.getAllByRole('button', { name: 'Editar' });
    fireEvent.click(editButtons[0]);

    expect(screen.getByText('Editar jornada')).toBeInTheDocument();
    expect(screen.getByText('Bloques de horario')).toBeInTheDocument();
  });

  it('shows activate/deactivate toggle button for each jornada', () => {
    renderPage(<JornadasPage />);

    expect(screen.getByRole('button', { name: 'Desactivar' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Activar' })).toBeInTheDocument();
  });

  it('calls cambiarEstado mutation when toggle button is clicked', () => {
    const mockMutate = vi.fn();
    vi.mocked(useCambiarEstadoJornada).mockReturnValue({
      mutate: mockMutate,
      isPending: false,
      error: null,
    } as unknown as ReturnType<typeof useCambiarEstadoJornada>);

    renderPage(<JornadasPage />);

    fireEvent.click(screen.getByRole('button', { name: 'Desactivar' }));

    expect(mockMutate).toHaveBeenCalledWith({ id: 'jornada-1', activa: false });
  });
});
