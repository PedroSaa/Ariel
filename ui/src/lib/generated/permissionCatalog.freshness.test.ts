import { readFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { describe, expect, it } from 'vitest';
import { ADMIN_NAV_ITEMS, APP_NAV_ITEMS, PERMISSION_LABELS, PERMISSIONS } from './permissionCatalog';

const backendCatalogPath = resolve(process.cwd(), '..', 'api', 'DocFlow.Application', 'Common', 'Authorization', 'PermissionCatalog.cs');

function readBackendCanonicalPermissions() {
  const source = readFileSync(backendCatalogPath, 'utf8');
  const canonicalMatches = [...source.matchAll(/Canonical\("([^"]+)",\s*"([^"]+)",\s*"([^"]+)",\s*"([^"]+)"/g)];

  return canonicalMatches.map(([, , name, , label]) => ({ name, label }));
}

describe('permission catalog freshness', () => {
  it('keeps frontend permission keys aligned with backend canonical nav permissions', () => {
    const backend = readBackendCanonicalPermissions();
    const backendNames = new Set(backend.map((entry) => entry.name));

    for (const permission of Object.values(PERMISSIONS)) {
      expect(backendNames.has(permission)).toBe(true);
    }

    for (const item of APP_NAV_ITEMS) {
      expect(backendNames.has(item.requiredPermission)).toBe(true);
    }

    for (const entry of ADMIN_NAV_ITEMS) {
      if ('items' in entry) {
        for (const item of entry.items) {
          expect(backendNames.has(item.requiredPermission)).toBe(true);
        }
      } else {
        expect(backendNames.has(entry.requiredPermission)).toBe(true);
      }
    }
  });

  it('keeps exported guard labels in sync with backend labels for the permissions it exposes', () => {
    const backend = new Map(readBackendCanonicalPermissions().map((entry) => [entry.name, entry.label]));

    for (const [permission, label] of Object.entries(PERMISSION_LABELS)) {
      expect(backend.get(permission)).toBe(label);
    }
  });

  it('covers the admin action permissions that the frontend now gates', () => {
    const backend = new Set(readBackendCanonicalPermissions().map((entry) => entry.name));
    const expectedAdminActions = [
      PERMISSIONS.ADMIN_DEPARTAMENTOS_EDITAR,
      PERMISSIONS.ADMIN_ROLES_CREAR,
      PERMISSIONS.ADMIN_ROLES_EDITAR,
      PERMISSIONS.ADMIN_ROLES_ELIMINAR,
      PERMISSIONS.ADMIN_ROLES_PERMISOS,
      PERMISSIONS.ADMIN_CONFIG_EDITAR,
      PERMISSIONS.ADMIN_INTEGRACIONES_EDITAR,
      PERMISSIONS.ADMIN_RESPALDOS_CREAR,
      PERMISSIONS.ADMIN_RESPALDOS_EDITAR,
    ];

    expectedAdminActions.forEach((permission) => {
      expect(backend.has(permission)).toBe(true);
      expect(PERMISSION_LABELS[permission]).toBeDefined();
    });
  });
});
