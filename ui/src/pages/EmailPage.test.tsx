import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '@/test/utils';
import EmailPage from './EmailPage';

// Mock API module
vi.mock('@/lib/api/email', () => ({
  listEmailCuentas: vi.fn(),
  getEmailCuenta: vi.fn(),
  createEmailCuenta: vi.fn(),
  updateEmailCuenta: vi.fn(),
  toggleEmailCuenta: vi.fn(),
  testEmailCuentaConnection: vi.fn(),
  getBandejaEmail: vi.fn(),
  pollEmailCuenta: vi.fn(),
  listEmailMensajes: vi.fn(),
  processEmailMensaje: vi.fn(),
  listEmailPollingLogs: vi.fn(),
}));

import {
  listEmailCuentas as mockListCuentas,
  createEmailCuenta as mockCreateCuenta,
  getBandejaEmail as mockBandeja,
  listEmailMensajes as mockListMensajes,
  listEmailPollingLogs as mockListPollingLogs,
} from '@/lib/api/email';

// ─── Mock data ───────────────────────────────────────────────────────────────

const mockCuentas = [
  {
    id: 'cuenta-001',
    nombre: 'Correo Institucional',
    host: 'mail.institucional.cl',
    protocolo: 'IMAP',
    activa: true,
    ultimaVerificacion: '2024-03-15T10:00:00Z',
  },
  {
    id: 'cuenta-002',
    nombre: 'Correo Personal',
    host: 'mail.personal.com',
    protocolo: 'POP3',
    activa: false,
    ultimaVerificacion: undefined,
  },
];

const mockInboxItems = [
  {
    messageId: 'msg-001',
    from: 'remitente@example.com',
    subject: 'Informe mensual',
    bodyPreview: 'Adjunto el informe...',
    receivedAt: '2024-03-15T10:30:00Z',
    hasAttachments: true,
  },
  {
    messageId: 'msg-002',
    from: 'notificaciones@sistema.cl',
    subject: 'Notificación importante',
    bodyPreview: 'Su solicitud ha sido...',
    receivedAt: '2024-03-16T08:00:00Z',
    hasAttachments: false,
  },
];

const mockMensajes = [
  {
    id: 'mensaje-001',
    cuentaId: 'cuenta-001',
    messageId: 'msg-001',
    from: 'remitente@example.com',
    subject: 'Informe mensual',
    bodyPreview: 'Adjunto el informe...',
    receivedAt: '2024-03-15T10:30:00Z',
    estado: 'Pendiente',
    tieneAdjuntos: true,
  },
  {
    id: 'mensaje-002',
    cuentaId: 'cuenta-001',
    messageId: 'msg-002',
    from: 'notificaciones@sistema.cl',
    subject: 'Notificación importante',
    bodyPreview: 'Su solicitud ha sido...',
    receivedAt: '2024-03-16T08:00:00Z',
    estado: 'Procesado',
    tieneAdjuntos: false,
  },
];

const mockPaginatedMensajes = {
  items: mockMensajes,
  totalItems: 2,
  pagina: 1,
  totalPaginas: 1,
};

const mockPollingLogs = [
  {
    id: 'log-001',
    cuentaId: 'cuenta-001',
    cuentaNombre: 'Correo Institucional',
    startedAt: '2024-03-15T10:00:00Z',
    finishedAt: '2024-03-15T10:01:30Z',
    receivedCount: 3,
    processedCount: 2,
    errorCount: 0,
  },
  {
    id: 'log-002',
    cuentaId: 'cuenta-001',
    cuentaNombre: 'Correo Institucional',
    startedAt: '2024-03-16T10:00:00Z',
    finishedAt: '2024-03-16T10:00:45Z',
    receivedCount: 1,
    processedCount: 1,
    errorCount: 1,
    errorMessage: 'Connection timeout',
  },
];

const mockPaginatedPollingLogs = {
  items: mockPollingLogs,
  totalItems: 2,
  pagina: 1,
  totalPaginas: 1,
};

// ─── Setup ───────────────────────────────────────────────────────────────────

beforeEach(() => {
  vi.resetAllMocks();
});

// ─── Tests ───────────────────────────────────────────────────────────────────

