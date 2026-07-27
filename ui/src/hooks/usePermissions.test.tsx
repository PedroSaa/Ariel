import { describe, it, expect, vi, beforeEach, type Mock } from 'vitest';
import { renderHook } from '@testing-library/react';
import { PERMISSIONS } from '../lib/generated/permissionCatalog';
import { useHasPermission } from './usePermissions';

// ─── Mock AuthContext ─────────────────────────────────────────────────────────

vi.mock('../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

import { useAuth } from '../contexts/AuthContext';

// ─── Tests ────────────────────────────────────────────────────────────────────

describe('useHasPermission', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('returns true when user has the permission', () => {
    (useAuth as Mock).mockReturnValue({
      state: {
        user: { permissions: [PERMISSIONS.ADMIN_USUARIOS_VER, PERMISSIONS.BANDEJA_VER] },
      },
    });

    const { result } = renderHook(() => useHasPermission(PERMISSIONS.ADMIN_USUARIOS_VER));
    expect(result.current).toBe(true);
  });

  it('returns false when user does not have the permission', () => {
    (useAuth as Mock).mockReturnValue({
      state: {
        user: { permissions: [PERMISSIONS.BANDEJA_VER] },
      },
    });

    const { result } = renderHook(() => useHasPermission(PERMISSIONS.ADMIN_USUARIOS_VER));
    expect(result.current).toBe(false);
  });

  it('returns false when user is null', () => {
    (useAuth as Mock).mockReturnValue({
      state: {
        user: null,
      },
    });

    const { result } = renderHook(() => useHasPermission(PERMISSIONS.ADMIN_USUARIOS_VER));
    expect(result.current).toBe(false);
  });
});
