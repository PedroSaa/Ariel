import axios from 'axios';
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { clearAuthFromStorage, setupAuthInStorage, mockUser } from '@/test/utils';
import type { AxiosInstance } from 'axios';

// We'll test the http instance behavior by importing it
// and verifying its interceptors are registered properly
import http from './http';

/**
 * Extract the response interceptor from the axios instance.
 */
function getResponseRejectionHandler(): ((error: unknown) => unknown) | null {
  const interceptors = (http as AxiosInstance & { interceptors: { response: { handlers: Array<{ rejected: (err: unknown) => unknown }> } } }).interceptors.response;
  const handlerObj = (interceptors as unknown as { handlers: Array<{ fulfilled: unknown; rejected: (err: unknown) => unknown }> }).handlers?.[0];
  return handlerObj?.rejected ?? null;
}

/**
 * Extract the request interceptor from the axios instance.
 */
function getRequestFulfilledHandler(): ((config: unknown) => unknown) | null {
  const interceptors = (http as AxiosInstance & { interceptors: { request: { handlers: Array<{ fulfilled: (config: unknown) => unknown }> } } }).interceptors.request;
  const handlerObj = (interceptors as unknown as { handlers: Array<{ fulfilled: (config: unknown) => unknown }> }).handlers?.[0];
  return handlerObj?.fulfilled ?? null;
}

describe('http interceptor — CSRF header without Bearer injection', () => {
  it('adds X-Requested-With on mutating requests without reading localStorage', () => {
    const handler = getRequestFulfilledHandler();

    const localStorageGetSpy = vi.spyOn(Storage.prototype, 'getItem');
    const config = { method: 'post', headers: {} as Record<string, string> };

    if (handler) {
      const result = handler(config) as typeof config;
      expect(result.headers['X-Requested-With']).toBe('XMLHttpRequest');
      // Should not add Authorization header
      expect(result.headers!.Authorization).toBeUndefined();
    }

    // Should NOT read localStorage for auth tokens
    expect(localStorageGetSpy).not.toHaveBeenCalled();
  });

  it('does not add X-Requested-With on safe GET requests', () => {
    const handler = getRequestFulfilledHandler();
    const config = { method: 'get', headers: {} as Record<string, string> };

    if (handler) {
      const result = handler(config) as typeof config;
      expect(result.headers['X-Requested-With']).toBeUndefined();
      expect(result.headers.Authorization).toBeUndefined();
    }
  });
});

