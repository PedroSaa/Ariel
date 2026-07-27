import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen, within } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import MarcajesEquipoPage from '../MarcajesEquipoPage';
import MarcajesHoyPage from '../MarcajesHoyPage';
import MarcajesPage from '../MarcajesPage';
import { MarcajesForbiddenState } from '../MarcajesView';

vi.mock('../../../hooks/useMarcajes', () => ({
  canReviewTeamMarcajes: vi.fn(() => false),
  useMarcajesHoy: vi.fn(),
  useMarcajesHistorial: vi.fn(),
  useRegistrarMarcaje: vi.fn(),
  useResumenEquipoMarcajes: vi.fn(),
}));

vi.mock('../../../hooks/useCumplimientoJornada', () => ({
  useMiResumenJornada: vi.fn(),
}));

vi.mock('../../../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

import {
  canReviewTeamMarcajes,
  useMarcajesHistorial,
  useMarcajesHoy,
  useResumenEquipoMarcajes,
  useRegistrarMarcaje,
} from '../../../hooks/useMarcajes';
import { useMiResumenJornada } from '../../../hooks/useCumplimientoJornada';
import { useAuth } from '../../../contexts/AuthContext';

const authState = {
  user: {
    rol: 'Usuario',
    departamentoId: 'departamento-1',
  },
};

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

beforeEach(() => {
  vi.clearAllMocks();

  vi.mocked(useAuth).mockReturnValue({ state: authState } as ReturnType<typeof useAuth>);
  vi.mocked(canReviewTeamMarcajes).mockImplementation((role) => role === 'Administrador');

  vi.mocked(useMarcajesHoy).mockReturnValue({
    data: [],
    isLoading: false,
    isError: false,
  } as ReturnType<typeof useMarcajesHoy>);

  vi.mocked(useMarcajesHistorial).mockReturnValue({
    data: { items: [], totalItems: 0, pagina: 1, totalPaginas: 1 },
    isLoading: false,
    isError: false,
    error: null,
  } as ReturnType<typeof useMarcajesHistorial>);

  vi.mocked(useRegistrarMarcaje).mockReturnValue({
    data: null,
    error: null,
    isError: false,
    isPending: false,
    mutate: vi.fn(),
  } as ReturnType<typeof useRegistrarMarcaje>);

  vi.mocked(useResumenEquipoMarcajes).mockReturnValue({
    data: { items: [], totalItems: 0, pagina: 1, totalPaginas: 1 },
    isLoading: false,
    isError: false,
  } as ReturnType<typeof useResumenEquipoMarcajes>);

  vi.mocked(useMiResumenJornada).mockReturnValue({
    data: undefined,
    isLoading: false,
    isError: false,
  } as ReturnType<typeof useMiResumenJornada>);

  authState.user.rol = 'Usuario';
  authState.user.departamentoId = 'departamento-1';
});

describe('MarcajesPage', () => {
  it('shows loading state while data is pending', () => {
    vi.mocked(useMarcajesHoy).mockReturnValue({
      data: undefined,
      isLoading: true,
      isError: false,
    } as ReturnType<typeof useMarcajesHoy>);

    renderPage(<MarcajesPage />);

    expect(screen.getByText('Cargando marcajes...')).toBeInTheDocument();
  });

  it('shows empty states when there are no marcajes', () => {
    renderPage(<MarcajesPage />);

    expect(screen.getByText('Todavía no registraste marcajes hoy.')).toBeInTheDocument();
    expect(screen.getByText('No hay historial disponible todavía.')).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Revisar equipo' })).not.toBeInTheDocument();
  });

  it('shows admin review entry only for Administrador', () => {
    authState.user.rol = 'Administrador';

    renderPage(<MarcajesPage />);

    expect(screen.getByRole('link', { name: 'Revisar equipo' })).toBeInTheDocument();
  });

  it('renders loaded self-service state with actions and latest result', () => {
    vi.mocked(useMarcajesHoy).mockReturnValue({
      data: [
        {
          id: '1',
          empleadoId: 'empleado-1',
          tipo: 'entrada',
          fechaHora: '2026-05-14T08:00:00Z',
          fechaLocal: '2026-05-14',
          departamentoId: 'departamento-1',
          ubicacion: 'Recepción',
          registradoPor: 'empleado-1',
        },
      ],
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMarcajesHoy>);

    vi.mocked(useMarcajesHistorial).mockReturnValue({
      data: {
        items: [
          {
            id: '2',
            empleadoId: 'empleado-1',
            tipo: 'salida',
            fechaHora: '2026-05-13T18:00:00Z',
            fechaLocal: '2026-05-13',
            departamentoId: 'departamento-1',
            ubicacion: 'Recepción',
            registradoPor: 'empleado-1',
          },
        ],
        totalItems: 1,
        pagina: 1,
        totalPaginas: 1,
      },
      isLoading: false,
      isError: false,
      error: null,
    } as ReturnType<typeof useMarcajesHistorial>);

    vi.mocked(useRegistrarMarcaje).mockReturnValue({
      data: {
        id: '3',
        empleadoId: 'empleado-1',
        tipo: 'salida',
        fechaHora: '2026-05-14T18:00:00Z',
        fechaLocal: '2026-05-14',
        departamentoId: 'departamento-1',
        ubicacion: 'Recepción',
        registradoPor: 'empleado-1',
      },
      error: null,
      isError: false,
      isPending: false,
      mutate: vi.fn(),
    } as ReturnType<typeof useRegistrarMarcaje>);

    renderPage(<MarcajesPage />);

    expect(screen.getByRole('button', { name: 'Registrar entrada' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Registrar salida' })).toBeInTheDocument();
    expect(screen.getByText(/Último registro exitoso: Salida/i)).toBeInTheDocument();
    expect(screen.getByText('Entrada')).toBeInTheDocument();
    expect(screen.getByText('2026-05-13')).toBeInTheDocument();
  });

  it('renders forbidden review state', () => {
    renderPage(<MarcajesForbiddenState />);

    expect(screen.getByText('Acceso restringido')).toBeInTheDocument();
    expect(
      screen.getByText('No cuenta con permisos para revisar marcajes de otros funcionarios.'),
    ).toBeInTheDocument();
  });

  it('renders today page list in time order when marcajes exist', () => {
    vi.mocked(useMarcajesHoy).mockReturnValue({
      data: [
        {
          id: '1',
          empleadoId: 'empleado-1',
          tipo: 'entrada',
          fechaHora: '2026-05-14T08:00:00Z',
          fechaLocal: '2026-05-14',
          departamentoId: 'departamento-1',
          ubicacion: null,
          registradoPor: 'empleado-1',
        },
        {
          id: '2',
          empleadoId: 'empleado-1',
          tipo: 'salida',
          fechaHora: '2026-05-14T18:00:00Z',
          fechaLocal: '2026-05-14',
          departamentoId: 'departamento-1',
          ubicacion: null,
          registradoPor: 'empleado-1',
        },
      ],
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMarcajesHoy>);

    renderPage(<MarcajesHoyPage />);

    const items = screen.getAllByRole('listitem');
    expect(items).toHaveLength(2);
    expect(within(items[0]).getByText('Entrada')).toBeInTheDocument();
    expect(within(items[1]).getByText('Salida')).toBeInTheDocument();
  });
});

describe('MarcajesEquipoPage', () => {
  it('renders forbidden state for non-admin users', () => {
    renderPage(<MarcajesEquipoPage />);

    expect(screen.getByText('Acceso restringido')).toBeInTheDocument();
  });

  it('renders empty team summary state for admin users', () => {
    authState.user.rol = 'Administrador';

    renderPage(<MarcajesEquipoPage />);

    expect(screen.getByText('Resumen de marcajes del equipo')).toBeInTheDocument();
    expect(
      screen.getByText('No hay marcajes del equipo para el departamento actual en la fecha consultada.'),
    ).toBeInTheDocument();
  });

  it('renders loaded team summary data for admin users', () => {
    authState.user.rol = 'Administrador';
    vi.mocked(useResumenEquipoMarcajes).mockReturnValue({
      data: {
        items: [
          {
            empleadoId: 'empleado-1',
            departamentoId: 'departamento-1',
            fechaLocal: '2026-05-14',
            totalMarcajes: 2,
            primerMarcaje: '2026-05-14T08:00:00Z',
            ultimoMarcaje: '2026-05-14T18:00:00Z',
            ultimoTipo: 'salida',
          },
        ],
        totalItems: 1,
        pagina: 1,
        totalPaginas: 1,
      },
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useResumenEquipoMarcajes>);

    renderPage(<MarcajesEquipoPage />);

    expect(screen.getByText('Funcionario empleado-1')).toBeInTheDocument();
    expect(screen.getByText('Total de marcajes: 2')).toBeInTheDocument();
    expect(screen.getByText('Último tipo: Salida')).toBeInTheDocument();
  });
});

describe('MarcajesPage — Mi jornada de hoy panel', () => {
  it('shows "Sin jornada asignada" when tieneJornadaAsignada is false', () => {
    vi.mocked(useMiResumenJornada).mockReturnValue({
      data: [
        {
          fecha: '2026-06-29',
          empleadoId: 'emp-1',
          tieneJornadaAsignada: false,
          diaSemana: 'Lunes',
          horaInicioEsperada: null,
          horaFinEsperada: null,
          minutosEsperados: 0,
          minutosTrabajados: 0,
          atrasoMinutos: 0,
          salidaAnticipadaMinutos: 0,
          estado: 'SinJornada' as const,
          conAtraso: false,
        },
      ],
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMiResumenJornada>);

    renderPage(<MarcajesPage />);

    expect(screen.getByText('Mi jornada de hoy')).toBeInTheDocument();
    expect(screen.getByText('Sin jornada asignada')).toBeInTheDocument();
  });

  it('shows schedule and worked time when jornada is assigned', () => {
    vi.mocked(useMiResumenJornada).mockReturnValue({
      data: [
        {
          fecha: '2026-06-29',
          empleadoId: 'emp-1',
          tieneJornadaAsignada: true,
          diaSemana: 'Lunes',
          horaInicioEsperada: '08:00',
          horaFinEsperada: '17:00',
          minutosEsperados: 480,
          minutosTrabajados: 360,
          atrasoMinutos: 0,
          salidaAnticipadaMinutos: 0,
          estado: 'Incompleta' as const,
          conAtraso: false,
        },
      ],
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMiResumenJornada>);

    renderPage(<MarcajesPage />);

    expect(screen.getByText('Mi jornada de hoy')).toBeInTheDocument();
    expect(screen.getByText('08:00–17:00')).toBeInTheDocument();
    expect(screen.getByText(/6h 0m/)).toBeInTheDocument();
  });

  it('shows "Atraso" badge when conAtraso is true', () => {
    vi.mocked(useMiResumenJornada).mockReturnValue({
      data: [
        {
          fecha: '2026-06-29',
          empleadoId: 'emp-1',
          tieneJornadaAsignada: true,
          diaSemana: 'Lunes',
          horaInicioEsperada: '08:00',
          horaFinEsperada: '17:00',
          minutosEsperados: 480,
          minutosTrabajados: 465,
          atrasoMinutos: 15,
          salidaAnticipadaMinutos: 0,
          estado: 'Completa' as const,
          conAtraso: true,
        },
      ],
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMiResumenJornada>);

    renderPage(<MarcajesPage />);

    expect(screen.getByText(/Atraso 15m/i)).toBeInTheDocument();
  });

  it('does not render the panel when useMiResumenJornada returns no data', () => {
    vi.mocked(useMiResumenJornada).mockReturnValue({
      data: undefined,
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useMiResumenJornada>);

    renderPage(<MarcajesPage />);

    expect(screen.queryByText('Mi jornada de hoy')).not.toBeInTheDocument();
  });
});
