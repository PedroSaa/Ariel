import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '@/test/utils';
import ProveedoresPage from './ProveedoresPage';

// Mock the API module
vi.mock('@/lib/api/proveedores', () => ({
  listProveedores: vi.fn(),
  getProveedor: vi.fn(),
  createProveedor: vi.fn(),
  updateProveedor: vi.fn(),
  activateProveedor: vi.fn(),
  deactivateProveedor: vi.fn(),
  verifyChileProveedor: vi.fn(),
}));

import {
  listProveedores as mockListProveedores,
  createProveedor as mockCreateProveedor,
  updateProveedor as mockUpdateProveedor,
  activateProveedor as mockActivateProveedor,
  deactivateProveedor as mockDeactivateProveedor,
  verifyChileProveedor as mockVerifyChileProveedor,
} from '@/lib/api/proveedores';

const mockItems = [
  {
    id: '00000000-0000-0000-0000-000000000001',
    rut: '12.345.678-5',
    nombre: 'Acme SA',
    giro: 'Construcción',
    estado: 'Activo',
  },
  {
    id: '00000000-0000-0000-0000-000000000002',
    rut: '98.765.432-K',
    nombre: 'Servicios Ltda.',
    giro: 'Servicios',
    estado: 'Activo',
  },
  {
    id: '00000000-0000-0000-0000-000000000003',
    rut: '11.111.111-1',
    nombre: 'Inactiva SpA',
    giro: 'Comercio',
    estado: 'Inactivo',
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

describe('ProveedoresPage', () => {
  it('renders the page title and create button', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ProveedoresPage />);

    expect(screen.getByText('Proveedores')).toBeInTheDocument();
    expect(
      screen.getByRole('button', { name: /nuevo proveedor/i }),
    ).toBeInTheDocument();
  });

  it('shows loading state while fetching', () => {
    vi.mocked(mockListProveedores).mockReturnValueOnce(
      new Promise(() => {}),
    );
    renderWithProviders(<ProveedoresPage />);

    const rows = document.querySelectorAll('.animate-pulse');
    expect(rows.length).toBeGreaterThan(0);
  });

  it('renders proveedor rows after loading', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      expect(screen.getByText('Acme SA')).toBeInTheDocument();
    });
    expect(screen.getByText('Servicios Ltda.')).toBeInTheDocument();
    expect(screen.getByText('Construcción')).toBeInTheDocument();
    expect(screen.getByText('12.345.678-5')).toBeInTheDocument();
  });

  it('shows error state when API fails', async () => {
    vi.mocked(mockListProveedores).mockRejectedValueOnce(
      new Error('Network error'),
    );
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      expect(
        screen.getByText(/error al cargar los proveedores/i),
      ).toBeInTheDocument();
    });
  });

  it('shows empty message when no proveedores', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce({
      items: [],
      totalItems: 0,
      pagina: 1,
      totalPaginas: 1,
    });
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      expect(
        screen.getByText(/no hay proveedores/i),
      ).toBeInTheDocument();
    });
  });

  it('renders estado badges correctly', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      const activoBadges = screen.getAllByText('Activo');
      expect(activoBadges.length).toBeGreaterThanOrEqual(2);
      expect(screen.getByText('Inactivo')).toBeInTheDocument();
    });
  });

  it('opens create modal when + Nuevo Proveedor is clicked', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    await user.click(
      screen.getByRole('button', { name: /nuevo proveedor/i }),
    );

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Nuevo Proveedor')).toBeInTheDocument();
    expect(
      screen.getByPlaceholderText('12.345.678-5'),
    ).toBeInTheDocument();
    expect(
      screen.getByPlaceholderText('Nombre del proveedor'),
    ).toBeInTheDocument();
  });

  it('creates proveedor and calls mutation', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    vi.mocked(mockCreateProveedor).mockResolvedValueOnce({
      id: '00000000-0000-0000-0000-000000000010',
      rut: '55.555.555-5',
      nombre: 'Nuevo Proveedor SpA',
      giro: 'Tecnología',
      direccion: '',
      telefono: '',
      email: '',
      contacto: '',
      estado: 'Activo',
      creadoEn: '2026-05-13T00:00:00.0000000Z',
    });
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    await user.click(
      screen.getByRole('button', { name: /nuevo proveedor/i }),
    );

    await user.type(
      screen.getByPlaceholderText('12.345.678-5'),
      '55555555-5',
    );
    await user.type(
      screen.getByPlaceholderText('Nombre del proveedor'),
      'Nuevo Proveedor SpA',
    );
    await user.type(
      screen.getByPlaceholderText('Giro comercial'),
      'Tecnología',
    );

    await user.click(screen.getAllByRole('button', { name: /crear/i })[0]);

    await waitFor(() => {
      expect(mockCreateProveedor).toHaveBeenCalledWith(
        expect.objectContaining({
          rut: '55555555-5',
          nombre: 'Nuevo Proveedor SpA',
          giro: 'Tecnología',
        }),
      );
    });
  });

  it('filters by search text', async () => {
    vi.mocked(mockListProveedores).mockResolvedValue(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    const searchInput = screen.getByPlaceholderText('Nombre, RUT o giro...');
    await user.type(searchInput, 'Acme');

    await waitFor(() => {
      expect(mockListProveedores).toHaveBeenLastCalledWith(
        expect.objectContaining({ search: 'Acme' }),
      );
    });
  });

  it('toggles incluirInactivos checkbox', async () => {
    vi.mocked(mockListProveedores).mockResolvedValue(mockPage);
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    const checkbox = screen.getByLabelText(/incluir inactivos/i);
    await user.click(checkbox);

    await waitFor(() => {
      expect(mockListProveedores).toHaveBeenLastCalledWith(
        expect.objectContaining({ incluirInactivos: true }),
      );
    });
  });

  it('has action buttons for each row', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      expect(
        screen.getAllByRole('button', { name: /editar/i }).length,
      ).toBeGreaterThan(0);
      expect(
        screen.getAllByRole('button', { name: /activar/i }).length,
      ).toBeGreaterThan(0);
    });
  });

  it('calls activate on Activar button click', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce({
      items: [mockItems[2]], // only the inactive row
      totalItems: 1,
      pagina: 1,
      totalPaginas: 1,
    });
    vi.mocked(mockActivateProveedor).mockResolvedValueOnce(undefined);
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    await waitFor(() => {
      expect(
        screen.getByRole('button', { name: /activar/i }),
      ).toBeInTheDocument();
    });

    await user.click(screen.getByRole('button', { name: /activar/i }));

    await waitFor(
      () => {
        expect(mockActivateProveedor).toHaveBeenCalledWith(
          mockItems[2].id,
        );
      },
      { timeout: 3000 },
    );
  });

  it('verifies RUT via ChileProveedor in create modal', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    vi.mocked(mockVerifyChileProveedor).mockResolvedValueOnce({
      encontrado: true,
      razonSocial: 'Acme Corp',
      giro: 'Construcción Mayor',
      direccion: 'Av. Siempre Viva 742',
      advertencia: null,
    });
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    await user.click(
      screen.getByRole('button', { name: /nuevo proveedor/i }),
    );

    await user.type(
      screen.getByPlaceholderText('12.345.678-5'),
      '12345678-5',
    );

    await user.click(
      screen.getByRole('button', { name: /verificar en chileproveedor/i }),
    );

    await waitFor(() => {
      expect(mockVerifyChileProveedor).toHaveBeenCalledWith({
        rut: '12345678-5',
      });
      expect(
        screen.getByText(/proveedor encontrado en chileproveedor/i),
      ).toBeInTheDocument();
    });
  });

  it('shows ChileProveedor not found warning', async () => {
    vi.mocked(mockListProveedores).mockResolvedValueOnce(mockPage);
    vi.mocked(mockVerifyChileProveedor).mockResolvedValueOnce({
      encontrado: false,
      razonSocial: null,
      giro: null,
      direccion: null,
      advertencia: 'No encontrado en ChileProveedor',
    });
    const user = userEvent.setup();
    renderWithProviders(<ProveedoresPage />);

    await user.click(
      screen.getByRole('button', { name: /nuevo proveedor/i }),
    );

    await user.type(
      screen.getByPlaceholderText('12.345.678-5'),
      '99999999-9',
    );

    await user.click(
      screen.getByRole('button', { name: /verificar en chileproveedor/i }),
    );

    await waitFor(() => {
      expect(
        screen.getByText(/no encontrado en chileproveedor/i),
      ).toBeInTheDocument();
    });
  });
});
