import { Outlet, Navigate } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { hasAnyAdminPermission } from '../../types/auth';
import Spinner from '../atoms/Spinner';

export default function AdminLayout() {
  const { state } = useAuth();

  // ⏳ Wait for session verification before redirecting
  if (state.isLoading) {
    return (
      <div className="flex h-screen items-center justify-center">
        <Spinner size="lg" />
      </div>
    );
  }

  const permissions = state.user?.permissions;

  if (!hasAnyAdminPermission(permissions)) {
    return <Navigate to="/" replace />;
  }

  return (
    <div className="space-y-6">
      <section className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
        <p className="text-xs font-semibold uppercase tracking-[0.22em] text-primary-700">Administración</p>
        <h2 className="mt-2 text-2xl font-semibold text-text-base">Panel administrativo</h2>
        <p className="mt-2 max-w-3xl text-sm text-text-base/65">
          Módulo de gestión con navegación integrada al shell principal y lenguaje visual unificado.
        </p>
      </section>

      <div className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
        <Outlet />
      </div>
    </div>
  );
}
