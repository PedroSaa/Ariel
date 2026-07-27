import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import AdminIntegracionesPage from './AdminIntegracionesPage';
import * as adminIntegracionesApi from '../../lib/api/admin/adminIntegracionesApi';
import { useHasPermission } from '../../hooks/usePermissions';

// ── Mocks ────────────────────────────────────────────────────────────────────

vi.mock('../../lib/api/admin/adminIntegracionesApi', () => ({
  getIntegraciones: vi.fn(),
  actualizarIntegracion: vi.fn(),
}));

vi.mock('../../hooks/usePermissions', () => ({
  useHasPermission: vi.fn(),
}));

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithProviders() {
  const queryClient = createTestQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>
      <AdminIntegracionesPage />
    </QueryClientProvider>,
  );
}

// ── Fixtures ─────────────────────────────────────────────────────────────────

const mockIntegraciones = [
  {
    id: '50000000-0000-0000-0000-000000000001',
    nombre: 'DocDigital',
    tipo: 'DocDigital',
    baseUrl: 'https://api.doc.digital.gob.cl',
    apiKeyMasked: 'sk_******',
    activo: true,
  },
  {
    id: '50000000-0000-0000-0000-000000000002',
    nombre: 'FirmaGob',
    tipo: 'FirmaGob',
    baseUrl: 'https://api.firma.digital.gob.cl',
    apiKeyMasked: 'sk_******',
    activo: false,
  },
  {
    id: '50000000-0000-0000-0000-000000000003',
    nombre: 'SII',
    tipo: 'SII',
    baseUrl: 'https://www.sii.cl',
    apiKeyMasked: 'sk_******',
    activo: true,
  },
];

// ── Tests ────────────────────────────────────────────────────────────────────

describe('AdminIntegracionesPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(useHasPermission).mockReturnValue(true);
  });

  it('renders integration cards with nombre and tipo', async () => {
    vi.mocked(adminIntegracionesApi.getIntegraciones).mockResolvedValue(mockIntegraciones);

    renderWithProviders();

    // Use heading level-3 to get unique nombre elements (each card has one <h3>)
    const headings = await screen.findAllByRole('heading', { level: 3 });
    expect(headings).toHaveLength(3);
    expect(headings[0]).toHaveTextContent('DocDigital');
    expect(headings[1]).toHaveTextContent('FirmaGob');
    expect(headings[2]).toHaveTextContent('SII');

    // Estado badges
    expect(screen.getAllByText('Activo')).toHaveLength(2);
    expect(screen.getByText('Inactivo')).toBeInTheDocument();

    // URLs are unique per card
    expect(screen.getByText('https://api.doc.digital.gob.cl')).toBeInTheDocument();
    expect(screen.getByText('https://api.firma.digital.gob.cl')).toBeInTheDocument();
    expect(screen.getByText('https://www.sii.cl')).toBeInTheDocument();
  });

  it('edit button opens modal with pre-filled baseUrl', async () => {
    const user = userEvent.setup();
    vi.mocked(adminIntegracionesApi.getIntegraciones).mockResolvedValue(mockIntegraciones);

    renderWithProviders();

    // Wait for a unique URL to confirm data loaded
    await screen.findByText('https://api.doc.digital.gob.cl');

    const editButtons = screen.getAllByRole('button', { name: /editar configuración/i });
    await user.click(editButtons[0]);

    // Modal should be visible with pre-filled values
    expect(screen.getByText('Editar integración')).toBeInTheDocument();
    expect(screen.getByDisplayValue('https://api.doc.digital.gob.cl')).toBeInTheDocument();
  });

  it('save button calls actualizarIntegracion', async () => {
    const user = userEvent.setup();
    const mockActualizar = vi.fn().mockResolvedValue(mockIntegraciones[0]);
    vi.mocked(adminIntegracionesApi.getIntegraciones).mockResolvedValue(mockIntegraciones);
    vi.mocked(adminIntegracionesApi.actualizarIntegracion).mockImplementation(mockActualizar);

    renderWithProviders();

    // Wait for a unique URL to confirm data loaded
    await screen.findByText('https://api.doc.digital.gob.cl');

    const editButtons = screen.getAllByRole('button', { name: /editar configuración/i });
    await user.click(editButtons[0]);

    await user.click(screen.getByText('Guardar'));

    expect(mockActualizar).toHaveBeenCalledTimes(1);
    expect(mockActualizar).toHaveBeenCalledWith(
      '50000000-0000-0000-0000-000000000001',
      expect.objectContaining({
        baseUrl: 'https://api.doc.digital.gob.cl',
      }),
    );
  });
});
