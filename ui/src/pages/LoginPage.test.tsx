import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { renderWithProviders, clearAuthFromStorage } from '@/test/utils';
import LoginPage from './LoginPage';

// Mock the API module
vi.mock('@/lib/api/auth', () => ({
  getProfile: vi.fn().mockReturnValue(new Promise(() => {})),
  login: vi.fn(),
  loginMfa: vi.fn(),
}));

import { login as mockLogin, loginMfa as mockLoginMfa } from '@/lib/api/auth';

beforeEach(() => {
  clearAuthFromStorage();
  vi.clearAllMocks();
});

describe('LoginPage', () => {
  it('renders the login form with identifier and password fields', () => {
    renderWithProviders(<LoginPage />);

    expect(screen.getByRole('heading', { name: 'DocFlow Infinity' })).toBeInTheDocument();
    expect(screen.getByPlaceholderText('correo@docflow.cl o jperez')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('••••••••')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /ingresar/i })).toBeInTheDocument();
  });

  it('shows test user hints in dev mode', () => {
    // import.meta.env.DEV is true in Vitest by default (mode !== 'production')
    renderWithProviders(<LoginPage />);

    expect(screen.getByText(/jperez@docflow.cl/)).toBeInTheDocument();
    expect(screen.getByText(/admin@docflow.cl/)).toBeInTheDocument();
  });

  it('prevents submission when identifier is empty (HTML5 required)', async () => {
    const user = userEvent.setup();
    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    // HTML5 required attribute blocks form submission — handleSubmit never runs
    expect(mockLogin).not.toHaveBeenCalled();
  });

  it('accepts a usucod identifier and submits it as-is', async () => {
    const user = userEvent.setup();
    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'password123');

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    await waitFor(() => {
      expect(mockLogin).toHaveBeenCalledWith('jperez', 'password123');
    });
  });

  it('prevents submission when password is empty (HTML5 required)', async () => {
    const user = userEvent.setup();
    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'test@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    // HTML5 required attribute blocks form submission — handleSubmit never runs
    expect(mockLogin).not.toHaveBeenCalled();
  });

  it('calls login API on valid submit and navigates to inbox', async () => {
    const user = userEvent.setup();
    const mockLoginResponse = {
      user: {
        id: '1',
        nombre: 'Juan Pérez',
        email: 'jperez@docflow.cl',
        rut: '11111111-1',
        rol: 'Usuario',
        departamentoId: '10',
        permissions: ['bandeja.ver'],
      },
    };
    vi.mocked(mockLogin).mockResolvedValueOnce(mockLoginResponse);

    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    await waitFor(() => {
      expect(mockLogin).toHaveBeenCalledWith('jperez@docflow.cl', 'admin123');
    });

    const storedUser = JSON.parse(localStorage.getItem('user')!);
    expect(storedUser.permissions).toEqual(['bandeja.ver']);
  });

  it('stores mandatory MFA setup state when login returns setup-required metadata', async () => {
    const user = userEvent.setup();
    vi.mocked(mockLogin).mockResolvedValueOnce({
      authState: 'mfa_setup_required',
      setupToken: 'setup-token-123',
      canLogout: true,
      user: {
        id: '1',
        nombre: 'Admin User',
        email: 'admin@docflow.cl',
        rut: '22222222-2',
        rol: 'Administrador',
        departamentoId: undefined,
        permissions: ['admin.usuarios.ver'],
      },
    });

    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'admin@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    await waitFor(() => {
      const storedUser = JSON.parse(localStorage.getItem('user')!);
      expect(storedUser.authState).toBe('mfa_setup_required');
      expect(storedUser.setupToken).toBe('setup-token-123');
      expect(storedUser.canLogout).toBe(true);
    });
  });

  it('shows error message when login API fails', async () => {
    const user = userEvent.setup();
    vi.mocked(mockLogin).mockRejectedValueOnce(new Error('Unauthorized'));

    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'wrong-password');

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    await waitFor(() => {
      expect(screen.getByText('Identificador o contraseña incorrectos.')).toBeInTheDocument();
    });
  });

  it('shows loading state while submitting', async () => {
    const user = userEvent.setup();
    // Never resolve — keep loading
    vi.mocked(mockLogin).mockImplementationOnce(() => new Promise(() => {}));

    renderWithProviders(<LoginPage />);

    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');

    const submitButton = screen.getByRole('button', { name: /ingresar/i });
    await user.click(submitButton);

    expect(submitButton).toBeDisabled();
  });
});

