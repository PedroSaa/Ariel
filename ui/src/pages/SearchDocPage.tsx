import { useMemo, useCallback, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useSearchDocuments } from '../hooks/useSearchDocuments';
import FilterPanel from '../components/organisms/FilterPanel';
import DataGrid, { EstadoBadge, type ColumnDef } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import DropdownMenu, { type DropdownMenuItem } from '../components/molecules/DropdownMenu';
import Badge from '../components/atoms/Badge';
import BadgeGroup from '../components/molecules/BadgeGroup';
import { exportDocumentos, downloadFile } from '../lib/api/documentos';
import type { DocumentoSearchItem } from '../types/search';

function buildColumns(): ColumnDef<DocumentoSearchItem>[] {
  return [
    { key: 'correlativo', header: 'N\u00B0', width: '70px', sortable: true },
    {
      key: 'fecha',
      header: 'Fecha',
      width: '95px',
      hideBelow: 'sm',
      sortable: true,
      render: (row) => new Date(row.fecha).toLocaleDateString('es-CL'),
    },
    {
      key: 'formato',
      header: 'Fmt',
      width: '60px',
      hideBelow: 'sm',
      sortable: true,
      render: (row) => <Badge variant="neutral">{row.formato}</Badge>,
    },
    { key: 'numero', header: 'N\u00FAmero', width: '110px', hideBelow: 'md', sortable: true },
    { key: 'remitente', header: 'Remitente', width: '160px', hideBelow: 'md', truncate: true, sortable: true },
    { key: 'materia', header: 'Materia', truncate: true },
    {
      key: 'estado',
      header: 'Estado',
      width: '100px',
      sortable: true,
      render: (row) => <EstadoBadge estado={row.estado} />,
    },
    {
      key: 'indicadores',
      header: '',
      width: '140px',
      hideBelow: 'sm',
      render: (row) => <BadgeGroup indicadores={row.indicadores} />,
    },
  ];
}

export default function SearchDocPage() {
  const navigate = useNavigate();
  const search = useSearchDocuments();
  const columns = useMemo(() => buildColumns(), []);
  const [exportState, setExportState] = useState<'idle' | 'loading' | 'success' | 'error'>('idle');

  const totalItems = search.data?.totalItems ?? 0;
  const items = search.data?.items ?? [];

  const handleRowClick = useCallback(
    (row: DocumentoSearchItem) => {
      navigate(`/documentos/${row.id}`);
    },
    [navigate],
  );

  const handleExport = useCallback(
    async (format: 'xlsx' | 'pdf') => {
      setExportState('loading');
      try {
        const blob = await exportDocumentos(format, search.filtros);
        const ext = format === 'xlsx' ? 'xlsx' : 'pdf';
        const timestamp = new Date().toISOString().slice(0, 10);
        downloadFile(blob, `documentos_${timestamp}.${ext}`);
        setExportState('success');
        setTimeout(() => setExportState('idle'), 3000);
      } catch {
        setExportState('error');
      }
    },
    [search.filtros],
  );

  const handleRetry = useCallback(() => setExportState('idle'), []);

  const exportMenuItems: DropdownMenuItem[] = useMemo(
    () => [
      {
        label: 'Excel (.xlsx)',
        onClick: () => handleExport('xlsx'),
        disabled: exportState === 'loading',
      },
      {
        label: 'PDF',
        onClick: () => handleExport('pdf'),
        disabled: exportState === 'loading',
      },
    ],
    [handleExport, exportState],
  );

  return (
    <div className="flex flex-col gap-3">
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">Consulta de Documentos</h2>
        <div className="flex items-center gap-3">
          <DropdownMenu
            trigger={
              <button
                type="button"
                disabled={exportState === 'loading'}
                className={[
                  'inline-flex items-center gap-1.5 rounded px-3 py-1.5 text-sm font-medium transition-colors',
                  exportState === 'loading'
                    ? 'cursor-not-allowed bg-surface-secondary text-text-base/45'
                    : 'bg-primary-600 text-white hover:bg-primary-700',
                ].join(' ')}
              >
                {exportState === 'loading' ? (
                  <>
                    <svg className="h-4 w-4 animate-spin" viewBox="0 0 24 24" fill="none">
                      <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4" />
                      <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z" />
                    </svg>
                    Exportando...
                  </>
                ) : (
                  <>
                    <svg className="h-4 w-4" viewBox="0 0 20 20" fill="currentColor">
                      <path fillRule="evenodd" d="M3 17a1 1 0 011-1h12a1 1 0 110 2H4a1 1 0 01-1-1zm3.293-7.707a1 1 0 011.414 0L9 10.586V3a1 1 0 112 0v7.586l1.293-1.293a1 1 0 111.414 1.414l-3 3a1 1 0 01-1.414 0l-3-3a1 1 0 010-1.414z" clipRule="evenodd" />
                    </svg>
                    Exportar
                  </>
                )}
              </button>
            }
            items={exportMenuItems}
          />
          {!search.isLoading && (
            <span className="text-sm text-text-base/65">
              {totalItems} documento{totalItems !== 1 ? 's' : ''} encontrado{totalItems !== 1 ? 's' : ''}
            </span>
          )}
        </div>
      </div>

      {exportState === 'success' && (
        <div className="rounded border border-border-base bg-surface-secondary px-4 py-2 text-sm text-text-base">
          Descarga iniciada. El archivo se est\u00E1 descargando.
        </div>
      )}
      {exportState === 'error' && (
        <div className="flex items-center justify-between rounded border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base">
          <span>Error al exportar. Por favor intent\u00E1 de nuevo.</span>
          <button
            type="button"
            onClick={handleRetry}
            className="ml-4 rounded bg-primary-100 px-2 py-1 text-xs font-medium text-primary-700 transition-colors hover:bg-primary-200"
          >
            Reintentar
          </button>
        </div>
      )}
      <FilterPanel
        mode="search"
        filtros={search.filtros}
        onChange={search.setFiltros}
        onReset={search.resetFiltros}
      />

      <DataGrid<DocumentoSearchItem>
        columns={columns}
        data={items}
        loading={search.isLoading}
        emptyMessage="No se encontraron documentos para los filtros seleccionados."
        onRowClick={handleRowClick}
        sortColumn={search.sort?.column}
        sortDirection={search.sort?.direction ?? null}
        onSort={search.handleSort}
      />

      {search.data && totalItems > 0 && (
        <Pagination
          pagina={search.data.pagina}
          totalPaginas={search.data.totalPaginas}
          totalItems={search.data.totalItems}
          tamanoPagina={search.filtros.tamanoPagina}
          onChange={search.setPagina}
          onTamanoPaginaChange={search.setTamanoPagina}
        />
      )}

      {search.isError && (
        <div className="rounded border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base">
          Error al buscar documentos. Por favor intent\u00E1 de nuevo.
        </div>
      )}
    </div>
  );
}
