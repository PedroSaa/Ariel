import { useMemo } from 'react';
import type { ReactNode } from 'react';
import type { BandejaItem, FiltrosBandeja, PaginatedBandeja, SubBandeja, AccionBandeja } from '../../types/bandeja';
import InboxPanel from '../organisms/InboxPanel';
import FilterPanel from '../organisms/FilterPanel';
import ActionBar from '../organisms/ActionBar';
import DataGrid, { EstadoBadge, type ColumnDef } from '../organisms/DataGrid';
import Pagination from '../molecules/Pagination';
import BadgeGroup from '../molecules/BadgeGroup';
import Badge from '../atoms/Badge';

interface InboxTemplateProps {
  data: PaginatedBandeja | undefined;
  loading: boolean;
  filtros: FiltrosBandeja;
  subBandeja: SubBandeja;
  selectedIds: string[];
  userPermissions?: readonly string[] | null;
  userRole?: string | null;
  onFiltrosChange: (f: Partial<FiltrosBandeja>) => void;
  onFiltrosReset: () => void;
  onSubBandejaChange: (sub: SubBandeja) => void;
  onSelectRow: (id: string, checked: boolean) => void;
  onSelectAll: (checked: boolean) => void;
  onRowClick: (row: BandejaItem) => void;
  onPaginaChange: (pagina: number) => void;
  onTamanoPaginaChange: (tamano: number) => void;
  onAction: (accion: AccionBandeja, ids: string[]) => void;
  expandedId?: string | null;
  renderExpanded?: (row: BandejaItem) => ReactNode;
}

function buildColumns(expandedId: string | null | undefined): ColumnDef<BandejaItem>[] {
  return [
    { key: 'correlativo', header: 'N°', width: '70px' },
    {
      key: 'fecha',
      header: 'Fecha',
      width: '95px',
      hideBelow: 'sm',
      render: (row) => new Date(row.fecha).toLocaleDateString('es-CL'),
    },
    {
      key: 'formato',
      header: 'Fmt',
      width: '60px',
      hideBelow: 'sm',
      render: (row) => <Badge variant="neutral">{row.formato}</Badge>,
    },
    { key: 'numero', header: 'Número', width: '110px', hideBelow: 'md' },
    { key: 'remitente', header: 'Remitente', width: '160px', hideBelow: 'md', truncate: true },
    { key: 'materia', header: 'Materia', truncate: true },
    {
      key: 'estado',
      header: 'Estado',
      width: '100px',
      render: (row) => <EstadoBadge estado={row.estado} />,
    },
    {
      key: 'indicadores',
      header: '',
      width: '140px',
      hideBelow: 'sm',
      render: (row) => (
        <div className="flex items-center justify-between gap-1">
          <BadgeGroup indicadores={row.indicadores} />
          <svg
            viewBox="0 0 16 16"
            fill="none"
            stroke="currentColor"
            strokeWidth={2}
            className={[
              'w-3.5 h-3.5 flex-shrink-0 transition-transform duration-150',
              expandedId === row.id ? 'rotate-90 text-blue-600' : 'text-gray-300',
            ].join(' ')}
          >
            <path d="M6 4l4 4-4 4" strokeLinecap="round" strokeLinejoin="round" />
          </svg>
        </div>
      ),
    },
  ];
}

export default function InboxTemplate({
  data,
  loading,
  filtros,
  subBandeja,
  selectedIds,
  userPermissions,
  userRole,
  onFiltrosChange,
  onFiltrosReset,
  onSubBandejaChange,
  onSelectRow,
  onSelectAll,
  onRowClick,
  onPaginaChange,
  onTamanoPaginaChange,
  onAction,
  expandedId,
  renderExpanded,
}: InboxTemplateProps) {
  const columns = useMemo(() => buildColumns(expandedId), [expandedId]);

  return (
    <div className="flex flex-col gap-3">
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-gray-800">Bandeja de Entrada</h2>
      </div>

      <InboxPanel active={subBandeja} onChange={onSubBandejaChange} />

      <FilterPanel mode="bandeja" filtros={filtros} onChange={onFiltrosChange} onReset={onFiltrosReset} />

      <ActionBar selectedIds={selectedIds} onAction={onAction} permissions={userPermissions} userRole={userRole} />

      <DataGrid<BandejaItem>
        columns={columns}
        data={data?.items ?? []}
        selectedIds={selectedIds}
        onSelectRow={onSelectRow}
        onSelectAll={onSelectAll}
        onRowClick={onRowClick}
        loading={loading}
        emptyMessage="No hay documentos en esta bandeja para los filtros seleccionados."
        expandedId={expandedId}
        renderExpanded={renderExpanded}
        rowClassName={(row) => row.estado === 'Pendiente' ? 'font-bold' : ''}
      />

      {data && (
        <Pagination
          pagina={data.pagina}
          totalPaginas={data.totalPaginas}
          totalItems={data.totalItems}
          tamanoPagina={filtros.tamanoPagina}
          onChange={onPaginaChange}
          onTamanoPaginaChange={onTamanoPaginaChange}
        />
      )}
    </div>
  );
}
