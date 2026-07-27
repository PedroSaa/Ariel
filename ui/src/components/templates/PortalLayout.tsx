import { NavLink, Outlet } from 'react-router-dom';
import { Building2, FileText, Home, KeyRound, Megaphone } from 'lucide-react';

const navItems = [
  { to: '/portal', label: 'Inicio', icon: Home },
  { to: '/portal/tramites', label: 'Trámites', icon: FileText },
  { to: '/portal/oirs', label: 'OIRS', icon: Megaphone },
  { to: '/portal/acceso', label: 'Acceso', icon: KeyRound },
];

export default function PortalLayout() {
  return (
    <div className="flex min-h-screen flex-col bg-surface-secondary text-text-base">
      {/* Accent bar */}
      <div className="h-1.5 w-full bg-gradient-to-r from-primary-700 via-primary-500 to-primary-200" />

      <header className="sticky top-0 z-20 border-b border-border-base bg-surface/90 backdrop-blur">
        <div className="mx-auto flex max-w-6xl flex-col gap-4 px-4 py-4 sm:flex-row sm:items-center sm:justify-between sm:px-6 lg:px-8">
          <div className="flex items-center gap-3">
            <span className="flex h-11 w-11 items-center justify-center rounded-xl bg-gradient-to-br from-primary-500 to-primary-700 text-white shadow-sm">
              <Building2 className="h-6 w-6" aria-hidden />
            </span>
            <div>
              <p className="text-[11px] font-semibold uppercase tracking-[0.24em] text-primary-700">Municipalidad de Cabildo</p>
              <h1 className="text-xl font-bold leading-tight text-text-base">Portal Ciudadano</h1>
            </div>
          </div>

          <nav aria-label="Navegación principal" className="flex flex-wrap gap-1.5">
            {navItems.map(({ to, label, icon: Icon }) => (
              <NavLink
                key={to}
                to={to}
                end={to === '/portal'}
                className={({ isActive }) =>
                  [
                    'inline-flex items-center gap-2 rounded-full px-4 py-2 text-sm font-medium transition-colors',
                    isActive
                      ? 'bg-primary-600 text-white shadow-sm'
                      : 'text-text-base/70 hover:bg-primary-50 hover:text-primary-700',
                  ].join(' ')
                }
              >
                <Icon className="h-4 w-4" aria-hidden />
                {label}
              </NavLink>
            ))}
          </nav>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 px-4 py-8 sm:px-6 lg:px-8">
        <Outlet />
      </main>

      <footer className="border-t border-border-base bg-surface">
        <div className="mx-auto flex max-w-6xl flex-col gap-2 px-4 py-5 text-sm text-text-base/60 sm:flex-row sm:items-center sm:justify-between sm:px-6 lg:px-8">
          <p className="flex items-center gap-2">
            <Building2 className="h-4 w-4 text-primary-600" aria-hidden />
            Municipalidad de Cabildo — Portal público de trámites y OIRS.
          </p>
          <p className="text-text-base/45">Atención ciudadana en línea.</p>
        </div>
      </footer>
    </div>
  );
}
