export const RRHH_ACCESS_ROLES = ['RRHH', 'Jefatura'] as const;

export function canAccessRrhh(role?: string | null) {
  return role ? RRHH_ACCESS_ROLES.includes(role as (typeof RRHH_ACCESS_ROLES)[number]) : false;
}