describe('EmailPage', () => {
  // ── Rendering ──────────────────────────────────────────────────────────

  it('renders the page title', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    expect(screen.getByText('Email Corporativo')).toBeInTheDocument();
  });

  it('renders all four sections', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Cuentas de Correo')).toBeInTheDocument();
    });
    expect(screen.getByText('Mensajes Importados')).toBeInTheDocument();
    expect(screen.getByText('Historial de Polling')).toBeInTheDocument();
  });

  // ── Data rendering: cuentas ────────────────────────────────────────────

  it('renders cuentas after loading', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Correo Institucional')).toBeInTheDocument();
    });
    expect(screen.getByText('Correo Personal')).toBeInTheDocument();
    expect(screen.getByText('mail.institucional.cl')).toBeInTheDocument();
    expect(screen.getByText('mail.personal.com')).toBeInTheDocument();
  });

  it('shows Activa badge for active cuentas and Inactiva for inactive', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Activa')).toBeInTheDocument();
    });
    expect(screen.getByText('Inactiva')).toBeInTheDocument();
  });

  it('shows action buttons for each cuenta: Test, Activar/Desactivar', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      const testButtons = screen.getAllByRole('button', { name: /^test$/i });
      expect(testButtons.length).toBe(2);
    });

    // Second cuenta is inactive → shows "Activar"
    const activarButtons = screen.getAllByRole('button', { name: /^activar$/i });
    expect(activarButtons.length).toBe(1);

    // First cuenta is active → shows "Desactivar"
    const desactivarButtons = screen.getAllByRole('button', { name: /^desactivar$/i });
    expect(desactivarButtons.length).toBe(1);
  });

  // ── Empty states ───────────────────────────────────────────────────────

  it('shows empty message when no cuentas', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce([]);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(
        screen.getByText('No hay cuentas de correo configuradas.'),
      ).toBeInTheDocument();
    });
  });

  // ── Error states ───────────────────────────────────────────────────────

  it('shows error message when cuentas API fails', async () => {
    vi.mocked(mockListCuentas).mockRejectedValueOnce(new Error('Network error'));
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(
        screen.getByText(/error al cargar las cuentas de correo/i),
      ).toBeInTheDocument();
    });
  });

  // ── Create cuenta modal ────────────────────────────────────────────────

  it('opens create cuenta modal when Nueva Cuenta button is clicked', async () => {
    const user = userEvent.setup();
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Correo Institucional')).toBeInTheDocument();
    });

    const nuevaCuentaButton = screen.getByRole('button', { name: /nueva cuenta/i });
    await user.click(nuevaCuentaButton);

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Nueva Cuenta de Correo')).toBeInTheDocument();
  });

  it('creates a cuenta on form submit', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);
    vi.mocked(mockCreateCuenta).mockResolvedValueOnce({
      id: 'cuenta-nueva',
      nombre: 'Nueva Cuenta',
      host: 'mail.nuevo.cl',
      puerto: 993,
      secure: true,
      username: 'test@nuevo.cl',
      protocolo: 'IMAP',
      activa: true,
    });

    const user = userEvent.setup();
    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Correo Institucional')).toBeInTheDocument();
    });

    // Open modal
    const nuevaCuentaButton = screen.getByRole('button', { name: /nueva cuenta/i });
    await user.click(nuevaCuentaButton);

    // Fill form
    const nombreInput = screen.getByPlaceholderText('Ej: Correo institucional');
    const hostInput = screen.getByPlaceholderText('Ej: mail.dominio.cl');
    const usernameInput = screen.getByPlaceholderText('correo@dominio.cl');
    const passwordInput = screen.getByPlaceholderText('••••••••');

    await user.type(nombreInput, 'Nueva Cuenta');
    await user.type(hostInput, 'mail.nuevo.cl');
    await user.type(usernameInput, 'test@nuevo.cl');
    await user.type(passwordInput, 'secret123');

    // Click submit
    const createButton = screen.getByRole('button', { name: /crear cuenta/i });
    await user.click(createButton);

    await waitFor(() => {
      expect(mockCreateCuenta).toHaveBeenCalledWith(
        expect.objectContaining({
          nombre: 'Nueva Cuenta',
          host: 'mail.nuevo.cl',
          username: 'test@nuevo.cl',
          password: 'secret123',
        }),
      );
    });
  });

  // ── Bandeja section ────────────────────────────────────────────────────

  it('shows bandeja section when a cuenta is selected', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockInboxItems);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    const user = userEvent.setup();
    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Correo Institucional')).toBeInTheDocument();
    });

    // Click on the first cuenta row
    const firstRow = screen.getByText('Correo Institucional').closest('tr');
    expect(firstRow).not.toBeNull();
    await user.click(firstRow!);

    await waitFor(() => {
      expect(
        screen.getByText(/bandeja de entrada — correo institucional/i),
      ).toBeInTheDocument();
    });
    expect(screen.getByText('remitente@example.com')).toBeInTheDocument();
    expect(screen.getByText('Informe mensual')).toBeInTheDocument();
  });

  it('shows Poll Now button when bandeja is visible', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockInboxItems);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    const user = userEvent.setup();
    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Correo Institucional')).toBeInTheDocument();
    });

    const firstRow = screen.getByText('Correo Institucional').closest('tr');
    await user.click(firstRow!);

    await waitFor(() => {
      expect(screen.getByRole('button', { name: /poll now/i })).toBeInTheDocument();
    });
  });

  // ── Toggle inactive filter ─────────────────────────────────────────────

  it('shows inactive accounts toggle checkbox', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    renderWithProviders(<EmailPage />);

    expect(
      screen.getByLabelText(/mostrar cuentas inactivas/i),
    ).toBeInTheDocument();
  });

  // ── Mensajes filter ────────────────────────────────────────────────────

  it('filters mensajes by estado', async () => {
    vi.mocked(mockListCuentas).mockResolvedValueOnce(mockCuentas);
    vi.mocked(mockListMensajes).mockResolvedValueOnce(mockPaginatedMensajes);
    vi.mocked(mockListPollingLogs).mockResolvedValueOnce(mockPaginatedPollingLogs);

    const user = userEvent.setup();
    renderWithProviders(<EmailPage />);

    await waitFor(() => {
      expect(screen.getByText('Informe mensual')).toBeInTheDocument();
    });

    // Find the estado filter combobox (second one) and select "Procesado"
    const selectElements = screen.getAllByRole('combobox');
    // First combos are the filter selects; estado is typically the second one
    const estadoSelect = selectElements.find(
      (el) =>
        el instanceof HTMLSelectElement &&
        Array.from(el.options).some((opt) => opt.value === 'Procesado'),
    );
    expect(estadoSelect).toBeDefined();
    await user.selectOptions(estadoSelect!, 'Procesado');

    await waitFor(() => {
      expect(mockListMensajes).toHaveBeenCalledWith(
        expect.objectContaining({ estado: 'Procesado' }),
      );
    });
  });
});
