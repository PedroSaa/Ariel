import { describe, it, expect, vi, beforeEach } from 'vitest';
import { login, refreshToken } from '../auth';
import { mockUser } from '@/test/utils';
import http from '@/lib/http';

vi.mock('@/lib/http', () => ({
  default: {
    post: vi.fn(),
  },
}));

describe('auth API — LoginResponse contract', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('login maps the backend DTO to the browser contract', async () => {
    const mockResponse = {
      data: {
        expiresIn: 3600,
        authState: 'mfa_setup_required',
        setupToken: 'setup-token-123',
        canLogout: true,
        user: {
          id: '1',
          nombre: 'Juan Pérez',
          email: 'jperez@docflow.cl',
          rut: '11111111-1',
          rol: 'Usuario',
          rolId: '30000000-0000-0000-0000-000000000002',
          departamento: { id: 'dept-ti', nombre: 'TI' },
          activo: true,
          intentosRestantes: 4,
          permissions: ['usuarios.leer', 'usuarios.escribir'],
          mfaEnabled: false,
          usucod: 'jperez',
        },
      },
    };
    vi.mocked(http.post).mockResolvedValueOnce(mockResponse);

    const result = await login('jperez', 'Password123!');

    expect(http.post).toHaveBeenCalledWith('/auth/login', {
      identifier: 'jperez',
      password: 'Password123!',
    });
    expect(result.expiresIn).toBe(3600);
    expect(result.authState).toBe('mfa_setup_required');
    expect(result.setupToken).toBe('setup-token-123');
    expect(result.canLogout).toBe(true);
    expect(result.user).toMatchObject({
      id: '1',
      nombre: 'Juan Pérez',
      nombreCompleto: 'Juan Pérez',
      email: 'jperez@docflow.cl',
      rut: '11111111-1',
      rol: 'Usuario',
      rolId: '30000000-0000-0000-0000-000000000002',
      departamento: { id: 'dept-ti', nombre: 'TI' },
      departamentoId: 'dept-ti',
      departamentoNombre: 'TI',
      activo: true,
      intentosRestantes: 4,
      mfaEnabled: false,
      permissions: ['usuarios.leer', 'usuarios.escribir'],
      usucod: 'jperez',
    });
    expect(result.intentosRestantes).toBe(4);
    expect(result.permissions).toEqual(['usuarios.leer', 'usuarios.escribir']);
  });

  it('login preserves a normal authState when the backend does not require setup', async () => {
    const mockResponse = {
      data: {
        expiresIn: 3600,
        authState: 'authenticated',
        canLogout: false,
        user: {
          ...mockUser,
          permissions: ['bandeja.ver'],
        },
      },
    };
    vi.mocked(http.post).mockResolvedValueOnce(mockResponse);

    const result = await login('jperez@docflow.cl', 'Password123!');

    expect(result.authState).toBe('authenticated');
    expect(result.setupToken).toBeUndefined();
    expect(result.canLogout).toBe(false);
  });

  it('refreshToken posts an empty body and returns browser session metadata', async () => {
    const mockResponse = {
      data: {
        expiresIn: 1800,
        user: {
          ...mockUser,
          nombre: 'Admin User',
          nombreCompleto: 'Admin User',
          permissions: ['admin.leer'],
          mfaEnabled: true,
        },
      },
    };
    vi.mocked(http.post).mockResolvedValueOnce(mockResponse);

    const result = await refreshToken();

    expect(http.post).toHaveBeenCalledWith('/auth/refresh', {}, { withCredentials: true });
    expect(result.expiresIn).toBe(1800);
    expect(result.user).toMatchObject({
      nombre: 'Admin User',
      nombreCompleto: 'Admin User',
      permissions: ['admin.leer'],
      mfaEnabled: true,
    });
    expect(result.permissions).toEqual(['admin.leer']);
  });

  it('handles optional intentosRestantes and permisos when not present', async () => {
    const mockResponse = {
      data: {
        expiresIn: 3600,
        user: mockUser,
      },
    };
    vi.mocked(http.post).mockResolvedValueOnce(mockResponse);

    const result = await login('jperez@docflow.cl', 'Password123!');
    expect(result.intentosRestantes).toBeUndefined();
    expect(result.permissions).toEqual(['bandeja.ver']);
  });
});
