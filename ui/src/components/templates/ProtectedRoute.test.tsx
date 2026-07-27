import { render, screen } from '@testing-library/react';
import { MemoryRouter, Routes, Route } from 'react-router-dom';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AuthProvider } from '@/contexts/AuthContext';
import ProtectedRoute from './ProtectedRoute';
import { PERMISSIONS } from '@/lib/generated/permissionCatalog';
import { setupAuthInStorage, clearAuthFromStorage, mockUser, mockAdminUser, mockRrhhUser, mockJefaturaUser } from '@/test/utils';
import type { User } from '@/types/auth';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithRoute(initialEntries: string[], allowedRoles?: string[]) {
  const queryClient = createTestQueryClient();

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={initialEntries}>
        <AuthProvider>
          <Routes>
            <Route path="/login" element={<div>Login Page</div>} />
            <Route path="/perfil" element={<div>Profile Page</div>} />
            <Route element={<ProtectedRoute allowedRoles={allowedRoles} />}>
              <Route path="/dashboard" element={<div>Dashboard Content</div>} />
            </Route>
            <Route path="/" element={<div>Home Redirect</div>} />
          </Routes>
        </AuthProvider>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

beforeEach(() => {
  clearAuthFromStorage();
});

describe('ProtectedRoute', () => {
  it('redirects to /login when user is not authenticated', async () => {
    renderWithRoute(['/dashboard']);

    expect(await screen.findByText('Login Page')).toBeInTheDocument();
  });

  it('renders children when user is authenticated without role restrictions', async () => {
    setupAuthInStorage(mockUser);

    renderWithRoute(['/dashboard']);

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('renders children when RRHH role is in allowedRoles', async () => {
    setupAuthInStorage(mockRrhhUser);

    renderWithRoute(['/dashboard'], ['RRHH', 'Jefatura']);

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('renders children when Jefatura role is in allowedRoles', async () => {
    setupAuthInStorage(mockJefaturaUser);

    renderWithRoute(['/dashboard'], ['RRHH', 'Jefatura']);

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('redirects to / when user role is not in allowedRoles', async () => {
    setupAuthInStorage(mockUser); // 'Usuario' role

    renderWithRoute(['/dashboard'], ['RRHH', 'Jefatura']);

    expect(await screen.findByText('Home Redirect')).toBeInTheDocument();
  });

  it('allows access when no allowedRoles are specified', async () => {
    setupAuthInStorage(mockUser);

    renderWithRoute(['/dashboard']);

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });
});

// ─── requiredPermissions tests ────────────────────────────────────────────────

function createUserWithPermissions(permissions: string[]): User {
  return { ...mockUser, permissions };
}

function buildTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithRequiredPermissions(
  initialEntries: string[],
  requiredPermissions: string[] | undefined,
  user: User,
) {
  const queryClient = buildTestQueryClient();
  setupAuthInStorage(user);

  return render(
    <QueryClientProvider client={queryClient}>
      <MemoryRouter initialEntries={initialEntries}>
        <AuthProvider>
          <Routes>
            <Route path="/login" element={<div>Login Page</div>} />
            <Route path="/perfil" element={<div>Profile Page</div>} />
            <Route
              element={
                <ProtectedRoute requiredPermissions={requiredPermissions} />
              }
            >
              <Route path="/dashboard" element={<div>Dashboard Content</div>} />
            </Route>
            <Route path="/" element={<div>Home Redirect</div>} />
          </Routes>
        </AuthProvider>
      </MemoryRouter>
    </QueryClientProvider>,
  );
}

describe('ProtectedRoute — requiredPermissions', () => {
  beforeEach(() => {
    clearAuthFromStorage();
  });

  it('renders children when user has all required permissions', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER, PERMISSIONS.BANDEJA_VER],
      createUserWithPermissions([PERMISSIONS.ADMIN_USUARIOS_VER, PERMISSIONS.BANDEJA_VER, PERMISSIONS.DOCUMENTOS_CREAR]),
    );

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('renders children when no requiredPermissions specified', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      undefined,
      createUserWithPermissions([]),
    );

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('redirects when user lacks a required permission', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER],
      createUserWithPermissions([PERMISSIONS.BANDEJA_VER]),
    );

    expect(await screen.findByText('Home Redirect')).toBeInTheDocument();
  });

  it('allows admin users without MFA when setup is not mandatory', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER],
      { ...mockAdminUser, permissions: [PERMISSIONS.ADMIN_USUARIOS_VER], mfaEnabled: false },
    );

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('allows admin users with MFA to access admin permissions', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER],
      { ...mockAdminUser, permissions: [PERMISSIONS.ADMIN_USUARIOS_VER], mfaEnabled: true },
    );

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });

  it('redirects users in mandatory MFA setup mode to /perfil', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER],
      {
        ...mockAdminUser,
        permissions: [PERMISSIONS.ADMIN_USUARIOS_VER],
        authState: 'mfa_setup_required',
        setupToken: 'setup-token-xyz',
        canLogout: true,
      },
    );

    expect(await screen.findByText('Profile Page')).toBeInTheDocument();
  });

  it('renders children when canonical permissions are present without legacy permisos', async () => {
    renderWithRequiredPermissions(
      ['/dashboard'],
      [PERMISSIONS.ADMIN_USUARIOS_VER],
      { ...mockUser, permissions: [PERMISSIONS.ADMIN_USUARIOS_VER] },
    );

    expect(await screen.findByText('Dashboard Content')).toBeInTheDocument();
  });
});
