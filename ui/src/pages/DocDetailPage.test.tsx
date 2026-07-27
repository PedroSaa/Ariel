import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AuthProvider } from '../contexts/AuthContext';
import DocDetailPage from './DocDetailPage';
import { setupAuthInStorage, clearAuthFromStorage, mockUser } from '@/test/utils';

// Mock the API modules
vi.mock('../lib/api/documentos', () => ({
  getDocumentoDetalle: vi.fn(),
  createDocumentoTarea: vi.fn(),
  updateDocumentoTarea: vi.fn(),
  responderDocumentoTarea: vi.fn(),
  completarDocumentoTarea: vi.fn(),
  anularDocumentoTarea: vi.fn(),
}));

vi.mock('../lib/api/documento-online', () => ({
  getDocumentoOnlineConfig: vi.fn(),
  getDocumentoOnlineVersions: vi.fn(),
  getDocumentoOnlineState: vi.fn(),
  getDocumentoOnlineFields: vi.fn(),
}));

vi.mock('../components/molecules/UserSearchSelect', () => ({
  default: ({ placeholder = 'Buscar usuario...' }: { placeholder?: string }) => (
    <input aria-label={placeholder} placeholder={placeholder} />
  ),
}));

import { getDocumentoDetalle as mockGetDetalle } from '../lib/api/documentos';
import { createDocumentoTarea as mockCreateDocumentoTarea } from '../lib/api/documentos';
import { anularDocumentoTarea as mockAnularDocumentoTarea } from '../lib/api/documentos';
import { getDocumentoOnlineConfig as mockGetConfig } from '../lib/api/documento-online';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithRoute(route: string) {
  const queryClient = createTestQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={[route]}>
        <AuthProvider>
          <Routes>
            <Route path="/documentos/:id" element={<DocDetailPage />} />
            <Route path="/documentos" element={<div>Search Page</div>} />
          </Routes>
        </AuthProvider>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

function todayInputValue() {
  const now = new Date();
  const local = new Date(now.getTime() - now.getTimezoneOffset() * 60000);
  return local.toISOString().slice(0, 10);
}

const mockDoc = {
  id: 'doc-1',
  correlativo: 1001,
  numero: 'OFI-2024-0001',
  fechaDocumento: '2024-03-15T10:00:00Z',
  formato: 'OFI' as const,
  remitente: 'Ministerio de Salud',
  materia: 'Solicitud de informe técnico sobre pavimentación',
  prioridad: 'Alta',
  estado: 'Pendiente' as const,
  destacado: false,
  esExterno: false,
  creadoEn: '2024-03-15T10:00:00Z',
  actualizadoEn: '2024-03-15T12:00:00Z',
  nombreCreador: 'Juan Pérez',
  nombreDestinatario: 'María García',
  nombreDepartamentoDestino: 'Dirección de Obras',
  adjuntos: [
    { id: 'adj-1', nombreArchivo: 'informe.pdf', url: '/files/adj-1', tamano: 2048000, creadoEn: '2024-03-15T10:30:00Z' },
  ],
  tareas: [
    {
      id: 't-1',
      descripcion: 'Revisar informe',
      asignadoAId: mockUser.id,
      asignadoANombre: mockUser.nombre,
      mandanteId: mockUser.id,
      mandanteNombre: mockUser.nombre,
      observacion: 'Seguimiento inicial',
      respuesta: null,
      fechaRespuesta: null,
      fechaCumplimiento: null,
      completada: false,
      anulada: false,
      creadoEn: '2024-03-15T10:00:00Z',
      respuestas: [
        {
          id: 'r-1',
          usuarioId: mockUser.id,
          usuarioNombre: mockUser.nombre,
          texto: 'Primer avance',
          completa: false,
          creadoEn: '2024-03-15T11:00:00Z',
        },
      ],
    },
  ],
  historial: [
    {
      id: 'h-1',
      usuarioId: 'u-1',
      nombreUsuario: 'Juan Pérez',
      accion: 'Creación',
      observacion: null,
      destinatarioId: null,
      nombreDestinatario: null,
      fechaMovimiento: '2024-03-15T10:00:00Z',
    },
  ],
  observaciones: [
    {
      id: 'o-1',
      usuarioId: 'u-1',
      nombreUsuario: 'Juan Pérez',
      texto: 'Documento requiere revisión urgente',
      creadoEn: '2024-03-15T10:05:00Z',
    },
  ],
  referencias: [
    {
      id: 'r-1',
      documentoReferenciadoId: 'doc-99',
      creadoEn: '2024-03-15T10:00:00Z',
    },
  ],
};

beforeEach(() => {
  vi.clearAllMocks();
  setupAuthInStorage(mockUser);
  vi.mocked(mockGetDetalle).mockResolvedValue(mockDoc);
  vi.mocked(mockGetConfig).mockResolvedValue(null as never); // default: no config
});

afterEach(() => {
  clearAuthFromStorage();
});

describe('DocDetailPage', () => {
  it('renders document header with format and correlativo', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => {
      const headings = screen.getAllByText(/OFI.*1001/);
      expect(headings.length).toBeGreaterThanOrEqual(1);
      expect(screen.getByText('Solicitud de informe técnico sobre pavimentación')).toBeInTheDocument();
    });
  });

  it('renders breadcrumb navigation', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => {
      expect(screen.getByText('Documentos')).toBeInTheDocument();
    });
  });

  it('renders tab panel with 6 tabs', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => {
      expect(screen.getByText('Info')).toBeInTheDocument();
      expect(screen.getByText('Tareas')).toBeInTheDocument();
      expect(screen.getByText('Adjuntos')).toBeInTheDocument();
      expect(screen.getByText('Observaciones')).toBeInTheDocument();
      expect(screen.getByText('Referencias')).toBeInTheDocument();
      expect(screen.getByText('Historial')).toBeInTheDocument();
    });
  });

  it('shows metadata in Info tab by default', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => {
      expect(screen.getByText('Información del Documento')).toBeInTheDocument();
      expect(screen.getByText('Tipo de Documento')).toBeInTheDocument();
      expect(screen.getByText('Correlativo')).toBeInTheDocument();
      expect(screen.getByText('1001')).toBeInTheDocument();
      expect(screen.getByText('Destinos')).toBeInTheDocument();
      expect(screen.getByText('Fechas')).toBeInTheDocument();
    });
  });

  it('switches tabs on click', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => screen.getByText('Info'));

    await user.click(screen.getByText('Tareas'));
    await waitFor(() => {
      expect(screen.getByText('Tarea')).toBeInTheDocument();
      expect(screen.getByText('Ejecutor')).toBeInTheDocument();
      expect(screen.getByText('Revisar informe')).toBeInTheDocument();
      expect(screen.getAllByRole('button', { name: 'Agregar avance' }).length).toBeGreaterThan(0);
      expect(screen.getByRole('button', { name: /nueva tarea/i })).toBeInTheDocument();
    });
  });

  it('shows loading spinner initially', () => {
    vi.mocked(mockGetDetalle).mockImplementationOnce(() => new Promise(() => {}));
    renderWithRoute('/documentos/doc-1');
    // Spinner should be visible
    const spinners = document.querySelectorAll('.animate-spin');
    expect(spinners.length).toBeGreaterThan(0);
  });

  it('shows 404 message for missing document', async () => {
    const error = new Error('Not Found') as Error & { response: { status: number } };
    error.response = { status: 404 };
    vi.mocked(mockGetDetalle).mockRejectedValueOnce(error);

    renderWithRoute('/documentos/nonexistent');
    await waitFor(() => {
      expect(screen.getByText('Documento no encontrado')).toBeInTheDocument();
    });
  });

  it('shows error state for non-404 errors', async () => {
    vi.mocked(mockGetDetalle).mockRejectedValueOnce(new Error('Server error'));

    renderWithRoute('/documentos/doc-1');
    await waitFor(() => {
      expect(screen.getByText(/Error al cargar el detalle/)).toBeInTheDocument();
    });
  });

  it('shows tabs with counts', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => screen.getByText('Info'));

    // Adjuntos should show count badge with 1
    const adjuntosTab = screen.getByText('Adjuntos').closest('button');
    expect(adjuntosTab?.textContent).toContain('1');
  });

  it('opens new task modal with user selector and default dates', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));

    await user.click(screen.getByRole('button', { name: /nueva tarea/i }));

    expect(screen.getByText('Nueva Tarea')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Descripción de la tarea')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Buscar usuario responsable...')).toBeInTheDocument();
    expect(screen.getByDisplayValue(mockUser.nombre)).toBeInTheDocument();
    expect(screen.getAllByDisplayValue(todayInputValue())).toHaveLength(2);
  });

  it('creates a task and shows success feedback', async () => {
    const user = userEvent.setup();
    vi.mocked(mockCreateDocumentoTarea).mockResolvedValueOnce({ id: 'task-123' });

    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getByRole('button', { name: /nueva tarea/i }));
    await user.type(screen.getByPlaceholderText('Descripción de la tarea'), 'Nueva tarea para prueba');
    await user.click(screen.getByRole('button', { name: 'Guardar' }));

    await waitFor(() => {
      expect(mockCreateDocumentoTarea).toHaveBeenCalledTimes(1);
      expect(mockCreateDocumentoTarea).toHaveBeenCalledWith('doc-1', expect.objectContaining({
        descripcion: 'Nueva tarea para prueba',
        asignadoAId: mockUser.id,
        fechaRespuesta: todayInputValue(),
        fechaCumplimiento: todayInputValue(),
      }));
      expect(screen.getByRole('alert')).toHaveTextContent('Tarea creada correctamente.');
    });
  });

  it('shows row actions for assigned user responses', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    expect(screen.getAllByRole('button', { name: 'Agregar avance' }).length).toBeGreaterThan(0);

    expect(screen.getAllByRole('button', { name: 'Agregar avance' }).length).toBeGreaterThan(0);
    expect(screen.getAllByRole('button', { name: 'Dar por cumplida' }).length).toBeGreaterThan(0);
    expect(screen.getAllByRole('button', { name: 'Modificar Tarea (solo Mandante)' }).length).toBeGreaterThan(0);
    expect(screen.getAllByRole('button', { name: /Ver \d+|Sin respuestas|Avances/ }).length).toBeGreaterThan(0);
    expect(screen.getAllByRole('button', { name: 'Anular tarea' }).length).toBeGreaterThan(0);
  });

  it('annuls a task from the row menu', async () => {
    const user = userEvent.setup();
    vi.mocked(mockAnularDocumentoTarea).mockResolvedValueOnce();

    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getAllByRole('button', { name: 'Anular tarea' })[0]);

    await waitFor(() => {
      expect(mockAnularDocumentoTarea).toHaveBeenCalledWith('doc-1', 't-1');
    });
  });

  it('marks annulled tasks and disables inappropriate actions', async () => {
    const user = userEvent.setup();
    vi.mocked(mockGetDetalle).mockResolvedValueOnce({
      ...mockDoc,
      tareas: [{
        ...mockDoc.tareas[0],
        anulada: true,
      }],
    });

    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));

    expect(screen.getByText('Anulada')).toBeInTheDocument();

    await user.click(screen.getAllByRole('button', { name: 'Agregar avance' })[0]);

    expect(screen.getAllByRole('button', { name: 'Agregar avance' })[0]).toBeDisabled();
    expect(screen.getAllByRole('button', { name: 'Dar por cumplida' })[0]).toBeDisabled();
    expect(screen.queryByRole('button', { name: 'Modificar Tarea (solo Mandante)' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Anular tarea' })).not.toBeInTheDocument();
  });

  it('shows child rows and expands responses inline', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getAllByRole('button', { name: /Ver 1/ })[0]);

    expect(screen.getByText('Validar antecedentes')).toBeInTheDocument();
    expect(screen.getByText('Hija')).toBeInTheDocument();
    expect(screen.getByText('Subtarea hija')).toBeInTheDocument();
    expect(screen.getByText('Avances / respuestas')).toBeInTheDocument();
    expect(screen.getByText('Primer avance')).toBeInTheDocument();
  });

  it('opens child task modal from parent task and creates a child row', async () => {
    const user = userEvent.setup();
    vi.mocked(mockCreateDocumentoSubtarea).mockResolvedValueOnce({ id: 'st-99' });

    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getAllByRole('button', { name: 'Nueva tarea hija' })[0]);

    expect(screen.getByText('Nueva Tarea Hija')).toBeInTheDocument();
    expect(screen.getByText('Tarea padre')).toBeInTheDocument();

    await user.type(screen.getByPlaceholderText('Descripción de la tarea'), 'Nueva tarea hija para prueba');

    await user.click(screen.getByRole('button', { name: 'Guardar' }));

    await waitFor(() => {
      expect(mockCreateDocumentoSubtarea).toHaveBeenCalledWith('doc-1', 't-1', expect.objectContaining({
        descripcion: 'Nueva tarea hija para prueba',
        asignadoAId: mockUser.id,
        fechaRespuesta: todayInputValue(),
        fechaCumplimiento: todayInputValue(),
      }));
      expect(screen.getByRole('alert')).toHaveTextContent('Tarea hija creada correctamente.');
    });
  });

  it('opens child response modal from a child row', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getAllByRole('button', { name: 'Dar por cumplida' })[1]);

    expect(screen.getByText('Responder Tarea Hija')).toBeInTheDocument();
    expect(screen.queryByText('Subtareas')).not.toBeInTheDocument();

    await user.type(screen.getByLabelText('Respuesta / avance'), 'Cierro con pendientes');

    const saveButton = screen.getByRole('button', { name: 'Guardar' });
    expect(saveButton).toBeEnabled();
  });

  it('opens advance responses without forcing completion', async () => {
    const user = userEvent.setup();
    renderWithRoute('/documentos/doc-1');

    await waitFor(() => screen.getByText('Info'));
    await user.click(screen.getByText('Tareas'));
    await user.click(screen.getAllByRole('button', { name: 'Agregar avance' })[0]);

    expect(screen.getByText('Responder Tarea')).toBeInTheDocument();
    expect(screen.getByLabelText('Dar por cumplida la tarea')).not.toBeChecked();
    await user.type(screen.getByLabelText('Respuesta / avance'), 'Avance registrado');
    expect(screen.getByRole('button', { name: 'Guardar' })).toBeEnabled();
  });

  // ─── Documento Online Tab Integration Tests ────────────────────────────

  it('shows 6 tabs when tieneDocumentoOnline is false', async () => {
    renderWithRoute('/documentos/doc-1');
    await waitFor(() => screen.getByText('Info'));

    // Doc. Online tab should NOT be visible
    expect(screen.queryByText('Doc. Online')).not.toBeInTheDocument();

    // The 6 standard tabs should be visible
    expect(screen.getByText('Info')).toBeInTheDocument();
    expect(screen.getByText('Tareas')).toBeInTheDocument();
    expect(screen.getByText('Adjuntos')).toBeInTheDocument();
    expect(screen.getByText('Observaciones')).toBeInTheDocument();
    expect(screen.getByText('Referencias')).toBeInTheDocument();
    expect(screen.getByText('Historial')).toBeInTheDocument();
  });

  it('shows 7 tabs when tieneDocumentoOnline is true', async () => {
    vi.mocked(mockGetDetalle).mockResolvedValue({
      ...mockDoc,
      tieneDocumentoOnline: true,
    });

    const mockOnlineConfig = {
      document: {
        key: 'doc-online-1_1',
        title: 'OFI-2024-0001.docx',
        url: 'https://onlyoffice.example.com/cache/doc-1/output.docx',
        fileType: 'docx',
      },
      editorConfig: {
        callbackUrl: 'https://api.example.com/api/documentos/doc-1/online/callback',
        lang: 'es-CL',
        mode: 'edit' as const,
        user: { id: 'user-1', name: 'Juan Pérez' },
      },
      documentType: 'word',
      type: 'desktop' as const,
    };
    vi.mocked(mockGetConfig).mockResolvedValue(mockOnlineConfig);

    renderWithRoute('/documentos/doc-1');

    await waitFor(() => {
      // Doc. Online tab should now be visible
      expect(screen.getByText('Doc. Online')).toBeInTheDocument();
    });

    // All 7 tabs should be present
    expect(screen.getByText('Info')).toBeInTheDocument();
    expect(screen.getByText('Tareas')).toBeInTheDocument();
    expect(screen.getByText('Adjuntos')).toBeInTheDocument();
    expect(screen.getByText('Observaciones')).toBeInTheDocument();
    expect(screen.getByText('Referencias')).toBeInTheDocument();
    expect(screen.getByText('Historial')).toBeInTheDocument();
  });

  it('falls back to first tab when URL tab is hidden', async () => {
    renderWithRoute('/documentos/doc-1?tab=doconline');
    await waitFor(() => screen.getByText('Info'));

    // Since tieneDocumentoOnline is false, doconline tab is hidden,
    // so it should fall back to the first visible tab (Info)
    expect(screen.getByText('Info')).toBeInTheDocument();

    // Info tab content should be shown
    await waitFor(() => {
      expect(screen.getByText('Información del Documento')).toBeInTheDocument();
    });
  });
});
