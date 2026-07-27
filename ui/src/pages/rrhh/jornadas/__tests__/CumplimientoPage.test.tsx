import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { BrowserRouter } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import CumplimientoPage from '../CumplimientoPage';

// ─── Mock hooks ───────────────────────────────────────────────────────────────

vi.mock('../../../../hooks/useCumplimientoJornada', () => ({
  useMiResumenJornada: vi.fn(),
  useResumenEquipoJornada: vi.fn(),
}));

vi.mock('../../../../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

vi.mock('../../../../lib/api/admin/adminDepartamentosApi', () => ({
  getDepartamentos: vi.fn(),
}));

import { useMiResumenJornada, useResumenEquipoJornada } from '../../../../hooks/useCumplimientoJornada';
import { useAuth } from '../../../../contexts/AuthContext';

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

const sampleMiResumen = [
  {
    fecha: '2026-06-01',
    empleadoId: 'emp-1',
    tieneJornadaAsignada: true,
    diaSemana: 'Lunes',
    horaInicioEsperada: '08:00',
    horaFinEsperada: '17:00',
    minutosEsperados: 480,
    minutosTrabajados: 480,
    atrasoMinutos: 0,
    salidaAnticipadaMinutos: 0,
    estado: 'Completa',
    conAtraso: false,
  },
  {
    fecha: '2026-06-02',
    empleadoId: 'emp-1',
    tieneJornadaAsignada: true,
    diaSemana: 'Martes',
    horaInicioEsperada: '08:00',
    horaFinEsperada: '17:00',
    minutosEsperados: 480,
    minutosTrabajados: 450,
    atrasoMinutos: 15,
    salidaAnticipadaMinutos: 0,
    estado: 'Completa',
    conAtraso: true,
  },
];

const sampleEquipoResponse = {
  items: [
    {
      empleadoId: 'emp-2',
      nombreEmpleado: 'Juan Pérez',
      departamentoId: 'depto-1',
      fecha: '2026-06-01',
      tieneJornadaAsignada: true,
      primerMarcaje: '2026-06-01T08:05:00Z',
      ultimoMarcaje: '2026-06-01T17:00:00Z',
      minutosEsperados: 480,
      atrasoMinutos: 5,
      estado: 'Completa',
    },
  ],
  totalItems: 1,
  pagina: 1,
  totalPaginas: 1,
};

// ─── Setup ───────────────────────────────────────────────────────────────────

const authStateNonAdmin = {
  user: { rol: 'RRHH', departamentoId: 'depto-1' },
};

const authStateAdmin = {
  user: { rol: 'Administrador', departamentoId: 'depto-1' },
};

beforeEach(() => {
  vi.clearAllMocks();

  vi.mocked(useAuth).mockReturnValue({ state: authStateNonAdmin } as ReturnType<typeof useAuth>);

  vi.mocked(useMiResumenJornada).mockReturnValue({
    data: sampleMiResumen,
    isLoading: false,
    isError: false,
  } as ReturnType<typeof useMiResumenJornada>);

  vi.mocked(useResumenEquipoJornada).mockReturnValue({
    data: undefined,
    isLoading: false,
    isError: false,
  } as ReturnType<typeof useResumenEquipoJornada>);
});

// ─── Tests ───────────────────────────────────────────────────────────────────

describe('CumplimientoPage — own range section', () => {
  it('renders the page heading', () => {
    renderPage(<CumplimientoPage />);

    expect(screen.getByText('Cumplimiento de jornada')).toBeInTheDocument();
  });

  it('shows loading state when data is pending', () => {
    vi.mocked(useMiResumenJornada).mockReturnValue({
      data: undefined,
      isLoading: true,
      isError: false,
    } as ReturnType<typeof useMiResumenJornada>);

    renderPage(<CumplimientoPage />);

    expect(screen.getByText('Cargando resumen...')).toBeInTheDocument();
  });

  it('renders own-range table rows from mocked hook data', () => {
    renderPage(<CumplimientoPage />);

    expect(screen.getByText('2026-06-01')).toBeInTheDocument();
    expect(screen.getByText('2026-06-02')).toBeInTheDocument();
  });

  it('shows "Completa" estado badges', () => {
    renderPage(<CumplimientoPage />);

    const completaBadges = screen.getAllByText('Completa');
    expect(completaBadges.length).toBeGreaterThanOrEqual(2);
  });

  it('shows atraso badge for rows with conAtraso true', () => {
    renderPage(<CumplimientoPage />);

    expect(screen.getByText(/Atraso 15m/i)).toBeInTheDocument();
  });

  it('shows equipo section for RRHH/Jefatura users', () => {
    renderPage(<CumplimientoPage />);

    expect(screen.getByText('Resumen del equipo')).toBeInTheDocument();
  });
});

describe('CumplimientoPage — admin equipo section', () => {
  it('renders equipo section for admin users', () => {
    vi.mocked(useAuth).mockReturnValue({ state: authStateAdmin } as ReturnType<typeof useAuth>);

    vi.mocked(useResumenEquipoJornada).mockReturnValue({
      data: sampleEquipoResponse,
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useResumenEquipoJornada>);

    renderPage(<CumplimientoPage />);

    expect(screen.getByText('Resumen del equipo')).toBeInTheDocument();
  });

  it('renders equipo table with employee data for admin', () => {
    vi.mocked(useAuth).mockReturnValue({ state: authStateAdmin } as ReturnType<typeof useAuth>);

    vi.mocked(useResumenEquipoJornada).mockReturnValue({
      data: sampleEquipoResponse,
      isLoading: false,
      isError: false,
    } as ReturnType<typeof useResumenEquipoJornada>);

    renderPage(<CumplimientoPage />);

    expect(screen.getByText('Juan Pérez')).toBeInTheDocument();
  });
});
