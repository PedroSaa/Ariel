import axios from 'axios';
import { mapAuthUser } from '@/types/auth';

const http = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
});

// ── Cookie reader utility ──────────────────────────────────────────────────

function getCookie(name: string): string | null {
  const match = document.cookie.match(new RegExp(`(?:^|;\\s*)${name}=([^;]*)`));
  return match ? decodeURIComponent(match[1]) : null;
}

// ── Request interceptor: CSRF headers on mutating requests ─────────────────
// The access_token is now HttpOnly — the browser auto-sends it.
// We do NOT inject Bearer headers anymore, but we DO send:
//   1. X-Requested-With (backward-compat marker)
//   2. X-CSRF-TOKEN    (Double Submit Cookie — actual token validation)

http.interceptors.request.use((config) => {
  const method = (config.method ?? 'get').toUpperCase();
  if (method !== 'GET' && method !== 'HEAD' && method !== 'OPTIONS' && method !== 'TRACE') {
    config.headers = config.headers ?? {};
    config.headers['X-Requested-With'] = 'XMLHttpRequest';

    // Double Submit Cookie: send the CSRF token from the cookie as a header
    const csrfToken = getCookie('XSRF-TOKEN');
    if (csrfToken) {
      config.headers['X-CSRF-TOKEN'] = csrfToken;
    }
  }
  return config;
});

// ── Response interceptor: 401 → refresh or logout (cookie-aware) ──────────

let isRefreshing = false;
let pendingQueue: Array<{
  resolve: () => void;
  reject: (err: unknown) => void;
}> = [];

function processQueue(error: unknown) {
  pendingQueue.forEach((p) => {
    if (error) {
      p.reject(error);
    } else {
      p.resolve();
    }
  });
  pendingQueue = [];
}

http.interceptors.response.use(
  (response) => response,
  async (error) => {
    const originalRequest = error.config;
    const status = error.response?.status;
    const requestUrl = String(originalRequest?.url ?? '');
    const isInteractiveAuthStep =
      requestUrl.includes('/auth/login') ||
      requestUrl.includes('/auth/login/mfa');

    // Auth endpoints: always reject — user needs to retry
    if (status === 401 && isInteractiveAuthStep) {
      return Promise.reject(error);
    }

    // ── 401 handling with refresh retry ───────────────────────────────────
    if (status === 401 && !originalRequest._retry) {
      if (isRefreshing) {
        // Queue this request until the refresh resolves, then retry
        // (cookie is auto-sent by the browser after refresh sets it)
        return new Promise<void>((resolve, reject) => {
          pendingQueue.push({ resolve, reject });
        }).then(() => http(originalRequest));
      }

      originalRequest._retry = true;
      isRefreshing = true;

      try {
        const { data } = await axios.post('/api/auth/refresh', {}, {
          headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest',
          },
          withCredentials: true,
        });

        if (data.user) {
          const canonicalUser = mapAuthUser(data.user);
          localStorage.setItem('user', JSON.stringify({ ...canonicalUser, permissions: canonicalUser.permissions ?? [] }));
        }

        processQueue(null);

        // Retry the original request — cookie is now fresh
        return http(originalRequest);
      } catch (refreshError) {
        processQueue(refreshError);
        localStorage.removeItem('user');
        window.location.href = '/login';
        return Promise.reject(refreshError);
      } finally {
        isRefreshing = false;
      }
    }

    // ── Error message extraction (400/403/422/500) ────────────────────────
    if (status >= 400) {
      const data = error.response?.data;

      if (status === 403 && data?.error === 'MFARequired') {
        window.location.href = '/perfil?mfaRequired=true';
      }

      error.userMessage =
        data?.mensaje ||
        data?.message ||
        data?.title ||
        data?.error ||
        (typeof data === 'string' ? data : null) ||
        `Error ${status}: no se pudo completar la operación.`;
    }

    return Promise.reject(error);
  },
);

export default http;
