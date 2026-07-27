import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import VersionHistoryPanel from '../molecules/VersionHistoryPanel';

// ─── Mock the API module ─────────────────────────────────────────────────────

vi.mock('../../lib/api/documento-online', () => ({
  getDocumentoOnlineVersions: vi.fn(),
  restoreVersion: vi.fn(),
}));

import {
  getDocumentoOnlineVersions as mockGetVersions,
  restoreVersion as mockRestore,
} from '../../lib/api/documento-online';

// ─── Test helpers ────────────────────────────────────────────────────────────

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderPanel(documentoId: string) {
  const queryClient = createTestQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>
      <VersionHistoryPanel documentoId={documentoId} />
    </QueryClientProvider>,
  );
}

const mockVersions = [
  {
    id: 'v-3',
    versionNumero: 3,
    tamanoBytes: 51200,
    creadoPor: 'user-1',
    nombreCreador: 'Juan Pérez',
    fechaCreacion: '2024-03-16T14:00:00Z',
  },
  {
    id: 'v-2',
    versionNumero: 2,
    tamanoBytes: 48000,
    creadoPor: 'user-1',
    nombreCreador: 'Juan Pérez',
    fechaCreacion: '2024-03-15T16:30:00Z',
  },
  {
    id: 'v-1',
    versionNumero: 1,
    tamanoBytes: 45000,
    creadoPor: null,
    nombreCreador: null,
    fechaCreacion: '2024-03-15T10:00:00Z',
  },
];

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(mockGetVersions).mockResolvedValue(mockVersions);
  vi.mocked(mockRestore).mockResolvedValue({
    success: true,
    newVersion: 4,
    message: 'Versión restaurada correctamente.',
  });
});

describe('VersionHistoryPanel', () => {
  it('renders loading spinner initially', () => {
    vi.mocked(mockGetVersions).mockImplementationOnce(() => new Promise(() => {}));
    renderPanel('doc-1');
    expect(screen.getByText(/Cargando versiones/i)).toBeInTheDocument();
  });

  it('renders version list with correct columns', async () => {
    renderPanel('doc-1');

    await waitFor(() => {
      // Use getAllByText since "v3" appears both in header and table
      const versionBadges = screen.getAllByText('v3');
      expect(versionBadges.length).toBeGreaterThanOrEqual(1);
    });

    expect(screen.getAllByText('v2')).toHaveLength(1);
    expect(screen.getAllByText('v1')).toHaveLength(1);
    // Juan Pérez appears in v3 and v2 rows — at least 2 occurrences
    expect(screen.getAllByText('Juan Pérez').length).toBeGreaterThanOrEqual(2);
    expect(screen.getByText('Sistema')).toBeInTheDocument(); // null creadoPor
  });

  it('shows current version info header', async () => {
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getByText(/3 versiones/)).toBeInTheDocument();
      // "v3" appears in header (as <strong>) and as badge in table
      const v3Elements = screen.getAllByText('v3');
      expect(v3Elements.length).toBeGreaterThanOrEqual(2); // header + table badge
    });
  });

  it('renders empty state when no versions', async () => {
    vi.mocked(mockGetVersions).mockResolvedValue([]);
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getByText(/Sin versiones registradas/)).toBeInTheDocument();
    });
  });

  it('shows error state on API failure', async () => {
    vi.mocked(mockGetVersions).mockRejectedValueOnce(new Error('Network Error'));
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getByText(/Error al cargar las versiones/)).toBeInTheDocument();
    });
  });

  it('shows restore button for each version', async () => {
    renderPanel('doc-1');

    await waitFor(() => {
      const buttons = screen.getAllByText('Restaurar');
      expect(buttons).toHaveLength(3);
    });
  });

  it('shows confirmation dialog on restore click', async () => {
    const user = userEvent.setup();
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getAllByText('Restaurar')).toHaveLength(3);
    });

    const firstRestore = screen.getAllByText('Restaurar')[0];
    await user.click(firstRestore);

    await waitFor(() => {
      expect(screen.getByText(/Confirmar restauración/)).toBeInTheDocument();
      expect(screen.getByText(/Restaurar v3/)).toBeInTheDocument();
    });
  });

  it('triggers restore on confirmation', async () => {
    const user = userEvent.setup();
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getAllByText('Restaurar')).toHaveLength(3);
    });

    // Click restore for v2 (second button)
    const restoreButtons = screen.getAllByText('Restaurar');
    await user.click(restoreButtons[1]);

    // Confirm
    const confirmButton = await screen.findByText(/Restaurar v2/);
    await user.click(confirmButton);

    await waitFor(() => {
      expect(mockRestore).toHaveBeenCalledWith('doc-1', 2);
    });
  });

  it('cancels restore when cancel is clicked', async () => {
    const user = userEvent.setup();
    renderPanel('doc-1');

    await waitFor(() => {
      expect(screen.getAllByText('Restaurar')).toHaveLength(3);
    });

    const firstRestore = screen.getAllByText('Restaurar')[0];
    await user.click(firstRestore);

    const cancelButton = await screen.findByText('Cancelar');
    await user.click(cancelButton);

    await waitFor(() => {
      expect(screen.queryByText(/Confirmar restauración/)).not.toBeInTheDocument();
      expect(mockRestore).not.toHaveBeenCalled();
    });
  });
});
