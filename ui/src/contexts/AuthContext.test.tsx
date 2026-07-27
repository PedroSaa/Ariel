import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { clearAuthFromStorage, setupAuthInStorage, mockUser } from '@/test/utils';
import { AuthProvider, useAuth } from './AuthContext';

// Mock the API module so AuthContext's /me call can be controlled
vi.mock('@/lib/api/auth', () => ({
  getProfile: vi.fn().mockReturnValue(new Promise(() => {})), // default: pending promise (never resolves)
}));

import { getProfile as mockGetProfile } from '@/lib/api/auth';

// Helper component to expose AuthContext state
function TestComponent() {
  const { state, login, logout, setUser } = useAuth();
  return (
    <div>
      <span data-testid="isAuthenticated">{String(state.isAuthenticated)}</span>
      <span data-testid="isLoading">{String(state.isLoading)}</span>
      <span data-testid="authState">{state.authState ?? 'null'}</span>
      <span data-testid="setupToken">{state.setupToken ?? 'null'}</span>
      <span data-testid="canLogout">{String(state.canLogout)}</span>
      <span data-testid="user">{state.user ? state.user.nombre : 'null'}</span>
      <span data-testid="userEmail">{state.user ? state.user.email : 'null'}</span>
      <span data-testid="userPermissions">
        {state.user ? JSON.stringify(state.user.permissions ?? []) : 'null'}
      </span>

      <button
        data-testid="btn-login"
        onClick={() => login(mockUser)}
      >
        Iniciar Sesión
      </button>
      <button
        data-testid="btn-login-setup"
        onClick={() => login({
          ...mockUser,
          authState: 'mfa_setup_required',
          setupToken: 'setup-token-abc',
          canLogout: true,
        })}
      >
        Iniciar Sesión MFA Setup
      </button>
      <button data-testid="btn-logout" onClick={() => logout()}>
        Cerrar Sesión
      </button>
      <button
        data-testid="btn-set-user"
        onClick={() => setUser({ ...mockUser, nombre: 'Nombre Actualizado' })}
      >
        Actualizar Usuario
      </button>
    </div>
  );
}

function renderTestComponent() {
  return render(
    <AuthProvider>
      <TestComponent />
    </AuthProvider>,
  );
}

