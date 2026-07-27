import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { RouterProvider } from 'react-router-dom';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { clearAuthFromStorage, setupAuthInStorage } from '@/test/utils';

const mockGetProfile = vi.hoisted(() => vi.fn(() => Promise.resolve(JSON.parse(localStorage.getItem('user') ?? 'null'))));
vi.mock('@/lib/api/auth', () => ({
  getProfile: mockGetProfile,
}));

const mockCatalogosApi = vi.hoisted(() => ({
  listCatalogoCategorias: vi.fn().mockResolvedValue([]),
  listCatalogoSubcategorias: vi.fn().mockResolvedValue([]),
  createCatalogoCategoria: vi.fn().mockResolvedValue({}),
  updateCatalogoCategoria: vi.fn().mockResolvedValue(undefined),
  deleteCatalogoCategoria: vi.fn().mockResolvedValue(undefined),
  createCatalogoSubcategoria: vi.fn().mockResolvedValue({}),
  updateCatalogoSubcategoria: vi.fn().mockResolvedValue(undefined),
  deleteCatalogoSubcategoria: vi.fn().mockResolvedValue(undefined),
  listSeClaseg: vi.fn().mockResolvedValue([]),
  createSeClaseg: vi.fn().mockResolvedValue({}),
  updateSeClaseg: vi.fn().mockResolvedValue(undefined),
  deleteSeClaseg: vi.fn().mockResolvedValue(undefined),
  listSeFormaEnvio: vi.fn().mockResolvedValue([]),
  createSeFormaEnvio: vi.fn().mockResolvedValue({}),
  updateSeFormaEnvio: vi.fn().mockResolvedValue(undefined),
  deleteSeFormaEnvio: vi.fn().mockResolvedValue(undefined),
  listSeTiptar: vi.fn().mockResolvedValue([]),
  createSeTiptar: vi.fn().mockResolvedValue({}),
  updateSeTiptar: vi.fn().mockResolvedValue(undefined),
  deleteSeTiptar: vi.fn().mockResolvedValue(undefined),
  listSeFordoc: vi.fn().mockResolvedValue([]),
  createSeFordoc: vi.fn().mockResolvedValue({}),
  updateSeFordoc: vi.fn().mockResolvedValue(undefined),
  deleteSeFordoc: vi.fn().mockResolvedValue(undefined),
  listSeForpla: vi.fn().mockResolvedValue([]),
  createSeForpla: vi.fn().mockResolvedValue({}),
  updateSeForpla: vi.fn().mockResolvedValue(undefined),
  deleteSeForpla: vi.fn().mockResolvedValue(undefined),
  listSeCorfor: vi.fn().mockResolvedValue([]),
  createSeCorfor: vi.fn().mockResolvedValue({}),
  updateSeCorfor: vi.fn().mockResolvedValue(undefined),
  deleteSeCorfor: vi.fn().mockResolvedValue(undefined),
}));
vi.mock('@/lib/api/admin/adminCatalogosApi', () => mockCatalogosApi);

const mockRemitentesApi = vi.hoisted(() => ({
  listSeremTipos: vi.fn().mockResolvedValue([]),
  createSeremTipo: vi.fn().mockResolvedValue({}),
  updateSeremTipo: vi.fn().mockResolvedValue(undefined),
  deleteSeremTipo: vi.fn().mockResolvedValue(undefined),
  listSerems: vi.fn().mockResolvedValue([]),
  createSerem: vi.fn().mockResolvedValue({}),
  updateSerem: vi.fn().mockResolvedValue(undefined),
  deleteSerem: vi.fn().mockResolvedValue(undefined),
}));
vi.mock('@/lib/api/admin/adminRemitentesApi', () => mockRemitentesApi);

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

async function renderAt(
  path: string,
  permisos: string[] = ['admin.catalogos.ver', 'admin.catalogos.editar'],
  mfaEnabled = true,
) {
  setupAuthInStorage({
    id: 'admin-1',
    rut: '11111111-1',
    nombre: 'Admin User',
    email: 'admin@docflow.cl',
    rol: 'Administrador',
    mfaEnabled,
    permisos,
  });

  window.history.pushState({}, '', path);
  vi.resetModules();

  const { router } = await import('./index');
  const { AuthProvider } = await import('@/contexts/AuthContext');
  const { ThemeProvider } = await import('@/contexts/ThemeContext');
  const queryClient = createTestQueryClient();

  return render(
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>
        <AuthProvider>
          <RouterProvider router={router} />
        </AuthProvider>
      </ThemeProvider>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  clearAuthFromStorage();
  vi.clearAllMocks();
});

