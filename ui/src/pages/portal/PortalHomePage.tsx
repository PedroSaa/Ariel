import { Link } from 'react-router-dom';
import { ArrowRight, FileText, KeyRound, Megaphone, Search } from 'lucide-react';
import type { LucideIcon } from 'lucide-react';

type Highlight = {
  title: string;
  description: string;
  to: string;
  cta: string;
  icon: LucideIcon;
  tone: string;
};

const highlights: Highlight[] = [
  {
    title: 'Trámites',
    description: 'Consultá los trámites municipales y su orientación básica, sin necesidad de iniciar sesión.',
    to: '/portal/tramites',
    cta: 'Ver trámites',
    icon: FileText,
    tone: 'bg-primary-100 text-primary-700',
  },
  {
    title: 'OIRS',
    description: 'Ingresá reclamos, sugerencias o consultas y hacé seguimiento con tu código.',
    to: '/portal/oirs',
    cta: 'Ingresar solicitud',
    icon: Megaphone,
    tone: 'bg-warning/20 text-warning',
  },
  {
    title: 'Acceso con ClaveÚnica',
    description: 'Entrá de forma segura al área autenticada con tu ClaveÚnica del Estado.',
    to: '/portal/acceso',
    cta: 'Acceder',
    icon: KeyRound,
    tone: 'bg-success-soft/25 text-success',
  },
];

export default function PortalHomePage() {
  return (
    <section className="space-y-10">
      {/* Hero */}
      <div className="relative overflow-hidden rounded-3xl border border-border-base bg-gradient-to-br from-primary-700 via-primary-600 to-primary-500 p-8 text-white shadow-md sm:p-10">
        <div className="absolute -right-16 -top-16 h-56 w-56 rounded-full bg-white/10" aria-hidden />
        <div className="absolute -bottom-20 -left-10 h-56 w-56 rounded-full bg-white/5" aria-hidden />
        <div className="relative">
          <p className="text-xs font-semibold uppercase tracking-[0.24em] text-white/80">Atención ciudadana</p>
          <h2 className="mt-3 max-w-2xl text-3xl font-bold tracking-tight sm:text-4xl">
            Tus trámites y solicitudes, en un solo lugar
          </h2>
          <p className="mt-4 max-w-2xl text-white/85">
            Ingresá solicitudes, consultá trámites y hacé seguimiento de tus casos ante la Municipalidad de Cabildo,
            de forma simple y sin filas.
          </p>

          <div className="mt-7 flex flex-wrap gap-3">
            <Link
              to="/portal/oirs"
              className="inline-flex items-center gap-2 rounded-full bg-white px-5 py-2.5 text-sm font-semibold text-primary-700 shadow-sm transition hover:bg-white/90"
            >
              <Megaphone className="h-4 w-4" aria-hidden />
              Ingresar una solicitud
            </Link>
            <Link
              to="/portal/oirs/seguimiento"
              className="inline-flex items-center gap-2 rounded-full border border-white/40 px-5 py-2.5 text-sm font-semibold text-white transition hover:bg-white/10"
            >
              <Search className="h-4 w-4" aria-hidden />
              Consultar seguimiento
            </Link>
          </div>
        </div>
      </div>

      {/* Service cards */}
      <div className="grid gap-5 md:grid-cols-3">
        {highlights.map(({ title, description, to, cta, icon: Icon, tone }) => (
          <Link
            key={title}
            to={to}
            className="group flex flex-col rounded-2xl border border-border-base bg-surface p-6 shadow-sm transition hover:-translate-y-0.5 hover:border-primary-200 hover:shadow-md"
          >
            <span className={`flex h-12 w-12 items-center justify-center rounded-xl ${tone}`}>
              <Icon className="h-6 w-6" aria-hidden />
            </span>
            <h3 className="mt-4 text-lg font-semibold text-text-base">{title}</h3>
            <p className="mt-2 flex-1 text-sm leading-6 text-text-base/65">{description}</p>
            <span className="mt-4 inline-flex items-center gap-1.5 text-sm font-semibold text-primary-700">
              {cta}
              <ArrowRight className="h-4 w-4 transition-transform group-hover:translate-x-1" aria-hidden />
            </span>
          </Link>
        ))}
      </div>

      <p className="rounded-xl border border-dashed border-border-base bg-surface/60 px-4 py-3 text-sm text-text-base/55">
        Próximamente: calendario municipal, noticias, mapa de servicios, encuestas ciudadanas y facturas de proveedores.
      </p>
    </section>
  );
}
