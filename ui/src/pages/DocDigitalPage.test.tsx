import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders } from '@/test/utils';
import DocDigitalPage from './DocDigitalPage';

// Mock API module
vi.mock('@/lib/api/docdigital', () => ({
  getDocDigitalBandeja: vi.fn(),
  listDocDigitalDocumentos: vi.fn(),
  registrarDocDigital: vi.fn(),
  enviarDocDigital: vi.fn(),
  getDocDigitalPdfUrl: vi.fn(),
  refreshTracking: vi.fn(),
}));

import {
  getDocDigitalBandeja as mockBandeja,
  listDocDigitalDocumentos as mockListDocumentos,
  registrarDocDigital as mockRegistrar,
  enviarDocDigital as mockEnviar,
  getDocDigitalPdfUrl as mockPdf,
  refreshTracking as mockRefresh,
} from '@/lib/api/docdigital';

// ─── Mock data ───────────────────────────────────────────────────────────────

const mockBandejaItems = [
  {
    docDigitalId: 'DD-INBOX-001',
    cite: 'CITE-INBOX-001',
    remitente: 'Ministerio de Salud',
    fechaRecepcion: '2024-03-15',
  },
  {
    docDigitalId: 'DD-INBOX-002',
    cite: 'CITE-INBOX-002',
    remitente: 'Contraloría General',
    fechaRecepcion: '2024-03-16',
  },
];

const mockDocs = [
  {
    id: '00000000-0000-0000-0000-000000000001',
    documentoId: '00000000-0000-0000-0000-000000000010',
    docDigitalId: 'DD-REG-001',
    cite: 'CITE-REG-001',
    estado: 'Pendiente',
    fechaUltimaActualizacion: '2024-03-15T10:00:00Z',
  },
  {
    id: '00000000-0000-0000-0000-000000000002',
    documentoId: '00000000-0000-0000-0000-000000000011',
    docDigitalId: 'DD-REG-002',
    cite: 'CITE-REG-002',
    estado: 'Entregado',
    fechaUltimaActualizacion: '2024-03-20T14:30:00Z',
  },
  {
    id: '00000000-0000-0000-0000-000000000003',
    documentoId: '00000000-0000-0000-0000-000000000012',
    docDigitalId: 'DD-REG-003',
    cite: 'CITE-REG-003',
    estado: 'Archivado',
    fechaUltimaActualizacion: '2024-04-01T09:15:00Z',
  },
];

const mockPaginatedDocs = {
  items: mockDocs,
  totalItems: 3,
  pagina: 1,
  totalPaginas: 1,
};

// ─── Setup ───────────────────────────────────────────────────────────────────

beforeEach(() => {
  vi.resetAllMocks();
});

// ─── Tests ───────────────────────────────────────────────────────────────────