describe('AuthContext — cookie-aware session restoration', () => {
  beforeEach(() => {
    clearAuthFromStorage();
    vi.clearAllMocks();
  });

  afterEach(() => {
    clearAuthFromStorage();
  });

  // ── Initial state without stored user ───────────────────────────────────

  it('starts unauthenticated when no user is in localStorage', () => {
    renderTestComponent();

    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('false');
    expect(screen.getByTestId('isLoading')).toHaveTextContent('false');
    expect(screen.getByTestId('user')).toHaveTextContent('null');

    // Should not call /me when there's no stored user
    expect(mockGetProfile).not.toHaveBeenCalled();
  });

  // ── Initial state with stored user ──────────────────────────────────────

  it('reads user from localStorage on init and shows loading state', () => {
    setupAuthInStorage(mockUser);

    renderTestComponent();

    // From localStorage: user exists, so isAuthenticated=true initially
    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    expect(screen.getByTestId('user')).toHaveTextContent('Juan Pérez');

    // Should have called /me to verify the session
    expect(mockGetProfile).toHaveBeenCalledTimes(1);
  });

  it('restores a mandatory MFA setup session without calling /me', () => {
    setupAuthInStorage({
      ...mockUser,
      authState: 'mfa_setup_required',
      setupToken: 'setup-token-123',
      canLogout: true,
    });

    renderTestComponent();

    expect(screen.getByTestId('authState')).toHaveTextContent('mfa_setup_required');
    expect(screen.getByTestId('setupToken')).toHaveTextContent('setup-token-123');
    expect(screen.getByTestId('canLogout')).toHaveTextContent('true');
    expect(mockGetProfile).not.toHaveBeenCalled();
  });

  it('prefers canonical permissions from localStorage during session restore', () => {
    setupAuthInStorage({
      ...mockUser,
      permissions: ['admin.usuarios.ver'],
    });

    renderTestComponent();

    expect(screen.getByTestId('userPermissions')).toHaveTextContent('["admin.usuarios.ver"]');
  });

  // ── /me succeeds ────────────────────────────────────────────────────────

  it('sets user and stops loading when /me succeeds', async () => {
    setupAuthInStorage(mockUser);
    vi.mocked(mockGetProfile).mockResolvedValue({
      ...mockUser,
      permissions: ['bandeja.ver', 'documentos.crear'],
    });

    renderTestComponent();

    // Wait for /me to resolve
    await waitFor(() => {
      expect(screen.getByTestId('isLoading')).toHaveTextContent('false');
    });

    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    expect(screen.getByTestId('user')).toHaveTextContent('Juan Pérez');
    expect(screen.getByTestId('userPermissions')).toHaveTextContent('["bandeja.ver","documentos.crear"]');
  });

  // ── /me fails (401) ─────────────────────────────────────────────────────

  it('clears session when /me returns 401', async () => {
    setupAuthInStorage(mockUser);
    vi.mocked(mockGetProfile).mockRejectedValue(new Error('Unauthorized'));

    renderTestComponent();

    // Wait for /me to fail
    await waitFor(() => {
      expect(screen.getByTestId('isLoading')).toHaveTextContent('false');
    });

    // Should have cleared everything
    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('false');
    expect(screen.getByTestId('user')).toHaveTextContent('null');

    // localStorage should be cleared
    expect(localStorage.getItem('user')).toBeNull();
  });

  // ── LOGIN stores user (no tokens) ───────────────────────────────────────

  it('stores user on login without storing tokens', async () => {
    const user = userEvent.setup();
    renderTestComponent();

    await user.click(screen.getByTestId('btn-login'));

    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    expect(screen.getByTestId('user')).toHaveTextContent('Juan Pérez');

    // user should be in localStorage
    expect(localStorage.getItem('user')).toContain('Juan Pérez');
    expect(JSON.parse(localStorage.getItem('user')!).permisos).toBeUndefined();
  });

  it('stores auth state, setup token and logout flag on login', async () => {
    const user = userEvent.setup();
    renderTestComponent();

    await user.click(screen.getByTestId('btn-login-setup'));

    expect(screen.getByTestId('authState')).toHaveTextContent('mfa_setup_required');
    expect(screen.getByTestId('setupToken')).toHaveTextContent('setup-token-abc');
    expect(screen.getByTestId('canLogout')).toHaveTextContent('true');

    const stored = JSON.parse(localStorage.getItem('user')!);
    expect(stored.authState).toBe('mfa_setup_required');
    expect(stored.setupToken).toBe('setup-token-abc');
    expect(stored.canLogout).toBe(true);
  });

  // ── LOGOUT clears everything ────────────────────────────────────────────

  it('clears user on logout', async () => {
    const user = userEvent.setup();
    setupAuthInStorage(mockUser);
    vi.mocked(mockGetProfile).mockResolvedValue(mockUser);
    renderTestComponent();

    // Wait for /me to resolve and login to complete
    await waitFor(() => {
      expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    });

    await user.click(screen.getByTestId('btn-logout'));

    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('false');
    expect(screen.getByTestId('user')).toHaveTextContent('null');

    // localStorage should be cleared
    expect(localStorage.getItem('user')).toBeNull();
  });

  it('does not clear refreshToken storage on logout because auth is cookie-based', async () => {
    const user = userEvent.setup();
    setupAuthInStorage(mockUser);
    vi.mocked(mockGetProfile).mockResolvedValue(mockUser);
    const removeSpy = vi.spyOn(Storage.prototype, 'removeItem');

    renderTestComponent();

    await waitFor(() => {
      expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    });

    await user.click(screen.getByTestId('btn-logout'));

    expect(removeSpy).not.toHaveBeenCalledWith('refreshToken');
  });

  // ── useAuth throws outside Provider ─────────────────────────────────────

  it('useAuth throws when used outside AuthProvider', () => {
    const consoleSpy = vi.spyOn(console, 'error').mockImplementation(() => {});

    expect(() => render(<TestComponent />)).toThrow(
      'useAuth must be used within AuthProvider',
    );

    consoleSpy.mockRestore();
  });

  // ── Triangulation: SET_USER ─────────────────────────────────────────────

  it('SET_USER updates user in state and localStorage after login', async () => {
    const user = userEvent.setup();
    setupAuthInStorage(mockUser);
    vi.mocked(mockGetProfile).mockResolvedValue(mockUser);
    renderTestComponent();

    await waitFor(() => {
      expect(screen.getByTestId('isLoading')).toHaveTextContent('false');
    });

    await user.click(screen.getByTestId('btn-set-user'));

    expect(screen.getByTestId('user')).toHaveTextContent('Nombre Actualizado');

    // localStorage user is updated
    const stored = JSON.parse(localStorage.getItem('user')!);
    expect(stored.nombre).toBe('Nombre Actualizado');
  });

  // ── Triangulation: repeated login/logout cycles ─────────────────────────

  it('survives multiple login/logout cycles', async () => {
    const user = userEvent.setup();
    renderTestComponent();

    // Cycle 1: login then logout
    await user.click(screen.getByTestId('btn-login'));
    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');

    await user.click(screen.getByTestId('btn-logout'));
    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('false');
    expect(screen.getByTestId('user')).toHaveTextContent('null');

    // Cycle 2: login again
    await user.click(screen.getByTestId('btn-login'));
    expect(screen.getByTestId('isAuthenticated')).toHaveTextContent('true');
    expect(screen.getByTestId('user')).toHaveTextContent('Juan Pérez');
  });

  // ── Triangulation: no /me when no stored user ───────────────────────────

  it('does not call /me on mount when user is not stored', () => {
    // Ensure no localStorage data
    clearAuthFromStorage();
    expect(localStorage.getItem('user')).toBeNull();

    renderTestComponent();
    expect(mockGetProfile).not.toHaveBeenCalled();
  });
});
