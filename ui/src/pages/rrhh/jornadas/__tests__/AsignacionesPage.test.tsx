import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, fireEvent } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import AsignacionesPage from '../AsignacionesPage';

// ─── Mock hooks ───────────────────────────────────────────────────────────────

vi.mock('../../../../hooks/useAsignacionesJornada', () => ({
  useAsignacionesJornadaList: vi.fn(),
  useCrearAsignacionJornada: vi.fn(),
  useFinalizarAsignacionJornada: vi.fn(),
  useEliminarAsignacionJornada: vi.fn(),
}));

vi.mock('../../../../hooks/useJornadas', () => ({
  useJornadasList: vi.fn(),
}));

vi.mock('../../../../lib/api/admin/adminUsuariosApi', () => ({
  getUsuarios: vi.fn(),
}));

vi.mock('../../../../lib/api/admin/adminDepartamentosApi', () => ({
  getDepartamentos: vi.fn(),
}));

import {
  useAsignacionesJornadaList,
  useCrearAsignacionJornada,
  useFinalizarAsignacionJornada,
  useEliminarAsignacionJornada,
} from '../../../../hooks/useAsignacionesJornada';
import { useJornadasList } from '../../../../hooks/useJornadas';

// ─── Helpers ─────────────────────────────────────────────────────────────────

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

// ─── Sample data ──────────────────────────────────────────────────────────────

const sampleAsignaciones = [
  {
    id: 'asig-1',
    jornadaId: 'jornada-1',
    jornadaNombre: 'Jornada Completa',
    nivel: 'Trabajador',
    destinoId: 'user-1',
    fechaDesde: '2026-01-01',
    fechaHasta: null,
    creadoPor: 'admin',
    creadoEn: '2026-01-01T00:00:00Z',
    actualizadoEn: '2026-01-01T00:00:00Z',
  },
  {
    id: 'asig-2',
    jornadaId: 'jornada-1',
    jornadaNombre: 'Jornada Completa',
    nivel: 'Departamento',
    destinoId: 'depto-1',
    fechaDesde: '2026-03-01',
    fechaHasta: '2026-12-31',
    creadoPor: 'admin',
    creadoEn: '2026-03-01T00:00:00Z',
    actualizadoEn: '2026-03-01T00:00:00Z',
  },
];

const sampleJornadas = [
  {
    id: 'jornada-1',
    nombre: 'Jornada Completa',
    activa: true,
    toleranciaAtrasoMinutos: 10,
    horasSemanalesTeoricas: 45,
    cantidadBloques: 5,
  },
];

// ─── Setup ───────────────────────────────────────────────────────────────────

beforeEach(() => {
  vi.clearAllMocks();

  vi.mocked(useAsignacionesJornadaList).mockReturnValue({
    data: {
      items: sampleAsignaciones,
      totalItems: 2,
      pagina: 1,
      totalPaginas: 1,
    },
    isLoading: false,
    filters: { page: 1, pageSize: 20 },
    setPage: vi.fn(),
    setFilters: vi.fn(),
  } as unknown as ReturnType<typeof useAsignacionesJornadaList>);

  vi.mocked(useJornadasList).mockReturnValue({
    data: { items: sampleJornadas, totalItems: 1, pagina: 1, totalPaginas: 1 },
    isLoading: false,
    filters: { page: 1, pageSize: 100 },
    setPage: vi.fn(),
    setFilters: vi.fn(),
  } as unknown as ReturnType<typeof useJornadasList>);

  vi.mocked(useCrearAsignacionJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useCrearAsignacionJornada>);

  vi.mocked(useFinalizarAsignacionJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useFinalizarAsignacionJornada>);

  vi.mocked(useEliminarAsignacionJornada).mockReturnValue({
    mutate: vi.fn(),
    isPending: false,
    error: null,
  } as unknown as ReturnType<typeof useEliminarAsignacionJornada>);
});

// ─── Tests ───────────────────────────────────────────────────────────────────

