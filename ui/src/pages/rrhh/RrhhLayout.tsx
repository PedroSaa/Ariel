import { NavLink, Outlet } from 'react-router-dom';

const navItems = [
  { to: '/rrhh', label: 'Tablero', end: true },
  { to: '/rrhh/permisos', label: 'Permisos' },
  { to: '/rrhh/ausencias', label: 'Ausencias' },
  { to: '/rrhh/horas-extras', label: 'Horas extras' },
  { to: '/rrhh/licencias', label: 'Licencias' },
  { to: '/rrhh/liquidaciones', label: 'Liquidaciones' },
  { to: '/rrhh/jornadas', label: 'Jornadas' },
  { to: '/rrhh/jornadas/asignaciones', label: 'Asignaciones jornada' },
  { to: '/rrhh/jornadas/cumplimiento', label: 'Cumplimiento' },
];

export default function RrhhLayout() {
  return (
    <section className="space-y-4">
      <header className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
        <p className="text-xs font-semibold uppercase tracking-[0.2em] text-primary-700">Back-office</p>
        <h2 className="mt-2 text-2xl font-semibold text-text-base">RRHH</h2>
        <p className="mt-2 max-w-3xl text-sm text-text-base/65">
          Entrada reservada para RRHH y Jefatura. Esta primera entrega deja el shell, la navegación y los espacios vacíos.
        </p>
      </header>

      <nav aria-label="Navegación RRHH" className="flex flex-wrap gap-2">
        {navItems.map((item) => (
          <NavLink
            key={item.to}
            to={item.to}
            end={item.end}
              className={({ isActive }) =>
                [
                  'rounded-full border px-4 py-2 text-sm transition-colors',
                  isActive
                    ? 'border-primary-600 bg-primary-600 text-white'
                    : 'border-border-base bg-surface text-text-base/70 hover:border-primary-300 hover:text-text-base',
                ].join(' ')
              }
            >
            {item.label}
          </NavLink>
        ))}
      </nav>

      <div className="rounded-2xl border border-border-base bg-surface p-5 shadow-sm">
        <Outlet />
      </div>
    </section>
  );
}
