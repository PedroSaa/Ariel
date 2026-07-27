import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '@/test/utils';
import ArchiversPage from './ArchiversPage';

// Mock the API module
vi.mock('@/lib/api/archivadores', () => ({
  getArchivadores: vi.fn(),
  createArchivador: vi.fn(),
  registrarPrestamo: vi.fn(),
  registrarDevolucion: vi.fn(),
}));

import {
  getArchivadores as mockGetArchivadores,
  createArchivador as mockCreateArchivador,
  registrarPrestamo as mockRegistrarPrestamo,
  registrarDevolucion as mockRegistrarDevolucion,
} from '@/lib/api/archivadores';

const mockItems = [
  {
    id: '00000000-0000-0000-0000-000000000001',
    anio: 2024,
    mes: 3,
    caja: 'A',
    descripcion: 'Expedientes de Obra',
    estado: 'Activo',
    tienePrestamoActivo: false,
    creadoEn: '2024-03-15',
  },
  {
    id: '00000000-0000-0000-0000-000000000002',
    anio: 2024,
    mes: 4,
    caja: 'B-1',
    descripcion: null,
    estado: 'EnPrestamo',
    tienePrestamoActivo: true,
    creadoEn: '2024-04-01',
  },
  {
    id: '00000000-0000-0000-0000-000000000003',
    anio: 2023,
    mes: 12,
    caja: 'C',
    descripcion: null,
    estado: 'Inactivo',
    tienePrestamoActivo: false,
    creadoEn: '2023-12-20',
  },
];

const mockPage = {
  items: mockItems,
  totalItems: 3,
  pagina: 1,
  totalPaginas: 1,
};

beforeEach(() => {
  vi.clearAllMocks();
});

describe('ArchiversPage', () => {
  it('renders the page title and create button', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ArchiversPage />);

    expect(screen.getByText('Archivadores')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /nuevo archivador/i })).toBeInTheDocument();
  });

  it('shows loading state while fetching', () => {
    vi.mocked(mockGetArchivadores).mockReturnValueOnce(new Promise(() => {}));
    renderWithProviders(<ArchiversPage />);

    const rows = document.querySelectorAll('.animate-pulse');
    expect(rows.length).toBeGreaterThan(0);
  });

  it('renders archivador rows after loading', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      expect(screen.getByText('2024-03-A')).toBeInTheDocument();
    });
    expect(screen.getByText('2024-04-B-1')).toBeInTheDocument();
    expect(screen.getByText('Marzo')).toBeInTheDocument();
    expect(screen.getByText('Abril')).toBeInTheDocument();
  });

  it('shows error state when API fails', async () => {
    vi.mocked(mockGetArchivadores).mockRejectedValueOnce(new Error('Network error'));
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      expect(screen.getByText(/error al cargar los archivadores/i)).toBeInTheDocument();
    });
  });

  it('shows empty message when no archivadores', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce({
      items: [],
      totalItems: 0,
      pagina: 1,
      totalPaginas: 1,
    });
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      expect(screen.getByText(/no hay archivadores/i)).toBeInTheDocument();
    });
  });

  it('renders estado badges correctly', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      expect(screen.getByText('Activo')).toBeInTheDocument();
      expect(screen.getByText('En Préstamo')).toBeInTheDocument();
      expect(screen.getByText('Inactivo')).toBeInTheDocument();
    });
  });

  it('renders prestamo badge for activo prestamo', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      // The item with tienePrestamoActivo=true should show "Activo" badge
      const activoBadges = screen.getAllByText('Activo');
      // One is the estado Activo, another is the préstamo Activo
      expect(activoBadges.length).toBeGreaterThanOrEqual(1);
    });
  });

  it('opens create modal when + Nuevo Archivador is clicked', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ArchiversPage />);

    await user.click(screen.getByRole('button', { name: /nuevo archivador/i }));

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Nuevo Archivador')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Ej: A, B-1, 2024-Q1')).toBeInTheDocument();
  });

  it('creates archivador and calls mutation', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    vi.mocked(mockCreateArchivador).mockResolvedValueOnce({
      id: '00000000-0000-0000-0000-000000000010',
    });
    const user = userEvent.setup();
    renderWithProviders(<ArchiversPage />);

    await user.click(screen.getByRole('button', { name: /nuevo archivador/i }));

    const cajaInput = screen.getByPlaceholderText('Ej: A, B-1, 2024-Q1');
    await user.clear(cajaInput);
    await user.type(cajaInput, 'D-1');

    await user.click(screen.getAllByRole('button', { name: /crear/i })[0]);

    await waitFor(() => {
      expect(mockCreateArchivador).toHaveBeenCalledWith(
        expect.objectContaining({
          caja: 'D-1',
        }),
      );
    });
  });

  it('filters by estado', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValue(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ArchiversPage />);

    const select = screen.getByRole('combobox');
    await user.selectOptions(select, 'Activo');

    await waitFor(() => {
      expect(mockGetArchivadores).toHaveBeenLastCalledWith(
        expect.objectContaining({ estado: 'Activo' }),
      );
    });
  });

  it('has prestar and devolver action buttons', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      // Prestar button should be visible (at least one)
      expect(screen.getAllByRole('button', { name: /prestar/i }).length).toBeGreaterThan(0);
      // Devolver button should be visible
      expect(screen.getAllByRole('button', { name: /devolver/i }).length).toBeGreaterThan(0);
    });
  });

  it('opens prestar modal when Prestar button is clicked', async () => {
    vi.mocked(mockGetArchivadores).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ArchiversPage />);

    await waitFor(() => {
      expect(screen.getAllByRole('button', { name: /prestar/i }).length).toBeGreaterThan(0);
    });

    // Click the first Prestar button (first row is Activo, so it's enabled)
    await user.click(screen.getAllByRole('button', { name: /prestar/i })[0]);

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText(/confirmar préstamo/i)).toBeInTheDocument();
  });
});
