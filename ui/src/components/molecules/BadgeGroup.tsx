import type { IndicadoresDoc } from '../../types/bandeja';

const IconTareas = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <path d="M3 2.75h10a.75.75 0 0 1 .75.75v9.5a.75.75 0 0 1-.75.75H3a.75.75 0 0 1-.75-.75v-9.5A.75.75 0 0 1 3 2.75z" />
    <path d="M5 6.5l1.25 1.25L10.5 3.5" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

const IconImagen = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <rect x="2.25" y="2.25" width="11.5" height="11.5" rx="1.25" />
    <circle cx="5.25" cy="5.25" r="1.25" />
    <path d="M3.25 11.25l3-3 2 2 1.5-1.5 2 2" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

const IconAdjuntos = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <path d="M6.25 8.5l4.5-4.5a1.75 1.75 0 0 1 2.5 2.5l-5.5 5.5a3 3 0 1 1-4.25-4.25l5-5a2.25 2.25 0 0 1 3.18 3.18l-4.3 4.3" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

const IconReferencias = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <path d="M5.25 10.75 4 12a2 2 0 0 0 2.83 2.83l1.25-1.25" strokeLinecap="round" strokeLinejoin="round" />
    <path d="M10.75 5.25 12 4A2 2 0 1 0 9.17 1.17L7.92 2.42" strokeLinecap="round" strokeLinejoin="round" />
    <path d="M6 10l4-4" strokeLinecap="round" />
  </svg>
);

const IconObservaciones = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <path d="M2.25 3.5A1.25 1.25 0 0 1 3.5 2.25h9A1.25 1.25 0 0 1 13.75 3.5v6.5a1.25 1.25 0 0 1-1.25 1.25H9.1L6.5 14.25v-3H3.5A1.25 1.25 0 0 1 2.25 10V3.5z" strokeLinejoin="round" />
  </svg>
);

const IconFirma = () => (
  <svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="w-3.5 h-3.5">
    <path d="M4 12.5h8" strokeLinecap="round" />
    <path d="M4 10.5c1.2-2 2.4-2.2 3.2-1.4l.8.8c.7.7 1.7.5 2.3-.2l1.2-1.2" strokeLinecap="round" strokeLinejoin="round" />
    <path d="M10.8 4.2l1-1a1.4 1.4 0 0 1 2 2l-1 1" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

interface IndicadorItem {
  key: keyof IndicadoresDoc;
  icon: React.FC;
  title: string;
  activeClass: string;
}

const INDICADORES: IndicadorItem[] = [
  { key: 'tieneTareas',       icon: IconTareas,       title: 'Tiene tareas',       activeClass: 'bg-primary-50 text-primary-700' },
  { key: 'tieneImagen',       icon: IconImagen,       title: 'Tiene imagen',       activeClass: 'bg-primary-50 text-primary-700' },
  { key: 'tieneAdjuntos',     icon: IconAdjuntos,     title: 'Tiene adjuntos',     activeClass: 'bg-primary-50 text-primary-700' },
  { key: 'tieneReferencias',  icon: IconReferencias,  title: 'Tiene referencias',  activeClass: 'bg-primary-50 text-primary-700' },
  { key: 'tieneObservaciones',icon: IconObservaciones,title: 'Tiene observaciones',activeClass: 'bg-primary-50 text-primary-700' },
  { key: 'tieneFirma',        icon: IconFirma,        title: 'Firmado',            activeClass: 'bg-primary-50 text-primary-700' },
];

interface BadgeGroupProps {
  indicadores: IndicadoresDoc;
}

export default function BadgeGroup({ indicadores }: BadgeGroupProps) {
  return (
    <div className="flex gap-0.5">
      {INDICADORES.map(({ key, icon: Icon, title, activeClass }) => (
        <span
          key={key}
          title={title}
          className={[
            'inline-flex items-center justify-center w-5 h-5 rounded',
            indicadores[key] ? activeClass : 'bg-surface-secondary text-text-base/25',
          ].join(' ')}
        >
          <Icon />
        </span>
      ))}
    </div>
  );
}
