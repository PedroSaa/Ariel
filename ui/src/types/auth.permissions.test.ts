import { describe, expect, it } from 'vitest';
import { PERMISSIONS } from '../lib/generated/permissionCatalog';
import { getFirstAllowedAdminRoute, getVisibleAdminNavEntries } from './auth';

describe('canonical RBAC permissions', () => {
  it('builds visible admin nav from canonical permissions', () => {
    const entries = getVisibleAdminNavEntries([PERMISSIONS.ADMIN_USUARIOS_VER, PERMISSIONS.ADMIN_CONFIG_VER]);

    expect(entries.some((entry) => 'items' in entry && entry.items.some((item) => item.to === '/admin/mantenedores/categorias'))).toBe(false);
    expect(entries.some((entry) => !('items' in entry) && entry.to === '/admin/usuarios')).toBe(true);
  });

  it('finds the first allowed admin route from canonical permissions', () => {
    const route = getFirstAllowedAdminRoute([PERMISSIONS.ADMIN_CONFIG_VER, PERMISSIONS.ADMIN_USUARIOS_VER]);

    expect(route).toBe('/admin/usuarios');
  });
});
