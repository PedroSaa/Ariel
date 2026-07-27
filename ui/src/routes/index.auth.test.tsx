import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { RouterProvider } from 'react-router-dom';
import { describe, expect, it, vi, beforeEach } from 'vitest';
import { clearAuthFromStorage, mockAdminUser, mockUser, setupAuthInStorage } from '@/test/utils';

// Mock getProfile so AuthProvider's /me call doesn't fail in test environment
const mockGetProfile = vi.hoisted(() => vi.fn().mockReturnValue(new Promise(() => {})));
vi.mock('@/lib/api/auth', () => ({
  getProfile: mockGetProfile,
}));

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

async function renderAt(path: string, user = mockUser) {
  setupAuthInStorage(user);
  window.history.pushState({}, '', path);
  vi.resetModules();
  const { router } = await import('./index');
  const { AuthProvider: AuthProv } = await import('@/contexts/AuthContext');
  const { ThemeProvider } = await import('@/contexts/ThemeContext');
  const queryClient = createTestQueryClient();

  return render(
    <QueryClientProvider client={queryClient}>
      <ThemeProvider>
        <AuthProv>
          <RouterProvider router={router} />
        </AuthProv>
      </ThemeProvider>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  clearAuthFromStorage();
});

describe('authenticated routing — profile', () => {
  it('renders the canonical profile page at /perfil', async () => {
    await renderAt('/perfil');

    // ProfilePage renders "Mi Perfil" heading
    expect(await screen.findByRole('heading', { name: 'Mi Perfil' })).toBeInTheDocument();
    // It should show user info — the mock user's name
    expect(screen.getByText('Información del Usuario')).toBeInTheDocument();
    // Sidebar nav link + page heading both show "Mi Perfil" — at least one must exist
    expect(screen.getAllByText('Mi Perfil').length).toBeGreaterThanOrEqual(1);
  });

  it('shows Mi Perfil in the main sidebar', async () => {
    await renderAt('/inbox');

    expect(await screen.findByRole('link', { name: 'Mi Perfil' })).toBeInTheDocument();
  });

  it('does NOT render duplicate PerfilPage content at /perfil', async () => {
    await renderAt('/perfil');

    // ProfilePage uses FormField with RHF; PerfilPage used raw Input without RHF.
    // ProfilePage has "Cambiar Contraseña" section heading (and a button with same text)
    expect(await screen.findByRole('heading', { name: /cambiar contraseña/i })).toBeInTheDocument();

    // PerfilPage used "Información General" — this should NOT be present if PerfilPage is deleted
    expect(screen.queryByText('Información General')).not.toBeInTheDocument();
  });

  it('private pages redirect unauthenticated users to /login', async () => {
    clearAuthFromStorage();
    window.history.pushState({}, '', '/perfil');
    vi.resetModules();
    const { router } = await import('./index');
    const { AuthProvider: AuthProv } = await import('@/contexts/AuthContext');
    const { ThemeProvider } = await import('@/contexts/ThemeContext');
    const queryClient = createTestQueryClient();

    render(
      <QueryClientProvider client={queryClient}>
        <ThemeProvider>
          <AuthProv>
            <RouterProvider router={router} />
          </AuthProv>
        </ThemeProvider>
      </QueryClientProvider>,
    );

    // Unauthenticated users hitting /perfil should be redirected to /login
    expect(await screen.findByRole('heading', { name: 'DocFlow Infinity' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /ingresar/i })).toBeInTheDocument();
  });

  it('perfil route is reachable for authenticated admin user', async () => {
    await renderAt('/perfil', mockAdminUser);

    expect(await screen.findByRole('heading', { name: 'Mi Perfil' })).toBeInTheDocument();
    // Admin user's name should be shown (at least once — sidebar may also show it)
    expect(screen.getAllByText('Admin User').length).toBeGreaterThanOrEqual(1);
  });

  it('admin index redirect uses canonical permissions for the first allowed admin route', async () => {
    mockGetProfile.mockResolvedValue({
      ...mockUser,
      rol: 'Administrador',
      mfaEnabled: true,
      permissions: ['admin.usuarios.ver'],
      permisos: [],
    });

    await renderAt('/admin', {
      ...mockUser,
      rol: 'Administrador',
      permissions: ['admin.usuarios.ver'],
      mfaEnabled: true,
      permisos: [],
    });

    expect(await screen.findByRole('heading', { name: 'Usuarios del Sistema' })).toBeInTheDocument();
  });
});