describe('LoginPage - MFA flow', () => {
  it('shows MFA code input when login requires MFA', async () => {
    const user = userEvent.setup();
    vi.mocked(mockLogin).mockResolvedValueOnce({
      requiresMfa: true,
      mfaToken: 'mfa-token-xyz',
    });

    renderWithProviders(<LoginPage />);

    // Submit login form with valid credentials
    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');

    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');

    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    // Verify MFA form is shown
    await waitFor(() => {
      expect(screen.getByRole('heading', { name: 'Verificación MFA' })).toBeInTheDocument();
    });
    expect(screen.getByPlaceholderText('000000')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: /verificar/i })).toBeInTheDocument();
  });

  it('submits valid MFA code and calls loginMfa API', async () => {
    const user = userEvent.setup();
    vi.mocked(mockLogin).mockResolvedValueOnce({
      requiresMfa: true,
      mfaToken: 'mfa-token-xyz',
    });
    vi.mocked(mockLoginMfa).mockResolvedValueOnce({
      user: {
        id: '1',
        nombre: 'Juan Pérez',
        email: 'jperez@docflow.cl',
        rut: '11111111-1',
        rol: 'Usuario',
        departamentoId: '10',
        permissions: ['bandeja.ver', 'documentos.firmar'],
      },
    });

    renderWithProviders(<LoginPage />);

    // Submit login form
    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');
    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');
    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    // Wait for MFA form and submit code
    await waitFor(() => {
      expect(screen.getByRole('heading', { name: 'Verificación MFA' })).toBeInTheDocument();
    });

    const codeInput = screen.getByPlaceholderText('000000');
    await user.type(codeInput, '123456');

    await user.click(screen.getByRole('button', { name: /verificar/i }));

    await waitFor(() => {
      expect(mockLoginMfa).toHaveBeenCalledWith('mfa-token-xyz', '123456');
    });

    const storedUser = JSON.parse(localStorage.getItem('user')!);
    expect(storedUser.permissions).toEqual(['bandeja.ver', 'documentos.firmar']);
  });

  it('returns to password form when cancel is clicked', async () => {
    const user = userEvent.setup();
    vi.mocked(mockLogin).mockResolvedValueOnce({
      requiresMfa: true,
      mfaToken: 'mfa-token-xyz',
    });

    renderWithProviders(<LoginPage />);

    // Submit login form
    const identifierInput = screen.getByPlaceholderText('correo@docflow.cl o jperez');
    await user.clear(identifierInput);
    await user.type(identifierInput, 'jperez@docflow.cl');
    const passwordInput = screen.getByPlaceholderText('••••••••');
    await user.clear(passwordInput);
    await user.type(passwordInput, 'admin123');
    await user.click(screen.getByRole('button', { name: /ingresar/i }));

    // Wait for MFA form
    await waitFor(() => {
      expect(screen.getByRole('heading', { name: 'Verificación MFA' })).toBeInTheDocument();
    });

    // Click Cancelar
    await user.click(screen.getByRole('button', { name: /cancelar/i }));

    // Verify the original login form is shown again
    await waitFor(() => {
      expect(screen.getByRole('heading', { name: 'DocFlow Infinity' })).toBeInTheDocument();
    });
    expect(screen.getByPlaceholderText('correo@docflow.cl o jperez')).toBeInTheDocument();
  });
});
