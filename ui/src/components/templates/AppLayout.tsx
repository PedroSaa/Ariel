import { useState } from 'react';
import { Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { hasAnyAdminPermission, hasPermission } from '../../types/auth';
import { APP_NAV_ITEMS } from '../../lib/generated/permissionCatalog';
import { getVisibleAdminNavEntries } from '../../types/auth';
import Sidebar from '../organisms/Sidebar';
import Header from '../organisms/Header';

interface NavItem {
  to: string;
  label: string;
  /** If set, the nav item is only rendered when the user has this permission. */
  requiredPermission?: string;
}

export default function AppLayout() {
  const { state, logout } = useAuth();
  const location = useLocation();
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const permissions = state.user?.permissions;
  const canViewAdmin = hasAnyAdminPermission(permissions);
  const profileNavItem = { to: '/perfil', label: 'Mi Perfil' };

  const navItems: NavItem[] = [
    profileNavItem,
    ...APP_NAV_ITEMS,
    ...(canViewAdmin ? [{ to: '/admin', label: 'Administración' }] : []),
  ];

  const visibleNavItems = navItems.filter((item) => {
    if (!item.requiredPermission) return true;
    return hasPermission(permissions, item.requiredPermission);
  });

  const isAdminRoute = location.pathname.startsWith('/admin');
  const sidebarItems = isAdminRoute
    ? ([
        profileNavItem,
        { to: '/inbox', label: '← Volver al sistema' },
        ...getVisibleAdminNavEntries(permissions),
      ])
    : visibleNavItems;

  return (
    <div className="min-h-screen bg-tech text-text-base overflow-hidden">
      <Sidebar
        items={sidebarItems}
        userName={state.user?.nombre}
        userRol={state.user?.rol}
        open={sidebarOpen}
        onClose={() => setSidebarOpen(false)}
      />
      <div className="min-h-screen">
        <Header onLogout={logout} userName={state.user?.nombre} onMenuClick={() => setSidebarOpen((open) => !open)} />
        <main className={[isAdminRoute ? 'overflow-hidden' : 'overflow-auto', 'min-h-screen pt-16 lg:pl-60'].join(' ')}>
          <div className="min-h-[calc(100vh-4rem)] bg-tech p-4 sm:p-6 lg:p-8">
            <Outlet />
          </div>
        </main>
      </div>
    </div>
  );
}
