import { useCallback, useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import FilterPanel from '../components/organisms/FilterPanel';
import ActionBar from '../components/organisms/ActionBar';
import Pagination from '../components/molecules/Pagination';
import Badge from '../components/atoms/Badge';
import Button from '../components/atoms/Button';
import Select from '../components/atoms/Select';
import Spinner from '../components/atoms/Spinner';
import AlertToast from '../components/molecules/AlertToast';
import { useAuth } from '../contexts/AuthContext';
import { useOirsOficina } from '../hooks/useOirs';
import type { FiltrosBandeja } from '../types/bandeja';
import type { EstadoOirs, OirsListItemDto } from '../types/oirs';

const ESTADO_OPTIONS: { value: EstadoOirs | ''; label: string }[] = [
  { value: '', label: 'Todos los estados' },
  { value: 'Recibido', label: 'Recibido' },
  { value: 'EnGestion', label: 'En gestión' },
  { value: 'Derivado', label: 'Derivado' },
  { value: 'Respondido', label: 'Respondido' },
  { value: 'Cerrado', label: 'Cerrado' },
];

const ESTADO_VARIANT: Record<string, 'success' | 'warning' | 'danger' | 'info' | 'neutral' | 'default'> = {
  Recibido: 'neutral',
  EnGestion: 'warning',
  Derivado: 'info',
  Respondido: 'default',
  Cerrado: 'success',
};

function formatDate(value?: string | null) {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString('es-CL');
}

function buildOirsSearchTerm(filters: Partial<FiltrosBandeja>) {
  return [filters.busqueda, filters.materia, filters.numero, filters.correlativo?.toString(), filters.destinoInterno]
    .filter((value): value is string => Boolean(value && value.trim()))
    .join(' ')
    .trim() || undefined;
}

export default function OirsOficinaPage() {
  const navigate = useNavigate();
  const { state } = useAuth();
  const { data, isLoading, isError, filters, setFilters, resetFilters, setPage, setPageSize } = useOirsOficina();
  const [selectedIds, setSelectedIds] = useState<string[]>([]);
  const [toast, setToast] = useState<{ type: 'success' | 'error' | 'info' | 'warning'; message: string } | null>(null);
  const [panelFilters, setPanelFilters] = useState<FiltrosBandeja>({
    fechaDesde: undefined,
    fechaHasta: undefined,
    busqueda: filters.q,
    destinoInterno: filters.unidadDestinoId,
    pagina: filters.page,
    tamanoPagina: filters.pageSize,
  });

  useEffect(() => {
    setPanelFilters((current) => {
      const next: FiltrosBandeja = {
        ...current,
        busqueda: filters.q,
        destinoInterno: filters.unidadDestinoId,
      };

      if (current.busqueda === next.busqueda && current.destinoInterno === next.destinoInterno) {
        return current;
      }

      return next;
    });
  }, [filters.q, filters.unidadDestinoId]);

  const handlePanelChange = useCallback((partial: Partial<FiltrosBandeja>) => {
    setPanelFilters((current) => ({ ...current, ...partial }));
  }, []);

  const handlePanelReset = useCallback(() => {
    setPanelFilters({
      fechaDesde: undefined,
      fechaHasta: undefined,
      busqueda: undefined,
      pagina: 1,
      tamanoPagina: 20,
    });
    setSelectedIds([]);
    resetFilters();
  }, [resetFilters]);

  useEffect(() => {
    setFilters({
      q: buildOirsSearchTerm(panelFilters),
      unidadDestinoId: panelFilters.destinoInterno,
    });
  }, [panelFilters, setFilters]);

  const handleAction = useCallback((accion: string, ids: string[]) => {
    if (ids.length === 0) return;
    setToast({
      type: 'info',
      message: `Acción ${accion} preparada para ${ids.length} caso${ids.length > 1 ? 's' : ''}.`,
    });
  }, []);

  const columns: ColumnDef<OirsListItemDto>[] = useMemo(
    () => [
      { key: 'codigoSeguimiento', header: 'Código', width: '150px', render: (row) => <span className="font-mono text-xs">{row.codigoSeguimiento}</span> },
      { key: 'solicitanteNombre', header: 'Solicitante', width: '180px', truncate: true },
      { key: 'materia', header: 'Materia', truncate: true },
      { key: 'unidadDestino', header: 'Unidad destino', width: '180px', truncate: true, render: (row) => row.unidadDestino ?? '—' },
      { key: 'estado', header: 'Estado', width: '120px', render: (row) => <Badge variant={ESTADO_VARIANT[row.estado] ?? 'neutral'}>{row.estado}</Badge> },
      { key: 'creadoEn', header: 'Creado', width: '120px', render: (row) => formatDate(row.creadoEn) },
      {
        key: 'acciones',
        header: '',
        width: '110px',
        render: (row) => (
          <Button variant="ghost" size="sm" onClick={(e) => { e.stopPropagation(); navigate(`/oirs/${row.id}`); }}>
            Abrir
          </Button>
        ),
      },
    ],
    [navigate],
  );

  const handleRowClick = useCallback((row: OirsListItemDto) => navigate(`/oirs/${row.id}`), [navigate]);

  return (
    <div className="space-y-4">
      <div>
        <h2 className="text-lg font-semibold text-text-base">OIRS · Oficina</h2>
        <p className="text-sm text-text-base/55">Bandeja interna para derivación, respuesta y cierre.</p>
      </div>

      {isError && (
        <div className="rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          Error al cargar la bandeja de oficina.
        </div>
      )}

      <FilterPanel
        mode="bandeja"
        filtros={panelFilters}
        onChange={handlePanelChange}
        onReset={handlePanelReset}
      />

      <div className="rounded border border-border-base bg-surface p-4 space-y-4">
        <div className="grid gap-3 md:grid-cols-4">
          <Select
            options={ESTADO_OPTIONS}
            value={filters.estado ?? ''}
            onChange={(e) => setFilters({ estado: (e.target.value || undefined) as EstadoOirs | undefined })}
          />
          <div className="flex items-center justify-end md:col-span-3">
            <Button variant="ghost" size="sm" onClick={handlePanelReset}>Limpiar filtros</Button>
          </div>
        </div>

        <ActionBar selectedIds={selectedIds} onAction={handleAction} permissions={state.user?.permissions} userRole={state.user?.rol} />
      </div>

      {isLoading ? (
        <div className="flex justify-center py-12"><Spinner size="lg" /></div>
      ) : (
        <DataGrid
          columns={columns}
          data={data?.items ?? []}
          emptyMessage="No hay solicitudes en la oficina para los filtros seleccionados."
          selectedIds={selectedIds}
          onSelectRow={(id, checked) => {
            setSelectedIds((current) => (
              checked ? Array.from(new Set([...current, id])) : current.filter((selectedId) => selectedId !== id)
            ));
          }}
          onSelectAll={(checked) => {
            setSelectedIds(checked ? (data?.items ?? []).map((row) => row.id) : []);
          }}
          onRowClick={handleRowClick}
        />
      )}

      {data && (
        <Pagination
          pagina={data.page}
          totalPaginas={data.totalPages}
          totalItems={data.totalCount}
          tamanoPagina={filters.pageSize}
          onChange={setPage}
          onTamanoPaginaChange={setPageSize}
        />
      )}

      {toast && <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />}
    </div>
  );
}
