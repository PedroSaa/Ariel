import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import AdminContadoresNumeracionPage from './AdminContadoresNumeracionPage';
import * as numeracionApi from '../../lib/api/admin/numeracionApi';
import { useHasPermission } from '../../hooks/usePermissions';

vi.mock('../../lib/api/admin/numeracionApi', () => ({
  listCounters: vi.fn(),
  createCounter: vi.fn(),
  setCounterValue: vi.fn(),
  incrementCounter: vi.fn(),
  deactivateCounter: vi.fn(),
  reactivateCounter: vi.fn(),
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
      <AdminContadoresNumeracionPage />
    </QueryClientProvider>,
  );
}

describe('AdminContadoresNumeracionPage', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(useHasPermission).mockReturnValue(true);
    vi.mocked(numeracionApi.listCounters).mockResolvedValue({
      items: [],
      total: 0,
      page: 1,
      totalPaginas: 1,
    });
  });

  it('opens the create flow and submits the counter payload', async () => {
    const user = userEvent.setup();
    vi.mocked(numeracionApi.createCounter).mockResolvedValue({
      id: 'counter-id',
      codigoContador: 'DOC-001',
      orgDepCod: 'ORG-01',
      nivelCod: null,
      tipoCod: 0,
      dfTipo: null,
      periodicidad: 'CONTINUO',
      periodoRef: null,
      ultimoValor: 0,
      activo: true,
      createdAt: '2026-05-16T00:00:00Z',
      updatedAt: '2026-05-16T00:00:00Z',
    });

    renderWithProviders();

    await screen.findByText('No hay contadores registrados.');
    await user.click(screen.getByRole('button', { name: /nuevo contador/i }));

    await user.type(screen.getByLabelText(/código del contador/i), 'DOC-001');
    await user.type(screen.getByLabelText(/código organización/i), 'ORG-01');
    await user.selectOptions(screen.getByLabelText(/periodicidad/i), 'ANUAL');
    await user.click(screen.getByRole('button', { name: /^crear$/i }));

    expect(numeracionApi.createCounter).toHaveBeenCalledWith({
      codigoContador: 'DOC-001',
      orgDepCod: 'ORG-01',
      tipoCod: 0,
      dfTipo: undefined,
      nivelCod: undefined,
      periodicidad: 'ANUAL',
      valorInicial: 0,
    });
  });
});
