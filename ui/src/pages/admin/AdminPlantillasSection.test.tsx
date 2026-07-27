import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import AdminPlantillasSection from './AdminPlantillasSection';
import * as adminCatalogosApi from '../../lib/api/admin/adminCatalogosApi';
import { useHasPermission } from '../../hooks/usePermissions';

vi.mock('../../lib/api/admin/adminCatalogosApi', () => ({
  listSeForpla: vi.fn(),
  createSeForpla: vi.fn(),
  updateSeForpla: vi.fn(),
  deleteSeForpla: vi.fn(),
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
      <AdminPlantillasSection />
    </QueryClientProvider>,
  );
}

describe('AdminPlantillasSection', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    vi.mocked(useHasPermission).mockReturnValue(true);
  });

  it('renders view and download actions for each plantilla', async () => {
    vi.mocked(adminCatalogosApi.listSeForpla).mockResolvedValue([
      {
        codForm: 'FOR-001',
        usucod: 'admin',
        tipoCod: 1,
        nomForm: 'Plantilla de Prueba',
        blobForm: btoa('contenido de prueba'),
        sisForm: 'DOCFLOW',
        obsForm: null,
        extForm: 'docx',
        alto: null,
        ancho: null,
      },
    ]);

    renderWithProviders();

    expect(await screen.findByText('Plantilla de Prueba')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /^ver$/i })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /descargar/i })).toBeInTheDocument();
  });

  it('opens the PDF preview endpoint when viewing a plantilla', async () => {
    vi.mocked(adminCatalogosApi.listSeForpla).mockResolvedValue([
      {
        codForm: 'FOR-002',
        usucod: 'admin',
        tipoCod: null,
        nomForm: 'Plantilla Vista',
        blobForm: btoa('vista'),
        sisForm: 'DOCFLOW',
        obsForm: null,
        extForm: 'doc',
        alto: null,
        ancho: null,
      },
    ]);

    const openSpy = vi.spyOn(window, 'open').mockReturnValue(null);
    renderWithProviders();

    await screen.findByText('Plantilla Vista');
    screen.getByRole('button', { name: /^ver$/i }).click();

    expect(openSpy).toHaveBeenCalledWith('/api/admin/catalogos/plantillas/FOR-002/pdf', '_blank', 'noopener,noreferrer');
  });

  it('downloads a plantilla with a normalized file name', async () => {
    vi.mocked(adminCatalogosApi.listSeForpla).mockResolvedValue([
      {
        codForm: 'FOR-003',
        usucod: 'admin',
        tipoCod: null,
        nomForm: 'Plantilla Descarga',
        blobForm: btoa('descarga'),
        sisForm: 'DOCFLOW',
        obsForm: null,
        extForm: '.docx',
        alto: null,
        ancho: null,
      },
    ]);

    const createObjectUrlSpy = vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:descarga');
    const clickSpy = vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => undefined);

    renderWithProviders();

    await screen.findByText('Plantilla Descarga');
    screen.getByRole('button', { name: /descargar/i }).click();

    expect(createObjectUrlSpy).toHaveBeenCalledTimes(1);
    expect(clickSpy).toHaveBeenCalledTimes(1);
  });
});
