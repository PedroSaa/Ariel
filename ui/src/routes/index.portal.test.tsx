import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { render, screen } from '@testing-library/react';
import { AuthProvider } from '@/contexts/AuthContext';
import { RouterProvider } from 'react-router-dom';
import { describe, expect, it, vi } from 'vitest';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

async function renderAt(path: string) {
  window.history.pushState({}, '', path);
  vi.resetModules();
  const { router } = await import('./index');
  const queryClient = createTestQueryClient();

  return render(
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <RouterProvider router={router} />
      </AuthProvider>
    </QueryClientProvider>,
  );
}

describe('portal public routing', () => {
  it('renders the public portal shell at /portal', async () => {
    await renderAt('/portal');

    expect(await screen.findByRole('heading', { name: 'Portal Ciudadano' })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Inicio' })).toHaveAttribute('href', '/portal');
    expect(screen.getByText('Portal público para trámites y OIRS.')).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Bandeja de Entrada' })).not.toBeInTheDocument();
    expect(screen.queryByText('Cerrar sesión')).not.toBeInTheDocument();
  });

  it('renders the public access page without login', async () => {
    await renderAt('/portal/acceso');

    expect(await screen.findByRole('heading', { name: 'Entrada pública con ClaveÚnica' })).toBeInTheDocument();
    expect(screen.queryByText('Ingresando...')).not.toBeInTheDocument();
  });

  it('renders the public OIRS page without protected shell chrome', async () => {
    await renderAt('/portal/oirs');

    expect(await screen.findByRole('heading', { name: 'Canal público de atención ciudadana' })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Bandeja de Entrada' })).not.toBeInTheDocument();
    expect(screen.queryByText('Cerrar sesión')).not.toBeInTheDocument();
  });

  it('renders the public trámites page without protected shell chrome', async () => {
    await renderAt('/portal/tramites');

    expect(await screen.findByRole('heading', { name: 'Consulta pública de trámites' })).toBeInTheDocument();
    expect(screen.queryByRole('link', { name: 'Bandeja de Entrada' })).not.toBeInTheDocument();
    expect(screen.queryByText('Cerrar sesión')).not.toBeInTheDocument();
  });
});