describe('admin mantenedores smoke', () => {
  it('renders the grouped Mantenedores menu', async () => {
    await renderAt('/admin/mantenedores/categorias');

    const categoriaLink = await screen.findByRole('link', { name: 'Categorías' });
    expect(screen.getByRole('button', { name: 'Mantenedores' })).toHaveAttribute('aria-expanded', 'true');
    expect(categoriaLink).toHaveAttribute('href', '/admin/mantenedores/categorias');
    expect(screen.getByRole('link', { name: 'Remitente' })).toHaveAttribute('href', '/admin/mantenedores/remitentes');
  });

  it('can collapse and expand the Mantenedores submenu', async () => {
    await renderAt('/admin/mantenedores/categorias');

    await screen.findByRole('link', { name: 'Categorías' });
    const toggle = screen.getByRole('button', { name: 'Mantenedores' });
    fireEvent.click(toggle);
    expect(toggle).toHaveAttribute('aria-expanded', 'false');
    expect(screen.queryByRole('link', { name: 'Categorías' })).not.toBeInTheDocument();

    fireEvent.click(toggle);
    expect(toggle).toHaveAttribute('aria-expanded', 'true');
    expect(screen.getByRole('link', { name: 'Categorías' })).toBeInTheDocument();
  });

  it('redirects /admin to the first allowed mantenedor route', async () => {
    await renderAt('/admin');

    await waitFor(() => expect(window.location.pathname).toBe('/admin/mantenedores/categorias'));
  });

  it('renders the admin shell when MFA is disabled in storage', async () => {
    await renderAt('/admin', ['admin.catalogos.ver'], false);

    expect(await screen.findByRole('button', { name: 'Mantenedores' })).toBeInTheDocument();
    expect(window.location.pathname).toBe('/admin');
  });

  it('renders the categories maintainer page', async () => {
    await renderAt('/admin/mantenedores/categorias');

    expect(await screen.findByRole('heading', { name: 'Categorías', level: 2 })).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: 'Subcategorías' })).toBeInTheDocument();
  });

  it('renders the remitentes maintainer page', async () => {
    await renderAt('/admin/mantenedores/remitentes');

    expect(await screen.findByRole('heading', { name: 'Remitentes' })).toBeInTheDocument();
    expect(screen.getByText('Administración de SEREM.')).toBeInTheDocument();
  });

  it('renders the formatos de documento maintainer page', async () => {
    await renderAt('/admin/mantenedores/formatos-documento');

    expect(await screen.findByRole('heading', { name: 'Formatos de documento', level: 2 })).toBeInTheDocument();
    expect(await screen.findByText('No hay formatos de documento cargados.')).toBeInTheDocument();
  });

  it('keeps corrFecha when editing a formato de documento', async () => {
    mockCatalogosApi.listSeFordoc.mockResolvedValueOnce([
      {
        tipoCod: 10,
        tipoRec: 1,
        tipoInt: 0,
        tipoDesc: 'Formato test',
        corrN: 42,
        corrFecha: '2024-03-15T00:00:00Z',
        tipoEnv: 7,
        seFordocVistaI: 1,
        seFordocVistaE: 0,
        seFordocVistaR: 1,
        seFordocFormatoNum: 'DOC-{YYYY}',
      },
    ]);

    await renderAt('/admin/mantenedores/formatos-documento');

    await screen.findByText('Formato test');
    fireEvent.click(screen.getByRole('button', { name: /editar/i }));

    expect(await screen.findByLabelText('Fecha correlativo')).toHaveValue('2024-03-15');
  });

  it('collapses Mantenedores when navigating to another admin route', async () => {
    await renderAt('/admin/mantenedores/categorias', ['admin.catalogos.ver', 'admin.usuarios.ver']);

    const toggle = await screen.findByRole('button', { name: 'Mantenedores' });
    expect(toggle).toHaveAttribute('aria-expanded', 'true');

    fireEvent.click(screen.getByRole('link', { name: 'Usuarios' }));

    await waitFor(() => expect(toggle).toHaveAttribute('aria-expanded', 'false'));
    expect(screen.queryByRole('link', { name: 'Categorías' })).not.toBeInTheDocument();
  });

  it('renders the plantillas maintainer page with file upload copy', async () => {
    await renderAt('/admin/mantenedores/plantillas');

    expect(await screen.findByRole('heading', { name: 'Plantillas', level: 2 })).toBeInTheDocument();
    expect(screen.getByText(/archivo word/i)).toBeInTheDocument();
  });
});
