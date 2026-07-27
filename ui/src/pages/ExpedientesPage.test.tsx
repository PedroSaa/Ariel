import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '@/test/utils';
import ExpedientesPage from './ExpedientesPage';

// Mock the API module
vi.mock('@/lib/api/expedientes', () => ({
  getExpedientes: vi.fn(),
  createExpediente: vi.fn(),
}));

import { getExpedientes as mockGetExpedientes, createExpediente as mockCreateExpediente } from '@/lib/api/expedientes';

const mockItems = [
  {
    id: '00000000-0000-0000-0000-000000000001',
    numeroExpediente: 'EXP-2024-001',
    titulo: 'Pavimentación Av. Principal',
    descripcion: 'Expediente de obra pública',
    tipoExpediente: 'Obra',
    estado: 'Pendiente',
    fechaCreacion: '2024-03-15',
    fechaCierre: null,
    departamentoId: null,
    departamentoNombre: 'Obras Públicas',
    responsableId: null,
    responsableNombre: 'María González',
    totalDocumentos: 5,
    totalTareas: 2,
  },
  {
    id: '00000000-0000-0000-0000-000000000002',
    numeroExpediente: 'EXP-2024-002',
    titulo: 'Contratación Personal',
    descripcion: null,
    tipoExpediente: 'RRHH',
    estado: 'EnProceso',
    fechaCreacion: '2024-04-01',
    fechaCierre: null,
    departamentoId: null,
    departamentoNombre: 'RRHH',
    responsableId: null,
    responsableNombre: null,
    totalDocumentos: 3,
    totalTareas: 5,
  },
];

const mockPage = {
  items: mockItems,
  totalItems: 2,
  pagina: 1,
  totalPaginas: 1,
};

beforeEach(() => {
  vi.clearAllMocks();
});

describe('ExpedientesPage', () => {
  it('renders the page title and create button', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ExpedientesPage />);

    expect(screen.getByText('Expedientes')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /nuevo expediente/i })).toBeInTheDocument();
  });

  it('shows loading state while fetching', () => {
    vi.mocked(mockGetExpedientes).mockReturnValueOnce(new Promise(() => {}));
    renderWithProviders(<ExpedientesPage />);

    // Skeleton rows should appear
    const rows = document.querySelectorAll('.animate-pulse');
    expect(rows.length).toBeGreaterThan(0);
  });

  it('renders expediente rows after loading', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ExpedientesPage />);

    await waitFor(() => {
      expect(screen.getByText('EXP-2024-001')).toBeInTheDocument();
    });
    expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    expect(screen.getByText('EXP-2024-002')).toBeInTheDocument();
  });

  it('shows error state when API fails', async () => {
    vi.mocked(mockGetExpedientes).mockRejectedValueOnce(new Error('Network error'));
    renderWithProviders(<ExpedientesPage />);

    await waitFor(() => {
      expect(screen.getByText(/error al cargar los expedientes/i)).toBeInTheDocument();
    });
  });

  it('shows empty message when no expedientes', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce({
      items: [],
      totalItems: 0,
      pagina: 1,
      totalPaginas: 1,
    });
    renderWithProviders(<ExpedientesPage />);

    await waitFor(() => {
      expect(screen.getByText(/no hay expedientes/i)).toBeInTheDocument();
    });
  });

  it('opens create modal when + Nuevo Expediente is clicked', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ExpedientesPage />);

    await user.click(screen.getByRole('button', { name: /nuevo expediente/i }));

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Nuevo Expediente')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Ej: EXP-2024-001')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Título del expediente')).toBeInTheDocument();
  });

  it('disables create button when required fields are empty', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ExpedientesPage />);

    await user.click(screen.getByRole('button', { name: /nuevo expediente/i }));

    const createBtn = screen.getAllByRole('button', { name: /crear/i })[0];
    expect(createBtn).toBeDisabled();
  });

  it('enables create button when required fields are filled', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ExpedientesPage />);

    await user.click(screen.getByRole('button', { name: /nuevo expediente/i }));

    await user.type(screen.getByPlaceholderText('Ej: EXP-2024-001'), 'EXP-2024-003');
    await user.type(screen.getByPlaceholderText('Título del expediente'), 'Nuevo Expediente');

    const createBtn = screen.getAllByRole('button', { name: /crear/i })[0];
    expect(createBtn).not.toBeDisabled();
  });

  it('creates expediente and calls mutation', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValueOnce(mockPage);
    vi.mocked(mockCreateExpediente).mockResolvedValueOnce({
      id: '00000000-0000-0000-0000-000000000003',
    });
    const user = userEvent.setup();
    renderWithProviders(<ExpedientesPage />);

    await user.click(screen.getByRole('button', { name: /nuevo expediente/i }));

    await user.type(screen.getByPlaceholderText('Ej: EXP-2024-001'), 'EXP-2024-003');
    await user.type(screen.getByPlaceholderText('Título del expediente'), 'Nuevo');

    await user.click(screen.getAllByRole('button', { name: /crear/i })[0]);

    await waitFor(() => {
      expect(mockCreateExpediente).toHaveBeenCalledWith(
        expect.objectContaining({
          numeroExpediente: 'EXP-2024-003',
          titulo: 'Nuevo',
        }),
      );
    });
  });

  it('filters by estado', async () => {
    vi.mocked(mockGetExpedientes).mockResolvedValue(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ExpedientesPage />);

    const select = screen.getByRole('combobox');
    await user.selectOptions(select, 'Pendiente');

    await waitFor(() => {
      expect(mockGetExpedientes).toHaveBeenLastCalledWith(
        expect.objectContaining({ estado: 'Pendiente' }),
      );
    });
  });
});
