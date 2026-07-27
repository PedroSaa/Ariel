import type { SubBandeja } from '../../types/bandeja';

interface Tab {
  key: SubBandeja;
  label: string;
}

const TABS: Tab[] = [
  { key: 'principal', label: 'Principal' },
  { key: 'docdigital', label: 'DocDigital del Gob.' },
  { key: 'email', label: 'Email' },
  { key: 'facturas', label: 'Facturas' },
  { key: 'oc', label: 'Órdenes de Compra' },
];

interface InboxPanelProps {
  active: SubBandeja;
  onChange: (sub: SubBandeja) => void;
  counts?: Partial<Record<SubBandeja, number>>;
}

export default function InboxPanel({ active, onChange, counts }: InboxPanelProps) {
  return (
    <div className="flex border-b border-border-base bg-surface" role="tablist" aria-label="Subbandejas">
      {TABS.map((tab) => {
        const count = counts?.[tab.key];
        const isActive = tab.key === active;
        return (
          <button
            key={tab.key}
            type="button"
            onClick={() => onChange(tab.key)}
            className={[
              'flex items-center gap-1.5 whitespace-nowrap border-b-2 px-4 py-2.5 text-sm font-medium transition-colors -mb-px',
              isActive
                ? 'border-primary-600 text-primary-700'
                : 'border-transparent text-text-base/55 hover:border-border-base hover:text-text-base',
            ].join(' ')}
            aria-selected={isActive}
            role="tab"
          >
            {tab.label}
            {count !== undefined && count > 0 && (
              <span
                className={[
                  'inline-flex items-center justify-center rounded-full px-1.5 py-0.5 text-xs font-semibold leading-none',
                  isActive ? 'bg-primary-100 text-primary-700' : 'bg-surface-secondary text-text-base/65',
                ].join(' ')}
              >
                {count}
              </span>
            )}
          </button>
        );
      })}
    </div>
  );
}
