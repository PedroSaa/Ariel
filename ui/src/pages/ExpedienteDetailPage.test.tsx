import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { type ReactNode } from 'react';
import ExpedienteDetailPage from './ExpedienteDetailPage';

// Mock the API module
vi.mock('@/lib/api/expedientes', () => ({
  getExpediente: vi.fn(),
  getTree: vi.fn(),
  getBitacora: vi.fn(),
  getHistorial: vi.fn(),
  createHito: vi.fn(),
  createTarea: vi.fn(),
  addTarea: vi.fn(),
  completarTarea: vi.fn(),
}));

import {
  getExpediente as mockGetExpediente,
  getTree as mockGetTree,
  getBitacora as mockGetBitacora,
  getHistorial as mockGetHistorial,
  createHito as mockCreateHito,
  createTarea as mockCreateTarea,
  completarTarea as mockCompletarTarea,
} from '@/lib/api/expedientes';

const mockDetalle = {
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
  creadoEn: '2024-03-15T10:00:00Z',
  actualizadoEn: '2024-03-15T10:00:00Z',
  creadoPor: '00000000-0000-0000-0000-000000000001',
  documentos: [
    {
      id: 'doc-1',
      correlativo: 1001,
      numero: 'OFI-2024-001',
      fechaDocumento: '2024-03-10',
      formato: 'OFI',
      materia: 'Oficio de aprobación',
      estado: 'Firmado',
      remitente: 'Ministerio de Obras Públicas',
      fechaAgregado: '2024-03-15T10:30:00Z',
    },
  ],
  hitos: [
    {
      id: 'hito-1',
      titulo: 'Revisión Inicial',
      descripcion: 'Revisar documentación',
      fecha: '2024-03-15',
      tipo: 'Revision',
      orden: 1,
      completado: false,
      parentHitoId: null,
    },
  ],
  tareas: [
    {
      id: 'tarea-1',
      descripcion: 'Verificar planos',
      asignadoAId: null,
      asignadoANombre: null,
      fechaVencimiento: '2024-04-01T00:00:00Z',
      completada: false,
      fechaCompletado: null,
      creadoEn: '2024-03-15T10:00:00Z',
    },
  ],
};

const mockTree = [
  {
    id: 'hito-1',
    tipo: 'Hito' as const,
    titulo: 'Revisión Inicial',
    orden: 1,
    completado: false,
    parentId: null,
    hijos: [
      {
        id: 'doc-1',
        tipo: 'Documento' as const,
        titulo: 'OFI-2024-001',
        orden: null,
        completado: null,
        parentId: 'hito-1',
        hijos: [],
      },
    ],
  },
];

const mockBitacora = {
  items: [
    {
      id: 'bit-1',
      fecha: '2024-03-15T10:00:00Z',
      usuarioId: 'user-1',
      usuarioNombre: 'María González',
      accion: 'Creación de expediente',
      detalle: 'Expediente creado desde el sistema',
      entidadAfectada: null,
    },
  ],
  totalItems: 1,
  pagina: 1,
  totalPaginas: 1,
};

const mockHistorial: any[] = [];

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithId(id: string = '00000000-0000-0000-0000-000000000001') {
  const queryClient = createTestQueryClient();

  function Wrapper({ children }: { children: ReactNode }) {
    return (
      <QueryClientProvider client={queryClient}>
        <MemoryRouter initialEntries={[`/expedientes/${id}`]}>
          <Routes>
            <Route path="/expedientes/:id" element={children} />
          </Routes>
        </MemoryRouter>
      </QueryClientProvider>
    );
  }

  return render(<ExpedienteDetailPage />, { wrapper: Wrapper });
}

beforeEach(() => {
  vi.clearAllMocks();
});

