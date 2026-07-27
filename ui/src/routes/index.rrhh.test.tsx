import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { RouterProvider } from 'react-router-dom';
import { describe, expect, it, vi, beforeEach } from 'vitest';
import { clearAuthFromStorage, mockJefaturaUser, mockRrhhUser, setupAuthInStorage } from '@/test/utils';

// Mock getProfile so AuthProvider's /me call doesn't fail in test environment.
// The test populates localStorage via setupAuthInStorage(); AuthContext derives
// initial state from there and the pending promise keeps it stable.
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

async function renderAt(path: string, user = mockRrhhUser) {
  setupAuthInStorage(user);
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
});

describe('RRHH routing', () => {
  it('renders the RRHH shell and dashboard frame for RRHH users', async () => {
    await renderAt('/rrhh', mockRrhhUser);

    expect(await screen.findByRole('heading', { name: 'RRHH' })).toBeInTheDocument();
    expect(await screen.findByRole('link', { name: 'Permisos' })).toHaveAttribute('href', '/rrhh/permisos');
    expect(await screen.findByRole('link', { name: 'Ausencias' })).toHaveAttribute('href', '/rrhh/ausencias');
    // Lazy-loaded RRHHPage content; use findByText to wait for React.lazy to resolve
    expect(await screen.findByText('No hay registros RRHH todavía. La lógica de permisos, ausencias y liquidaciones entra en la siguiente cadena.')).toBeInTheDocument();
  });

  it('renders the RRHH shell for Jefatura users too', async () => {
    await renderAt('/rrhh', mockJefaturaUser);

    expect(await screen.findByRole('heading', { name: 'RRHH' })).toBeInTheDocument();
    expect(await screen.findByRole('link', { name: 'Liquidaciones' })).toHaveAttribute('href', '/rrhh/liquidaciones');
  });
});
