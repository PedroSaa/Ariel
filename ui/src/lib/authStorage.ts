import { mapAuthUserToStorage, type AuthSession, type User } from '@/types/auth';

const AUTH_STORAGE_KEY = 'docflow.auth';
const LEGACY_KEYS = ['token', 'accessToken', 'refreshToken', 'user'] as const;
export const AUTH_STORAGE_EVENT = 'docflow-auth-storage-changed';

function readLegacySession(): AuthSession | null {
  const token = localStorage.getItem('token') ?? localStorage.getItem('accessToken');
  const refreshToken = localStorage.getItem('refreshToken');
  const rawUser = localStorage.getItem('user');

  if (!token || !rawUser) return null;

  try {
    const user = JSON.parse(rawUser) as User;
    return {
      token,
      refreshToken: refreshToken ?? '',
      user: mapAuthUserToStorage(user),
    };
  } catch {
    return null;
  }
}

export function readAuthSession(): AuthSession | null {
  const rawSession = localStorage.getItem(AUTH_STORAGE_KEY);

  if (rawSession) {
    try {
      const session = JSON.parse(rawSession) as AuthSession;
      if (session?.token && session?.refreshToken && session?.user) {
        return session;
      }
    } catch {
      // Ignore malformed data and fall back to the legacy key model.
    }
  }

  return readLegacySession();
}

export function saveAuthSession(session: AuthSession) {
  localStorage.setItem(AUTH_STORAGE_KEY, JSON.stringify({ ...session, user: mapAuthUserToStorage(session.user) }));
  LEGACY_KEYS.forEach((key) => localStorage.removeItem(key));

  if (typeof window !== 'undefined') {
    window.dispatchEvent(new Event(AUTH_STORAGE_EVENT));
  }
}

export function clearAuthSession() {
  localStorage.removeItem(AUTH_STORAGE_KEY);
  LEGACY_KEYS.forEach((key) => localStorage.removeItem(key));

  if (typeof window !== 'undefined') {
    window.dispatchEvent(new Event(AUTH_STORAGE_EVENT));
  }
}
