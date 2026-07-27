import type { ReactNode } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { hasAllPermissions, hasAnyPermission } from '../../types/auth';
import { ADMIN_PERMISSION_PREFIX } from '../../lib/generated/permissionCatalog';

interface ProtectedRouteProps {
  allowedRoles?: readonly string[];
  requiredPermissions?: readonly string[];
  permissionMode?: 'all' | 'any';
  unauthorizedElement?: ReactNode;
}

export default function ProtectedRoute({
  allowedRoles,
  requiredPermissions,
  permissionMode = 'all',
  unauthorizedElement,
}: ProtectedRouteProps) {
  const { state } = useAuth();
  const location = useLocation();

  if (!state.isAuthenticated) return <Navigate to="/login" replace />;

  if (state.authState === 'mfa_setup_required' && location.pathname !== '/perfil') {
    return <Navigate to="/perfil?mfaRequired=true" replace />;
  }

  if (allowedRoles?.length) {
    const currentRole = state.user?.rol;

    if (!currentRole || !allowedRoles.includes(currentRole)) {
      return <>{unauthorizedElement ?? <Navigate to="/" replace />}</>;
    }

  }

  if (requiredPermissions?.length) {
    const permissions = state.user?.permissions;
    const hasRequiredPermissions = permissionMode === 'any'
      ? hasAnyPermission(permissions, requiredPermissions)
      : hasAllPermissions(permissions, requiredPermissions);

    if (!hasRequiredPermissions) {
      return <>{unauthorizedElement ?? <Navigate to="/" replace />}</>;
    }
  }

  return <Outlet />;
}
