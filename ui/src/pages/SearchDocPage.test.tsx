import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BrowserRouter } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import SearchDocPage from './SearchDocPage';

// Mock the API module
vi.mock('../lib/api/documentos', () => ({
  searchDocumentos: vi.fn(),
}));

import { searchDocumentos as mockSearch } from '../lib/api/documentos';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithProviders(ui: React.ReactElement) {
  const queryClient = createTestQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>
      <BrowserRouter>
        {ui}
      </BrowserRouter>
    </QueryClientProvider>,
  );
}

const mockResult = {
  items: [
    {
      id: 'doc-1',
      correlativo: 1001,
      numero: 'OFI-2024-0001',
      fecha: '2024-03-15',
      formato: 'OFI' as const,
      remitente: 'Ministerio de Salud',
      destinatario: 'Oficina de Partes',
      departamento: 'Dirección',
      estado: 'Pendiente' as const,
      prioridad: 'Alta' as const,
      materia: 'Solicitud de informe técnico',
      indicadores: {
        tieneTareas: true,
        tieneImagen: false,
        tieneAdjuntos: true,
        tieneReferencias: false,
        tieneObservaciones: false,
        tieneFirma: false,
      },
    },
  ],
  totalItems: 1,
  pagina: 1,
  totalPaginas: 1,
};

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(mockSearch).mockResolvedValue(mockResult);
});

describe('SearchDocPage', () => {
  it('renders page title', async () => {
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByText('Consulta de Documentos')).toBeInTheDocument();
    });
  });

  it('shows result count after loading', async () => {
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByText(/1 documento encontrado/)).toBeInTheDocument();
    });
  });

  it('renders FilterPanel in search mode', async () => {
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByPlaceholderText('Materia, remitente, número...')).toBeInTheDocument();
    });
  });

  it('displays loading skeleton while query is in flight', () => {
    vi.mocked(mockSearch).mockImplementationOnce(() => new Promise(() => {}));
    renderWithProviders(<SearchDocPage />);
    // DataGrid shows skeleton rows while loading
    const loadingIndicator = document.querySelector('.animate-pulse');
    expect(loadingIndicator).toBeInTheDocument();
  });

  it('shows error message when API fails', async () => {
    vi.mocked(mockSearch).mockRejectedValueOnce(new Error('Network error'));
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByText(/Error al buscar documentos/)).toBeInTheDocument();
    });
  });

  it('shows empty message when no results', async () => {
    vi.mocked(mockSearch).mockResolvedValueOnce({
      items: [],
      totalItems: 0,
      pagina: 1,
      totalPaginas: 1,
    });
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByText(/No se encontraron documentos/)).toBeInTheDocument();
    });
  });

  it('calls searchDocuments with default page params', async () => {
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(mockSearch).toHaveBeenCalledWith(
        expect.objectContaining({ pagina: 1, tamanoPagina: 25 }),
      );
    });
  });

  it('resets filters on Limpiar click', async () => {
    const user = userEvent.setup();
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Consulta de Documentos'));

    // Click "Más filtros" to expand
    const expandBtn = screen.getByText('+ Más filtros');
    await user.click(expandBtn);

    // Type in materia filter
    const materiaInput = screen.getByPlaceholderText('Asunto');
    await user.type(materiaInput, 'test');

    // Click Limpiar
    const limpiarBtn = screen.getByText('Limpiar');
    await user.click(limpiarBtn);

    // Should reset to defaults (re-triggers query)
    await waitFor(() => {
      expect(mockSearch).toHaveBeenCalledWith(
        expect.objectContaining({ pagina: 1, tamanoPagina: 25 }),
      );
    });
  });
});
