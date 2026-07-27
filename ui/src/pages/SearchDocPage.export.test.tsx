import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { BrowserRouter } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import SearchDocPage from './SearchDocPage';

// Mock both the search API and the export API
vi.mock('../lib/api/documentos', () => ({
  searchDocumentos: vi.fn(),
  exportDocumentos: vi.fn(),
  downloadFile: vi.fn(),
}));

import {
  searchDocumentos as mockSearch,
  exportDocumentos as mockExport,
  downloadFile as mockDownload,
} from '../lib/api/documentos';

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
      <BrowserRouter>{ui}</BrowserRouter>
    </QueryClientProvider>,
  );
}

const mockSearchResult = {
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
  vi.mocked(mockSearch).mockResolvedValue(mockSearchResult);
  vi.mocked(mockExport).mockResolvedValue(new Blob(['test'], { type: 'application/pdf' }));
});

describe('SearchDocPage Export', () => {
  it('renders export button', async () => {
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => {
      expect(screen.getByText('Exportar')).toBeInTheDocument();
    });
  });

  it('opens dropdown with Excel and PDF options on click', async () => {
    const user = userEvent.setup();
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));

    expect(screen.getByText('Excel (.xlsx)')).toBeInTheDocument();
    expect(screen.getByText('PDF')).toBeInTheDocument();
  });

  it('calls exportDocumentos with format=xlsx when Excel option is clicked', async () => {
    const user = userEvent.setup();
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('Excel (.xlsx)'));

    await waitFor(() => {
      expect(mockExport).toHaveBeenCalledWith('xlsx', expect.any(Object));
    });
  });

  it('calls exportDocumentos with format=pdf when PDF option is clicked', async () => {
    const user = userEvent.setup();
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));

    await waitFor(() => {
      expect(mockExport).toHaveBeenCalledWith('pdf', expect.any(Object));
    });
  });

  it('shows loading state (Exportando...) during export', async () => {
    const user = userEvent.setup();
    // Make the export hang so we can observe the loading state
    vi.mocked(mockExport).mockImplementationOnce(
      () => new Promise(() => {}), // never resolves
    );

    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));

    await waitFor(() => {
      expect(screen.getByText('Exportando...')).toBeInTheDocument();
    });
  });

  it('shows success message after export completes', async () => {
    const user = userEvent.setup();
    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));

    await waitFor(() => {
      expect(screen.getByText(/Descarga iniciada/)).toBeInTheDocument();
    });
  });

  it('calls downloadFile with correct filename on export success', async () => {
    const user = userEvent.setup();
    const testBlob = new Blob(['test-xlsx'], { type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet' });
    vi.mocked(mockExport).mockResolvedValueOnce(testBlob);

    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('Excel (.xlsx)'));

    await waitFor(() => {
      expect(mockDownload).toHaveBeenCalledWith(
        testBlob,
        expect.stringMatching(/^documentos_.*\.xlsx$/),
      );
    });
  });

  it('shows error message when export fails with retry button', async () => {
    const user = userEvent.setup();
    vi.mocked(mockExport).mockRejectedValueOnce(new Error('Network error'));

    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));

    await waitFor(() => {
      expect(screen.getByText(/Error al exportar/)).toBeInTheDocument();
      expect(screen.getByText('Reintentar')).toBeInTheDocument();
    });
  });

  it('clears error state on retry click', async () => {
    const user = userEvent.setup();
    vi.mocked(mockExport).mockRejectedValueOnce(new Error('Network error'));

    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));
    await waitFor(() => screen.getByText('Reintentar'));

    await user.click(screen.getByText('Reintentar'));
    await waitFor(() => {
      expect(screen.queryByText('Reintentar')).not.toBeInTheDocument();
    });
  });

  it('export button is disabled during export', async () => {
    const user = userEvent.setup();
    vi.mocked(mockExport).mockImplementationOnce(
      () => new Promise(() => {}),
    );

    renderWithProviders(<SearchDocPage />);
    await waitFor(() => screen.getByText('Exportar'));

    await user.click(screen.getByText('Exportar'));
    await user.click(screen.getByText('PDF'));

    await waitFor(() => {
      const button = screen.getByRole('button', { name: /exportando/i });
      expect(button).toBeDisabled();
    });
  });
});