describe('DocDigitalPage', () => {
  // ── Rendering ──────────────────────────────────────────────────────────

  it('renders the page title', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);
    expect(screen.getByText('DocDigital')).toBeInTheDocument();
  });

  it('renders both sections: Bandeja de Entrada and Documentos Registrados', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Bandeja de Entrada')).toBeInTheDocument();
    });
    expect(screen.getByText('Documentos Registrados')).toBeInTheDocument();
  });

  // ── Loading states ─────────────────────────────────────────────────────

  it('shows skeleton rows while bandeja is loading', () => {
    vi.mocked(mockBandeja).mockReturnValueOnce(new Promise(() => {}));
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);

    renderWithProviders(<DocDigitalPage />);

    const skeletonRows = document.querySelectorAll('.animate-pulse');
    expect(skeletonRows.length).toBeGreaterThan(0);
  });

  // ── Data rendering: bandeja ────────────────────────────────────────────

  it('renders bandeja items after loading', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Ministerio de Salud')).toBeInTheDocument();
    });
    expect(screen.getByText('Contraloría General')).toBeInTheDocument();
    expect(screen.getByText('CITE-INBOX-001')).toBeInTheDocument();
    expect(screen.getByText('CITE-INBOX-002')).toBeInTheDocument();
  });

  it('shows Registrar button for each bandeja item', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      // Only the per-row "Registrar" buttons, not "+ Registrar Manual"
      const registrarButtons = screen.getAllByRole('button', { name: 'Registrar' });
      expect(registrarButtons.length).toBe(mockBandejaItems.length);
    });
  });

  // ── Data rendering: documentos ─────────────────────────────────────────

  it('renders registered documentos after loading', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DD-REG-001')).toBeInTheDocument();
    });
    expect(screen.getByText('DD-REG-002')).toBeInTheDocument();
    expect(screen.getByText('DD-REG-003')).toBeInTheDocument();
  });

  it('renders estado badges for each documento', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Pendiente')).toBeInTheDocument();
      expect(screen.getByText('Entregado')).toBeInTheDocument();
      expect(screen.getByText('Archivado')).toBeInTheDocument();
    });
  });

  it('shows Enviar button only for Pendiente estado', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      const enviarButtons = screen.getAllByRole('button', { name: /^enviar$/i });
      expect(enviarButtons.length).toBe(1);
    });
  });

  it('shows Actualizar and PDF buttons for each documento row', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      const actualizarButtons = screen.getAllByRole('button', { name: /^actualizar$/i });
      expect(actualizarButtons.length).toBe(3);
      const pdfButtons = screen.getAllByRole('button', { name: /^pdf$/i });
      expect(pdfButtons.length).toBe(3);
    });
  });

  // ── Empty states ───────────────────────────────────────────────────────

  it('shows empty message when bandeja is empty', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce([]);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);

    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(
        screen.getByText('No hay documentos pendientes en la bandeja DocDigital.'),
      ).toBeInTheDocument();
    });
  });

  it('shows empty message when no registered documentos', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce({
      items: [],
      totalItems: 0,
      pagina: 1,
      totalPaginas: 1,
    });

    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(
        screen.getByText('No hay documentos registrados para los filtros seleccionados.'),
      ).toBeInTheDocument();
    });
  });

  // ── Error states ───────────────────────────────────────────────────────

  it('shows bandeja error message when bandeja API fails', async () => {
    vi.mocked(mockBandeja).mockRejectedValueOnce(new Error('Network error'));
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);

    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(
        screen.getByText(/error al cargar la bandeja docdigital/i),
      ).toBeInTheDocument();
    });
  });

  it('shows documentos error message when documentos API fails', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockRejectedValueOnce(new Error('DB error'));

    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(
        screen.getByText(/error al cargar los documentos registrados/i),
      ).toBeInTheDocument();
    });
  });

  // ── Registrar modal ────────────────────────────────────────────────────

  it('opens registrar modal when Registrar button is clicked on a bandeja item', async () => {
    const user = userEvent.setup();
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Ministerio de Salud')).toBeInTheDocument();
    });

    // Click the first per-row Registrar button (not the header "+ Registrar Manual")
    const rowRegistrarButtons = screen.getAllByRole('button', { name: 'Registrar' });
    await user.click(rowRegistrarButtons[0]);

    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Registrar Documento DocDigital')).toBeInTheDocument();
  });

  it('pre-fills registrar form from bandeja item', async () => {
    const user = userEvent.setup();
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Ministerio de Salud')).toBeInTheDocument();
    });

    // Click the first per-row Registrar button
    const rowRegistrarButtons = screen.getAllByRole('button', { name: 'Registrar' });
    await user.click(rowRegistrarButtons[0]);

    // Form fields should be pre-filled from the first bandeja item
    const docDigitalIdInput = screen.getByPlaceholderText(
      'ID del documento en DocDigital',
    ) as HTMLInputElement;
    const citeInput = screen.getByPlaceholderText('Cite del documento') as HTMLInputElement;
    const remitenteInput = screen.getByPlaceholderText(
      'Organismo o persona remitente',
    ) as HTMLInputElement;

    expect(docDigitalIdInput.value).toBe('DD-INBOX-001');
    expect(citeInput.value).toBe('CITE-INBOX-001');
    expect(remitenteInput.value).toBe('Ministerio de Salud');
  });

  it('calls registrarDocDigital on successful registration', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    vi.mocked(mockRegistrar).mockResolvedValueOnce({ ...mockDocs[0] });

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Ministerio de Salud')).toBeInTheDocument();
    });

    // Click the first per-row Registrar button
    const rowRegistrarButtons = screen.getAllByRole('button', { name: 'Registrar' });
    await user.click(rowRegistrarButtons[0]);

    // Fill materia
    const materiaInput = screen.getByPlaceholderText('Materia o asunto del documento');
    await user.type(materiaInput, 'Informe de gestión');

    // Click submit in the modal footer
    const allRegButtons = screen.getAllByRole('button', { name: 'Registrar' });
    // The modal footer button is the last "Registrar" button
    await user.click(allRegButtons[allRegButtons.length - 1]);

    await waitFor(() => {
      expect(mockRegistrar).toHaveBeenCalledWith(
        expect.objectContaining({
          docDigitalId: 'DD-INBOX-001',
          cite: 'CITE-INBOX-001',
          remitente: 'Ministerio de Salud',
          materia: 'Informe de gestión',
        }),
      );
    });
  });

  // ── Enviar mutation ────────────────────────────────────────────────────

  it('calls enviarDocDigital when Enviar button is confirmed', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    vi.mocked(mockEnviar).mockResolvedValueOnce({ ...mockDocs[0], estado: 'Entregado' });
    vi.spyOn(window, 'confirm').mockReturnValueOnce(true);

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DD-REG-001')).toBeInTheDocument();
    });

    const enviarButton = screen.getByRole('button', { name: /^enviar$/i });
    await user.click(enviarButton);

    await waitFor(() => {
      expect(mockEnviar).toHaveBeenCalledWith({
        documentoId: mockDocs[0].documentoId,
      });
    });
  });

  // ── Refresh tracking ───────────────────────────────────────────────────

  it('calls refreshTracking for a single document', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    vi.mocked(mockRefresh).mockResolvedValueOnce({ documentosActualizados: 1 });

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DD-REG-001')).toBeInTheDocument();
    });

    // Click a per-row "Actualizar" button — the first one in the doc grid
    const actualizarButtons = screen.getAllByRole('button', { name: /^actualizar$/i });
    await user.click(actualizarButtons[0]);

    await waitFor(() => {
      expect(mockRefresh).toHaveBeenCalledWith({
        documentoId: mockDocs[0].documentoId,
      });
    });
  });

  it('calls bulk refreshTracking when header button is clicked', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    vi.mocked(mockRefresh).mockResolvedValueOnce({ documentosActualizados: 3 });

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DocDigital')).toBeInTheDocument();
    });

    const bulkButton = screen.getByRole('button', { name: /actualizar seguimiento/i });
    await user.click(bulkButton);

    await waitFor(() => {
      expect(mockRefresh).toHaveBeenCalledWith({});
    });
  });

  // ── Download PDF ───────────────────────────────────────────────────────

  it('calls getDocDigitalPdfUrl when PDF button is clicked', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);
    vi.mocked(mockPdf).mockResolvedValueOnce('blob:mock-url');

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DD-REG-001')).toBeInTheDocument();
    });

    const pdfButtons = screen.getAllByRole('button', { name: /^pdf$/i });
    await user.click(pdfButtons[0]);

    await waitFor(() => {
      expect(mockPdf).toHaveBeenCalledWith(mockDocs[0].id);
    });
  });

  // ── Estado filter ──────────────────────────────────────────────────────

  it('filters documentos by estado', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('DD-REG-001')).toBeInTheDocument();
    });

    // The estado filter is the first combobox on the page
    const selectElements = screen.getAllByRole('combobox');
    await user.selectOptions(selectElements[0], 'Entregado');

    await waitFor(() => {
      expect(mockListDocumentos).toHaveBeenLastCalledWith(
        expect.objectContaining({ estado: 'Entregado' }),
      );
    });
  });

  // ── "Registrar Manual" button ──────────────────────────────────────────

  it('opens registrar modal with generated docDigitalId when + Registrar Manual is clicked', async () => {
    vi.mocked(mockBandeja).mockResolvedValueOnce(mockBandejaItems);
    vi.mocked(mockListDocumentos).mockResolvedValueOnce(mockPaginatedDocs);

    const user = userEvent.setup();
    renderWithProviders(<DocDigitalPage />);

    await waitFor(() => {
      expect(screen.getByText('Bandeja de Entrada')).toBeInTheDocument();
    });

    const manualButton = screen.getByRole('button', { name: /registrar manual/i });
    await user.click(manualButton);

    expect(screen.getByRole('dialog')).toBeInTheDocument();

    const docDigitalIdInput = screen.getByPlaceholderText(
      'ID del documento en DocDigital',
    ) as HTMLInputElement;
    expect(docDigitalIdInput.value).toContain('manual-');
  });
});
