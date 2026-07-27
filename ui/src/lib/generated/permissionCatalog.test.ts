import { describe, expect, it } from 'vitest';
import { ADMIN_NAV_ITEMS, APP_NAV_ITEMS, PERMISSION_LABELS, PERMISSIONS } from './permissionCatalog';

describe('permissionCatalog artifact', () => {
  it('exports canonical permission keys for app and admin usage', () => {
    expect(PERMISSIONS.BANDEJA_VER).toBe('bandeja.ver');
    expect(PERMISSIONS.ADMIN_USUARIOS_VER).toBe('admin.usuarios.ver');
    expect(PERMISSIONS.ADMIN_USUARIOS_BLOQUEAR).toBe('admin.usuarios.bloquear');
    expect(PERMISSIONS.ADMIN_CONFIG_VER).toBe('admin.config.ver');
    expect(PERMISSIONS.ADMIN_ROLES_PERMISOS).toBe('admin.roles.permisos');
  });

  it('exports shared nav entries backed by canonical permission keys', () => {
    expect(APP_NAV_ITEMS.find((item) => item.to === '/inbox')?.requiredPermission).toBe(PERMISSIONS.BANDEJA_VER);
    expect(ADMIN_NAV_ITEMS.find((item) => 'items' in item)?.items[0].requiredPermission).toBe(PERMISSIONS.ADMIN_CATALOGOS_VER);
  });

  it('exports labels for guard and nav presentation', () => {
    expect(PERMISSION_LABELS[PERMISSIONS.ADMIN_CONFIG_VER]).toBe('Ver configuración');
    expect(PERMISSION_LABELS[PERMISSIONS.ADMIN_USUARIOS_RESET_PASSWORD]).toBe('Restablecer contraseñas de usuarios');
    expect(PERMISSION_LABELS[PERMISSIONS.ADMIN_RESPALDOS_CREAR]).toBe('Crear respaldos');
  });
});