describe('http interceptor — 401 refresh flow (cookie-aware)', () => {
  const originalLocation = window.location;

  beforeEach(() => {
    clearAuthFromStorage();
    Object.defineProperty(window, 'location', {
      value: { href: 'http://localhost/inbox' },
      writable: true,
    });
  });

  afterEach(() => {
    clearAuthFromStorage();
    vi.restoreAllMocks();
    Object.defineProperty(window, 'location', {
      value: originalLocation,
      writable: true,
    });
  });

  it('does not attempt refresh when 401 comes from login endpoint', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    // Spy on http.post to verify refresh is NOT attempted
    const postSpy = vi.spyOn(http, 'post');

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, url: '/auth/login', _retry: false },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(error)).rejects.toBeDefined();
    expect(postSpy).not.toHaveBeenCalled();
    // Should NOT redirect
    expect(window.location.href).not.toBe('/login');
  });

  it('does not attempt refresh when 401 comes from login/mfa endpoint', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const postSpy = vi.spyOn(http, 'post');

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, url: '/auth/login/mfa', _retry: false },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(error)).rejects.toBeDefined();
    expect(postSpy).not.toHaveBeenCalled();
  });

  it('attempts refresh without reading localStorage and posts an empty refresh body', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const postSpy = vi.spyOn(axios, 'post').mockRejectedValueOnce(new Error('Refresh failed'));
    const localStorageGetSpy = vi.spyOn(Storage.prototype, 'getItem');

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: false },
      message: 'Request failed with status code 401',
    };

    const result = handler!(error);

    expect(localStorageGetSpy).not.toHaveBeenCalled();
    expect(postSpy).toHaveBeenCalledWith('/api/auth/refresh', {}, expect.objectContaining({
      headers: expect.objectContaining({
        'X-Requested-With': 'XMLHttpRequest',
      }),
    }));

    // Should reject (because axios.post won't have a real server)
    await expect(result).rejects.toBeDefined();
  });

  it('persists canonical permissions from refresh responses', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    vi.spyOn(axios, 'post').mockResolvedValueOnce({
      data: {
        expiresIn: 3600,
        user: {
          ...mockUser,
          permissions: ['admin.usuarios.ver'],
          permisos: ['bandeja.ver'],
        },
      },
    });

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: false },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(error)).rejects.toBeDefined();

    const storedUser = JSON.parse(localStorage.getItem('user')!);
    expect(storedUser.permissions).toEqual(['admin.usuarios.ver']);
    expect(storedUser.permisos).toBeUndefined();
  });

  it('does not touch refreshToken storage when a refresh succeeds', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const removeSpy = vi.spyOn(Storage.prototype, 'removeItem');

    vi.spyOn(axios, 'post').mockResolvedValueOnce({
      data: {
        expiresIn: 3600,
        user: mockUser,
      },
    });

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: false },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(error)).rejects.toBeDefined();

    expect(removeSpy).not.toHaveBeenCalledWith('refreshToken');
  });

  it('redirects to /login when refresh itself fails without using browser storage', async () => {
    clearAuthFromStorage();

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const localStorageGetSpy = vi.spyOn(Storage.prototype, 'getItem');
    vi.spyOn(axios, 'post').mockRejectedValueOnce(new Error('Refresh failed'));

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: false },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(error)).rejects.toBeDefined();
    expect(localStorageGetSpy).not.toHaveBeenCalled();
    expect(window.location.href).toBe('/login');
  });

  it('redirects to /login when refresh itself fails', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const error = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: false },
      message: 'Request failed with status code 401',
    };

    vi.spyOn(http, 'post').mockRejectedValueOnce(new Error('Refresh failed'));

    await expect(handler!(error)).rejects.toBeDefined();
    expect(window.location.href).toBe('/login');
  });

  it('does not re-attempt refresh when _retry is already true', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const postSpy = vi.spyOn(http, 'post');

    const alreadyRetriedError = {
      response: { status: 401, data: { message: 'Unauthorized' } },
      config: { headers: {}, _retry: true },
      message: 'Request failed with status code 401',
    };

    await expect(handler!(alreadyRetriedError)).rejects.toBeDefined();
    expect(postSpy).not.toHaveBeenCalled();
    expect(window.location.href).not.toBe('/login');
  });

  it('does not intercept non-401 errors', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const error403 = {
      response: { status: 403, data: { message: 'Forbidden' } },
      config: { headers: {} },
      message: 'Request failed with status code 403',
    };

    const originalHref = window.location.href;
    await expect(handler!(error403)).rejects.toBeDefined();
    expect(window.location.href).toBe(originalHref);
  });

  it('extracts error message from backend response for non-401 errors', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const error422 = {
      response: { status: 422, data: { message: 'El email ya está en uso' } },
      config: { headers: {} },
      message: 'Request failed with status code 422',
    };

    await expect(handler!(error422)).rejects.toMatchObject({
      userMessage: 'El email ya está en uso',
    });
  });

  // ── Triangulation: network error (no response) ──────────────────────────

  it('does not redirect on network error (no response object)', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const networkError = {
      config: { headers: {} },
      message: 'Network Error',
    };

    const originalHref = window.location.href;
    await expect(handler!(networkError)).rejects.toBeDefined();
    expect(window.location.href).toBe(originalHref);
  });

  // ── Triangulation: error with data.title instead of data.message ─────────

  it('extracts title field as fallback error message', async () => {
    setupAuthInStorage(mockUser);

    const handler = getResponseRejectionHandler();
    expect(handler).not.toBeNull();

    const errorWithTitle = {
      response: { status: 400, data: { title: 'Solicitud inválida' } },
      config: { headers: {} },
      message: 'Request failed with status code 400',
    };

    await expect(handler!(errorWithTitle)).rejects.toMatchObject({
      userMessage: 'Solicitud inválida',
    });
  });

});
