import { useState } from 'react';
import Input from '../atoms/Input';
import Select from '../atoms/Select';
import Button from '../atoms/Button';
import type { FiltrosBandeja, TipoFormato, EstadoDocumento } from '../../types/bandeja';
import type { DocumentoSearchFilters } from '../../types/search';

const FORMATO_OPTIONS = [
  { value: 'REC', label: 'REC — Recibido' },
  { value: 'PAR', label: 'PAR — Parte' },
  { value: 'MEM', label: 'MEM — Memorándum' },
  { value: 'DES', label: 'DES — Decreto' },
  { value: 'CIR', label: 'CIR — Circular' },
  { value: 'INF', label: 'INF — Informe' },
  { value: 'OFI', label: 'OFI — Oficio' },
  { value: 'RES', label: 'RES — Resolución' },
  { value: 'ORD', label: 'ORD — Orden' },
  { value: 'CAR', label: 'CAR — Carta' },
];

const ESTADO_OPTIONS: { value: EstadoDocumento; label: string }[] = [
  { value: 'Pendiente', label: 'Pendiente' },
  { value: 'Recibido', label: 'Recibido' },
  { value: 'EnProceso', label: 'En Proceso' },
  { value: 'Firmado', label: 'Firmado' },
  { value: 'Despachado', label: 'Despachado' },
  { value: 'Archivado', label: 'Archivado' },
  { value: 'Anulado', label: 'Anulado' },
  { value: 'Cerrado', label: 'Cerrado' },
];

type FilterPanelFilters = FiltrosBandeja | DocumentoSearchFilters;

interface FilterPanelBaseProps {
  onChange: (filtros: Partial<FilterPanelFilters>) => void;
  onReset: () => void;
}

interface BandejaModeProps extends FilterPanelBaseProps {
  mode: 'bandeja';
  filtros: FiltrosBandeja;
}

interface SearchModeProps extends FilterPanelBaseProps {
  mode: 'search';
  filtros: DocumentoSearchFilters;
}

type FilterPanelProps = BandejaModeProps | SearchModeProps;

export default function FilterPanel(props: FilterPanelProps) {
  const { filtros, onChange, onReset, mode } = props;
  const [expanded, setExpanded] = useState(false);

  const isSearch = mode === 'search';
  const searchFiltros = isSearch ? (filtros as DocumentoSearchFilters) : null;
  const bandejaFiltros = !isSearch ? (filtros as FiltrosBandeja) : null;

  const busquedaVal = isSearch ? searchFiltros!.busqueda : bandejaFiltros!.busqueda;
  const materiaVal = isSearch ? searchFiltros!.materia : bandejaFiltros!.materia;
  const formatoVal = isSearch ? searchFiltros!.formato : bandejaFiltros!.formato;

  return (
    <div className="space-y-3 rounded border border-border-base bg-surface p-4">
      {/* Filtros básicos */}
      <div className="flex flex-wrap gap-3 items-end">
        <div className="flex flex-col gap-1">
          <label className="text-xs font-medium text-text-base/65">Desde</label>
          <Input
            type="date"
            value={filtros.fechaDesde ?? ''}
            onChange={(e) => onChange({ fechaDesde: e.target.value || undefined })}
            className="w-full sm:w-36"
          />
        </div>

        <div className="flex flex-col gap-1">
          <label className="text-xs font-medium text-text-base/65">Hasta</label>
          <Input
            type="date"
            value={filtros.fechaHasta ?? ''}
            onChange={(e) => onChange({ fechaHasta: e.target.value || undefined })}
            className="w-full sm:w-36"
          />
        </div>

        <div className="flex min-w-0 flex-1 flex-col gap-1">
          <label className="text-xs font-medium text-text-base/65">Búsqueda</label>
          <Input
            type="text"
            placeholder="Materia, remitente, número..."
            value={busquedaVal ?? ''}
            onChange={(e) => onChange({ busqueda: e.target.value || undefined })}
          />
        </div>

        <Button
          variant="ghost"
          size="sm"
          onClick={() => setExpanded((v) => !v)}
          aria-expanded={expanded}
        >
          {expanded ? '− Menos filtros' : '+ Más filtros'}
        </Button>

        <Button variant="secondary" size="sm" onClick={onReset}>
          Limpiar
        </Button>
      </div>

      {/* Filtros adicionales */}
      {expanded && (
        <div className="flex flex-wrap items-end gap-3 border-t border-border-base pt-3">
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Formato</label>
            <Select
              options={FORMATO_OPTIONS}
              placeholder="Todos"
              value={(formatoVal ?? '') as string}
              onChange={(e) => onChange({ formato: (e.target.value as TipoFormato) || undefined })}
              className="w-full sm:w-44"
            />
          </div>

          {!isSearch && (
            <>
              <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Número</label>
                <Input
                  type="text"
                  placeholder="N° externo"
                  value={bandejaFiltros!.numero ?? ''}
                  onChange={(e) => onChange({ numero: e.target.value || undefined })}
                  className="w-full sm:w-32"
                />
              </div>

              <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Correlativo</label>
                <Input
                  type="number"
                  placeholder="Correlativo"
                  value={bandejaFiltros!.correlativo ?? ''}
                  onChange={(e) =>
                    onChange({ correlativo: e.target.value ? Number(e.target.value) : undefined })
                  }
                  className="w-full sm:w-28"
                />
              </div>
            </>
          )}

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Materia</label>
            <Input
              type="text"
              placeholder="Asunto"
              value={materiaVal ?? ''}
              onChange={(e) => onChange({ materia: e.target.value || undefined })}
              className="w-full sm:w-44"
            />
          </div>

          {!isSearch && (
            <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Destino Interno</label>
              <Input
                type="text"
                placeholder="Departamento / usuario"
                value={bandejaFiltros!.destinoInterno ?? ''}
                onChange={(e) => onChange({ destinoInterno: e.target.value || undefined })}
                className="w-full sm:w-44"
              />
            </div>
          )}

          {isSearch && (
            <>
              <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Remitente</label>
                <Input
                  type="text"
                  placeholder="Nombre remitente"
                  value={searchFiltros!.remitente ?? ''}
                  onChange={(e) => onChange({ remitente: e.target.value || undefined })}
                  className="w-full sm:w-44"
                />
              </div>

              <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Estado</label>
                <Select
                  options={ESTADO_OPTIONS}
                  placeholder="Todos"
                  value={searchFiltros!.estado ?? ''}
                  onChange={(e) => onChange({ estado: (e.target.value as EstadoDocumento) || undefined })}
                  className="w-full sm:w-44"
                />
              </div>

              <div className="flex flex-col gap-1">
                <label className="text-xs font-medium text-text-base/65">Departamento</label>
                <Input
                  type="text"
                  placeholder="Departamento"
                  value={searchFiltros!.departamento ?? ''}
                  onChange={(e) => onChange({ departamento: e.target.value || undefined })}
                  className="w-full sm:w-44"
                />
              </div>
            </>
          )}
        </div>
      )}
    </div>
  );
}
