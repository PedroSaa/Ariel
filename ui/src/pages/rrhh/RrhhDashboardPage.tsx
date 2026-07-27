import { Link } from 'react-router-dom';

const surfaces = [
  { to: '/rrhh/permisos', title: 'Permisos', description: 'Borrador de solicitudes y revisión inicial.' },
  { to: '/rrhh/ausencias', title: 'Ausencias', description: 'Seguimiento básico sin lógica de workflow todavía.' },
  { to: '/rrhh/horas-extras', title: 'Horas extras', description: 'Panel de consulta y preparación para la siguiente cadena.' },
  { to: '/rrhh/licencias', title: 'Licencias', description: 'Acceso al módulo con estado vacío por ahora.' },
  { to: '/rrhh/liquidaciones', title: 'Liquidaciones', description: 'Entrada inicial sin integración de nómina.' },
];

export default function RrhhDashboardPage() {
  return (
    <section className="space-y-6">
      <div>
        <p className="text-sm font-semibold uppercase tracking-[0.2em] text-primary-700">Dashboard</p>
        <h3 className="mt-2 text-xl font-semibold text-text-base">Resumen RRHH</h3>
        <p className="mt-2 text-sm text-text-base/65">
          Esta entrega deja el marco de navegación y los accesos principales sin activar aún los flujos operativos.
        </p>
      </div>

      <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
        {surfaces.map((surface) => (
          <Link key={surface.to} to={surface.to} className="rounded-2xl border border-border-base bg-surface p-4 transition-colors hover:border-primary-300 hover:bg-surface-secondary">
            <h4 className="text-base font-semibold text-text-base">{surface.title}</h4>
            <p className="mt-2 text-sm leading-6 text-text-base/65">{surface.description}</p>
          </Link>
        ))}
      </div>

      <div className="rounded-2xl border border-dashed border-border-base bg-surface-secondary p-4 text-sm text-text-base/65">
        No hay registros RRHH todavía. La lógica de permisos, ausencias y liquidaciones entra en la siguiente cadena.
      </div>
    </section>
  );
}