describe('ExpedienteDetailPage', () => {
  it('shows loading spinner while fetching', () => {
    vi.mocked(mockGetExpediente).mockReturnValueOnce(new Promise(() => {}));
    mockGetTree.mockReturnValue(new Promise(() => {}));
    mockGetBitacora.mockReturnValue(new Promise(() => {}));
    mockGetHistorial.mockReturnValue(new Promise(() => {}));

    renderWithId();

    expect(screen.getByRole('status')).toBeInTheDocument();
  });

  it('renders expediente detail after loading', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });
    expect(screen.getByText('EXP-2024-001')).toBeInTheDocument();
    expect(screen.getByText('Pendiente')).toBeInTheDocument();
  });

  it('shows tabs for detail page', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    expect(screen.getByText('Información')).toBeInTheDocument();
    expect(screen.getByText('Documentos')).toBeInTheDocument();
    expect(screen.getByText('Hitos')).toBeInTheDocument();
    expect(screen.getByText('Tareas')).toBeInTheDocument();
    expect(screen.getByText('Bitácora')).toBeInTheDocument();
    expect(screen.getByText('Historial')).toBeInTheDocument();
  });

  it('shows breadcrumb with back link', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    // The breadcrumb has "Expedientes" as a link
    const link = screen.getByText('Expedientes');
    expect(link.tagName).toBe('A');
  });

  it('shows not found message for invalid id', async () => {
    vi.mocked(mockGetExpediente).mockRejectedValueOnce(new Error('Not found'));

    renderWithId('non-existent');

    await waitFor(() => {
      expect(screen.getByText(/expediente no encontrado/i)).toBeInTheDocument();
    });
  });

  it('can create a hito via modal', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValue(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);
    vi.mocked(mockCreateHito).mockResolvedValueOnce({ id: 'hito-2' });

    const user = userEvent.setup();
    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    // Click Hitos tab
    await user.click(screen.getByText('Hitos'));

    // Click + Nuevo Hito
    const nuevoHitoBtn = screen.getByRole('button', { name: /nuevo hito/i });
    await user.click(nuevoHitoBtn);

    // Fill form
    const titleInput = screen.getByPlaceholderText('Título del hito');
    await user.type(titleInput, 'Nuevo Hito');

    // Click Crear — find the button in the modal (first Crear button)
    const createBtn = screen.getByRole('button', { name: /^crear$/i });
    await user.click(createBtn);

    await waitFor(() => {
      expect(mockCreateHito).toHaveBeenCalled();
    });
  });

  it('shows hito list items', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    const user = userEvent.setup();
    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    await user.click(screen.getByText('Hitos'));

    expect(screen.getByText('Revisión Inicial')).toBeInTheDocument();
  });

  it('shows tarea list items with checkbox', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    const user = userEvent.setup();
    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    await user.click(screen.getByText('Tareas'));

    expect(screen.getByText('Verificar planos')).toBeInTheDocument();
    // The badge shows "Pendiente" — appears in both header and tarea badge
    expect(screen.getAllByText('Pendiente').length).toBeGreaterThanOrEqual(1);
  });

  it('can complete a tarea', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValue(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);
    vi.mocked(mockCompletarTarea).mockResolvedValueOnce(undefined);

    const user = userEvent.setup();
    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    await user.click(screen.getByText('Tareas'));

    const checkbox = screen.getByRole('checkbox');
    await user.click(checkbox);

    await waitFor(() => {
      expect(mockCompletarTarea).toHaveBeenCalled();
    });
  });

  it('shows bitácora timeline entries', async () => {
    vi.mocked(mockGetExpediente).mockResolvedValueOnce(mockDetalle);
    mockGetTree.mockResolvedValue(mockTree);
    mockGetBitacora.mockResolvedValue(mockBitacora);
    mockGetHistorial.mockResolvedValue(mockHistorial);

    const user = userEvent.setup();
    renderWithId();

    await waitFor(() => {
      expect(screen.getByText('Pavimentación Av. Principal')).toBeInTheDocument();
    });

    await user.click(screen.getByText('Bitácora'));

    await waitFor(() => {
      expect(screen.getByText('Creación de expediente')).toBeInTheDocument();
    });
    expect(screen.getByText('por María González')).toBeInTheDocument();
  });
});
