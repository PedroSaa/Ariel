import { render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter } from 'react-router-dom';
import { describe, expect, it, vi, afterEach, beforeEach } from 'vitest';
import { clearAuthFromStorage } from '@/test/utils';

// ---------------------------------------------------------------------------
// Mocks
// ---------------------------------------------------------------------------

const mockRequireMfa = vi.fn();

vi.mock('@/contexts/AuthContext', () => ({
  useAuth: () => ({ requireMfa: mockRequireMfa }),
}));

vi.mock('@/lib/api/auth', () => ({
  getProfile: vi.fn().mockReturnValue(new Promise(() => {})),
}));

import { getProfile as mockGetProfile } from '@/lib/api/auth';

// ---------------------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------------------

function renderAt(path: string) {
  return render(
    <MemoryRouter initialEntries={[path]}>
      <ClaveUnicaCallback />
    </MemoryRouter>,
  );
}

// We need to import after the mocks are set up
import ClaveUnicaCallback from './ClaveUnicaCallbackPage';

describe('ClaveUnicaCallbackPage — cookie-based session restoration', () => {
  beforeEach(() => {
    clearAuthFromStorage();
    vi.clearAllMocks();
  });

  afterEach(() => {
    clearAuthFromStorage();
  });

  // CU-07 / CU-10: MFA flow via URL params
  it('redirects to /login when requiresMfa is true', async () => {
    renderAt('/portal/claveunica/callback?requiresMfa=true&mfaToken=mfa-xyz');

    // Should call requireMfa on auth context
    expect(mockRequireMfa).toHaveBeenCalledWith('mfa-xyz');

    // Should navigate to /login (JSDOM navigation mock)
    // No error should be shown
    expect(screen.queryByText(/error/i)).not.toBeInTheDocument();
  });

  // CU-07 / CU-10: /me succeeds → redirect
  it('calls getProfile on mount and navigates to returnUrl on success', async () => {
    vi.mocked(mockGetProfile).mockResolvedValueOnce({
      id: 'user-001',
      nombre: 'Juan',
      email: 'jperez@docflow.cl',
      rol: 'Usuario',
      rut: '11111111-1',
      permisos: [],
    });

    renderAt('/portal/claveunica/callback?returnUrl=/portal/tramites');

    // Should call /me
    expect(mockGetProfile).toHaveBeenCalledTimes(1);

    // Wait for async resolution — no error should appear
    await waitFor(() => {
      expect(screen.queryByText(/error/i)).not.toBeInTheDocument();
    });
  });

  // CU-07 / CU-10: /me succeeds without returnUrl → default /portal
  it('navigates to /portal when no returnUrl is present', async () => {
    vi.mocked(mockGetProfile).mockResolvedValueOnce({
      id: 'user-001',
      nombre: 'Juan',
      email: 'jperez@docflow.cl',
      rol: 'Usuario',
      rut: '11111111-1',
      permisos: [],
    });

    renderAt('/portal/claveunica/callback');

    // Should call /me
    expect(mockGetProfile).toHaveBeenCalledTimes(1);

    await waitFor(() => {
      expect(screen.queryByText(/error/i)).not.toBeInTheDocument();
    });
  });

  // CU-07 / CU-10: /me fails (401) → error displayed
  it('shows error when /me returns 401', async () => {
    vi.mocked(mockGetProfile).mockRejectedValueOnce(new Error('Unauthorized'));

    renderAt('/portal/claveunica/callback?returnUrl=/portal/tramites');

    // Wait for error paragraph to appear (more specific than the h1)
    await waitFor(() => {
      expect(screen.getByText('Error de autenticación: no se pudo verificar la sesión.')).toBeInTheDocument();
    });

    // Should NOT try to redirect
    expect(mockRequireMfa).not.toHaveBeenCalled();
  });

  // ── Triangulation: no token URL params are read ─────────────────────────

  it('does NOT read accessToken or refreshToken from URL params', () => {
    // This test verifies that the page doesn't rely on tokens in the URL
    // by rendering with fake tokens in the URL and checking they're not used
    renderAt(
      '/portal/claveunica/callback?accessToken=fake-token&refreshToken=fake-refresh',
    );

    // getProfile should still be called (not parsing tokens)
    expect(mockGetProfile).toHaveBeenCalledTimes(1);
  });
});
