import type { TipoReporte } from '../../types/reporte';

interface ReportTypeSelectorProps {
  value: TipoReporte;
  onChange: (tipo: TipoReporte) => void;
  disabled?: boolean;
}

const REPORT_TYPES: { value: TipoReporte; label: string; description: string }[] = [
  { value: 'Correlativo', label: 'Correlativo', description: 'Documentos por rango de correlativos' },
  { value: 'RangoFechas', label: 'Rango de Fechas', description: 'Documentos entre fechas' },
  { value: 'DespachoInterno', label: 'Despacho Interno', description: 'Documentos despachados internamente' },
  { value: 'DiarioMensual', label: 'Diario Mensual', description: 'Resumen diario/mensual de documentos' },
  { value: 'NoRecibidos', label: 'No Recibidos', description: 'Documentos pendientes de recepción' },
];

export default function ReportTypeSelector({ value, onChange, disabled }: ReportTypeSelectorProps) {
  return (
    <div className="flex flex-wrap gap-2" role="radiogroup" aria-label="Tipo de reporte">
      {REPORT_TYPES.map((t) => {
        const isSelected = value === t.value;
        return (
          <button
            key={t.value}
            type="button"
            role="radio"
            aria-checked={isSelected}
            disabled={disabled}
            onClick={() => onChange(t.value)}
              className={[
                'px-4 py-2.5 rounded-lg border text-sm font-medium transition-all duration-150 text-left',
                isSelected
                ? 'border-primary-500 bg-primary-50 text-primary-700 shadow-sm ring-1 ring-primary-500'
                : 'border-border-base bg-surface text-text-base/65 hover:border-border-base hover:bg-surface-secondary',
                disabled ? 'opacity-50 cursor-not-allowed' : 'cursor-pointer',
              ].join(' ')}
            >
              <div className="font-semibold">{t.label}</div>
              <div className="text-xs font-normal text-text-base/45 mt-0.5">{t.description}</div>
            </button>
          );
        })}
    </div>
  );
}