describe('AsignacionesPage', () => {
  it('shows loading state while data is pending', () => {
    vi.mocked(useAsignacionesJornadaList).mockReturnValue({
      data: undefined,
      isLoading: true,
      filters: { page: 1, pageSize: 20 },
      setPage: vi.fn(),
      setFilters: vi.fn(),
    } as unknown as ReturnType<typeof useAsignacionesJornadaList>);

    renderPage(<AsignacionesPage />);

    expect(screen.getByText('Cargando asignaciones...')).toBeInTheDocument();
  });

  it('renders the page heading', () => {
    renderPage(<AsignacionesPage />);

    expect(screen.getByText('Asignaciones de Jornada')).toBeInTheDocument();
  });

  it('shows empty state when no assignments exist', () => {
    vi.mocked(useAsignacionesJornadaList).mockReturnValue({
      data: { items: [], totalItems: 0, pagina: 1, totalPaginas: 1 },
      isLoading: false,
      filters: { page: 1, pageSize: 20 },
      setPage: vi.fn(),
      setFilters: vi.fn(),
    } as unknown as ReturnType<typeof useAsignacionesJornadaList>);

    renderPage(<AsignacionesPage />);

    expect(screen.getByText('No hay asignaciones registradas todavía.')).toBeInTheDocument();
  });

  it('renders assignment list with nivel, jornada and vigencia', () => {
    renderPage(<AsignacionesPage />);

    // Both rows share the same jornadaNombre — use getAllByText
    const jornadas = screen.getAllByText('Jornada Completa');
    expect(jornadas.length).toBeGreaterThanOrEqual(1);
    expect(screen.getByText('Trabajador')).toBeInTheDocument();
    expect(screen.getByText('Departamento')).toBeInTheDocument();
    expect(screen.getByText('2026-01-01')).toBeInTheDocument();
    expect(screen.getByText('2026-03-01')).toBeInTheDocument();
  });

  it('shows "Nueva asignación" button', () => {
    renderPage(<AsignacionesPage />);

    expect(screen.getByRole('button', { name: 'Nueva asignación' })).toBeInTheDocument();
  });

  it('opens create form when "Nueva asignación" is clicked', () => {
    renderPage(<AsignacionesPage />);

    fireEvent.click(screen.getByRole('button', { name: 'Nueva asignación' }));

    expect(screen.getByLabelText('Nivel')).toBeInTheDocument();
    expect(screen.getByLabelText('Jornada')).toBeInTheDocument();
    expect(screen.getByLabelText('Fecha desde')).toBeInTheDocument();
  });

  it('shows Trabajador picker when nivel is Trabajador', () => {
    renderPage(<AsignacionesPage />);

    fireEvent.click(screen.getByRole('button', { name: 'Nueva asignación' }));

    // Default nivel is Trabajador
    const nivelSelect = screen.getByLabelText('Nivel') as HTMLSelectElement;
    expect(nivelSelect.value).toBe('Trabajador');
    expect(screen.getByLabelText('Funcionario')).toBeInTheDocument();
  });

  it('shows Departamento picker when nivel is changed to Departamento', () => {
    renderPage(<AsignacionesPage />);

    fireEvent.click(screen.getByRole('button', { name: 'Nueva asignación' }));

    const nivelSelect = screen.getByLabelText('Nivel') as HTMLSelectElement;
    fireEvent.change(nivelSelect, { target: { value: 'Departamento' } });

    expect(screen.getByLabelText('Departamento')).toBeInTheDocument();
    expect(screen.queryByLabelText('Funcionario')).not.toBeInTheDocument();
  });

  it('shows Finalizar and Eliminar buttons for each assignment', () => {
    renderPage(<AsignacionesPage />);

    const finalizarButtons = screen.getAllByRole('button', { name: 'Finalizar' });
    const eliminarButtons = screen.getAllByRole('button', { name: 'Eliminar' });

    expect(finalizarButtons).toHaveLength(2);
    expect(eliminarButtons).toHaveLength(2);
  });

  it('calls eliminar mutation when Eliminar button is clicked', () => {
    const mockMutate = vi.fn();
    vi.mocked(useEliminarAsignacionJornada).mockReturnValue({
      mutate: mockMutate,
      isPending: false,
      error: null,
    } as unknown as ReturnType<typeof useEliminarAsignacionJornada>);

    renderPage(<AsignacionesPage />);

    const eliminarButtons = screen.getAllByRole('button', { name: 'Eliminar' });
    fireEvent.click(eliminarButtons[0]);

    expect(mockMutate).toHaveBeenCalledWith('asig-1');
  });
});
