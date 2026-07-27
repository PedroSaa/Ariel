import { useState, useCallback, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useExpedientesList, useCreateExpediente } from '../hooks/useExpedientes';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Select from '../components/atoms/Select';
import Badge from '../components/atoms/Badge';
import AlertToast from '../components/molecules/AlertToast';
import type { ExpedienteItem, CrearExpedienteRequest } from '../types/expediente';

const ESTADO_OPTIONS = [
  { value: '', label: 'Todos' },
  { value: 'Pendiente', label: 'Pendiente' },
  { value: 'EnProceso', label: 'En Proceso' },
  { value: 'Cerrado', label: 'Cerrado' },
  { value: 'Archivado', label: 'Archivado' },
];

const ESTADO_BADGE_MAP: Record<string, 'warning' | 'success' | 'danger' | 'neutral'> = {
  Pendiente: 'warning',
  EnProceso: 'success',
  Cerrado: 'neutral',
  Archivado: 'neutral',
};

function formatFecha(fecha: string): string {
  return new Date(fecha).toLocaleDateString('es-CL');
}

const COLUMNS: ColumnDef<ExpedienteItem>[] = [
  { key: 'numeroExpediente', header: 'N° Expediente', width: '140px' },
  { key: 'titulo', header: 'Título', truncate: true },
  {
    key: 'estado',
    header: 'Estado',
    width: '110px',
    render: (row) => (
      <Badge variant={ESTADO_BADGE_MAP[row.estado] ?? 'neutral'}>
        {row.estado}
      </Badge>
    ),
  },
  {
    key: 'fechaCreacion',
    header: 'Fecha Creación',
    width: '120px',
    hideBelow: 'sm',
    render: (row) => formatFecha(row.fechaCreacion),
  },
  {
    key: 'totalDocumentos',
    header: 'Docs',
    width: '60px',
    hideBelow: 'sm',
    render: (row) => (
      <span className="inline-flex items-center justify-center w-6 h-6 rounded-full bg-primary-50 text-primary-700 text-xs font-medium">
        {row.totalDocumentos}
      </span>
    ),
  },
];

export default function ExpedientesPage() {
  const navigate = useNavigate();
  const {
    data,
    isLoading,
    isError,
    filtros,
    setFiltros,
    resetFiltros,
    handlePaginaChange,
    handleTamanoPaginaChange,
  } = useExpedientesList();

  const createMutation = useCreateExpediente();
  const [showCreate, setShowCreate] = useState(false);
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  // Create form state
  const [form, setForm] = useState<CrearExpedienteRequest>({
    numeroExpediente: '',
    titulo: '',
    descripcion: '',
  });

  const handleCreate = useCallback(async () => {
    try {
      const result = await createMutation.mutateAsync(form);
      setToast({ type: 'success', message: 'Expediente creado correctamente.' });
      setShowCreate(false);
      setForm({ numeroExpediente: '', titulo: '', descripcion: '' });
      // Navigate to the new expediente
      navigate(`/expedientes/${result.id}`);
    } catch {
      setToast({ type: 'error', message: 'Error al crear el expediente.' });
    }
  }, [form, createMutation, navigate]);

  const handleRowClick = useCallback(
    (row: ExpedienteItem) => {
      navigate(`/expedientes/${row.id}`);
    },
    [navigate],
  );

  const handleSearchChange = useCallback(
    (value: string) => {
      setFiltros({ busqueda: value || undefined });
    },
    [setFiltros],
  );

  const handleEstadoChange = useCallback(
    (value: string) => {
      setFiltros({ estado: value || undefined });
    },
    [setFiltros],
  );

  const columns = useMemo(() => COLUMNS, []);

  return (
    <div className="flex flex-col gap-3">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">Expedientes</h2>
        <Button variant="primary" size="sm" onClick={() => setShowCreate(true)}>
          + Nuevo Expediente
        </Button>
      </div>

      {/* Error */}
      {isError && (
        <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          Error al cargar los expedientes. Por favor recargá la página.
        </div>
      )}

      {/* Filters */}
      <div className="bg-surface border border-border-base rounded p-4">
        <div className="flex flex-wrap gap-3 items-end">
          <div className="flex min-w-0 flex-1 flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Búsqueda</label>
            <Input
              type="text"
              placeholder="Número, título..."
              value={filtros.busqueda ?? ''}
              onChange={(e) => handleSearchChange(e.target.value)}
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Estado</label>
            <Select
              options={ESTADO_OPTIONS}
              value={filtros.estado ?? ''}
              onChange={(e) => handleEstadoChange(e.target.value)}
              className="w-full sm:w-36"
            />
          </div>

          <Button variant="secondary" size="sm" onClick={resetFiltros}>
            Limpiar
          </Button>
        </div>
      </div>

      {/* DataGrid */}
      <DataGrid<ExpedienteItem>
        columns={columns}
        data={data?.items ?? []}
        onRowClick={handleRowClick}
        loading={isLoading}
        emptyMessage="No hay expedientes para los filtros seleccionados."
      />

      {/* Pagination */}
      {data && (
        <Pagination
          pagina={data.pagina}
          totalPaginas={data.totalPaginas}
          totalItems={data.totalItems}
          tamanoPagina={filtros.tamanoPagina}
          onChange={handlePaginaChange}
          onTamanoPaginaChange={handleTamanoPaginaChange}
        />
      )}

      {/* Create Modal */}
      <ModalDialog
        open={showCreate}
        title="Nuevo Expediente"
        onClose={() => setShowCreate(false)}
        size="md"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setShowCreate(false)}>
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={createMutation.isPending}
              onClick={handleCreate}
              disabled={!form.numeroExpediente.trim() || !form.titulo.trim()}
            >
              Crear
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/70">
              Número de Expediente <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Ej: EXP-2024-001"
              value={form.numeroExpediente}
              onChange={(e) =>
                setForm((prev) => ({ ...prev, numeroExpediente: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/70">
              Título <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Título del expediente"
              value={form.titulo}
              onChange={(e) =>
                setForm((prev) => ({ ...prev, titulo: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">
              Descripción (opcional)
            </label>
            <textarea
              rows={3}
              placeholder="Descripción del expediente..."
              value={form.descripcion ?? ''}
              onChange={(e) =>
                setForm((prev) => ({ ...prev, descripcion: e.target.value || undefined }))
              }
              className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </div>
        </div>
      </ModalDialog>

      {toast && (
        <AlertToast
          type={toast.type}
          message={toast.message}
          onClose={() => setToast(null)}
        />
      )}
    </div>
  );
}
