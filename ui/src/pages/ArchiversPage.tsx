import { useState, useCallback, useMemo } from 'react';
import { useArchivadoresList, useCreateArchivador, useRegistrarPrestamo, useRegistrarDevolucion } from '../hooks/useArchivadores';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Select from '../components/atoms/Select';
import Badge from '../components/atoms/Badge';
import AlertToast from '../components/molecules/AlertToast';
import type { ArchiverItem, CrearArchivadorRequest, PrestarRequest } from '../types/archivador';

const ESTADO_OPTIONS = [
  { value: '', label: 'Todos' },
  { value: 'Activo', label: 'Activo' },
  { value: 'EnPrestamo', label: 'En Préstamo' },
  { value: 'Inactivo', label: 'Inactivo' },
];

const ESTADO_BADGE_MAP: Record<string, 'success' | 'warning' | 'neutral'> = {
  Activo: 'success',
  EnPrestamo: 'warning',
  Inactivo: 'neutral',
};

const MES_NOMBRES = [
  '', 'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
  'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre',
];

function codigoArchivador(row: ArchiverItem): string {
  return `${row.anio}-${String(row.mes).padStart(2, '0')}-${row.caja}`;
}

export default function ArchiversPage() {
  const {
    data,
    isLoading,
    isError,
    filtros,
    setFiltros,
    resetFiltros,
    handlePaginaChange,
    handleTamanoPaginaChange,
  } = useArchivadoresList();

  const createMutation = useCreateArchivador();
  const prestarMutation = useRegistrarPrestamo();
  const devolverMutation = useRegistrarDevolucion();

  // Modals
  const [showCreate, setShowCreate] = useState(false);
  const [showPrestar, setShowPrestar] = useState(false);
  const [selectedArchivador, setSelectedArchivador] = useState<ArchiverItem | null>(null);
  const [observacionPrestamo, setObservacionPrestamo] = useState('');
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  // Create form
  const [createForm, setCreateForm] = useState<CrearArchivadorRequest>({
    anio: new Date().getFullYear(),
    mes: 1,
    caja: '',
    descripcion: '',
  });

  const handleCreate = useCallback(async () => {
    try {
      await createMutation.mutateAsync(createForm);
      setToast({ type: 'success', message: 'Archivador creado correctamente.' });
      setShowCreate(false);
      setCreateForm({ anio: new Date().getFullYear(), mes: 1, caja: '', descripcion: '' });
    } catch {
      setToast({ type: 'error', message: 'Error al crear el archivador.' });
    }
  }, [createForm, createMutation]);

  const handleOpenPrestar = useCallback((row: ArchiverItem) => {
    setSelectedArchivador(row);
    setObservacionPrestamo('');
    setShowPrestar(true);
  }, []);

  const handlePrestar = useCallback(async () => {
    if (!selectedArchivador) return;
    try {
      const req: PrestarRequest = observacionPrestamo.trim()
        ? { observacion: observacionPrestamo.trim() }
        : {};
      await prestarMutation.mutateAsync({ id: selectedArchivador.id, req });
      setToast({ type: 'success', message: `Préstamo registrado para ${codigoArchivador(selectedArchivador)}.` });
      setShowPrestar(false);
      setSelectedArchivador(null);
      setObservacionPrestamo('');
    } catch {
      setToast({ type: 'error', message: 'Error al registrar el préstamo.' });
    }
  }, [selectedArchivador, observacionPrestamo, prestarMutation]);

  const handleDevolver = useCallback(
    async (row: ArchiverItem) => {
      if (!window.confirm(`¿Devolver el archivador ${codigoArchivador(row)}?`)) return;
      try {
        await devolverMutation.mutateAsync(row.id);
        setToast({ type: 'success', message: `Archivador ${codigoArchivador(row)} devuelto.` });
      } catch {
        setToast({ type: 'error', message: 'Error al devolver el archivador.' });
      }
    },
    [devolverMutation],
  );

  const handleSearchChange = useCallback(
    (value: string) => setFiltros({ busqueda: value || undefined }),
    [setFiltros],
  );

  const handleEstadoChange = useCallback(
    (value: string) => setFiltros({ estado: value || undefined }),
    [setFiltros],
  );

  // Columns with action handlers captured via closure
  const columns: ColumnDef<ArchiverItem>[] = useMemo(
    () => [
      {
        key: 'codigo',
        header: 'Código',
        width: '150px',
        render: (row) => (
          <span className="font-mono text-xs">{codigoArchivador(row)}</span>
        ),
      },
      { key: 'anio', header: 'Año', width: '70px' },
      {
        key: 'mes',
        header: 'Mes',
        width: '100px',
        render: (row) => MES_NOMBRES[row.mes] ?? String(row.mes),
      },
      { key: 'caja', header: 'Caja', truncate: true },
      {
        key: 'estado',
        header: 'Estado',
        width: '120px',
        render: (row) => (
          <Badge variant={ESTADO_BADGE_MAP[row.estado] ?? 'neutral'}>
            {row.estado === 'EnPrestamo' ? 'En Préstamo' : row.estado}
          </Badge>
        ),
      },
      {
        key: 'tienePrestamoActivo',
        header: 'Préstamo',
        width: '100px',
        render: (row) =>
          row.tienePrestamoActivo ? (
            <Badge variant="warning">Activo</Badge>
          ) : (
            <span className="text-text-base/45 text-xs">—</span>
          ),
      },
      {
        key: 'acciones',
        header: '',
        width: '170px',
        hideBelow: 'md',
        render: (row) => (
          <div className="flex gap-1.5" onClick={(e) => e.stopPropagation()}>
            <Button
              variant="ghost"
              size="sm"
              disabled={row.estado !== 'Activo'}
              onClick={() => handleOpenPrestar(row)}
                className="text-primary-700 hover:text-primary-800 text-xs"
            >
              Prestar
            </Button>
            <Button
              variant="ghost"
              size="sm"
              disabled={!row.tienePrestamoActivo}
              onClick={() => handleDevolver(row)}
              className="text-green-600 hover:text-green-800 text-xs"
            >
              Devolver
            </Button>
          </div>
        ),
      },
    ],
    [handleOpenPrestar, handleDevolver],
  );

  return (
    <div className="flex flex-col gap-3">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">Archivadores</h2>
        <Button variant="primary" size="sm" onClick={() => setShowCreate(true)}>
          + Nuevo Archivador
        </Button>
      </div>

      {/* Error */}
      {isError && (
        <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          Error al cargar los archivadores. Por favor recargá la página.
        </div>
      )}

      {/* Filters */}
      <div className="bg-surface border border-border-base rounded p-4">
        <div className="flex flex-wrap gap-3 items-end">
          <div className="flex min-w-0 flex-1 flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Búsqueda</label>
            <Input
              type="text"
              placeholder="Código, caja, descripción..."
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
      <DataGrid<ArchiverItem>
        columns={columns}
        data={data?.items ?? []}
        loading={isLoading}
        emptyMessage="No hay archivadores para los filtros seleccionados."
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
        title="Nuevo Archivador"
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
              disabled={!createForm.caja.trim()}
            >
              Crear
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <div className="flex gap-4">
            <div className="flex flex-col gap-1 flex-1">
            <label className="text-xs font-medium text-text-base/70">
              Año <span className="text-red-500">*</span>
              </label>
              <Input
                type="number"
                value={createForm.anio}
                onChange={(e) =>
                  setCreateForm((prev) => ({ ...prev, anio: Number(e.target.value) || new Date().getFullYear() }))
                }
              />
            </div>

            <div className="flex flex-col gap-1 flex-1">
            <label className="text-xs font-medium text-text-base/70">
              Mes <span className="text-red-500">*</span>
              </label>
              <select
                value={createForm.mes}
                onChange={(e) =>
                  setCreateForm((prev) => ({ ...prev, mes: Number(e.target.value) }))
                }
                className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
              >
                {MES_NOMBRES.slice(1).map((nombre, i) => (
                  <option key={i + 1} value={i + 1}>
                    {nombre}
                  </option>
                ))}
              </select>
            </div>
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/70">
              Caja <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Ej: A, B-1, 2024-Q1"
              value={createForm.caja}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, caja: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">
              Descripción (opcional)
            </label>
            <textarea
              rows={3}
              placeholder="Descripción del archivador..."
              value={createForm.descripcion ?? ''}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, descripcion: e.target.value || undefined }))
              }
              className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </div>
        </div>
      </ModalDialog>

      {/* Prestar Modal */}
      <ModalDialog
        open={showPrestar}
        title={`Prestar Archivador ${selectedArchivador ? codigoArchivador(selectedArchivador) : ''}`}
        onClose={() => {
          setShowPrestar(false);
          setSelectedArchivador(null);
          setObservacionPrestamo('');
        }}
        size="sm"
        footer={
          <>
            <Button
              variant="secondary"
              size="sm"
              onClick={() => {
                setShowPrestar(false);
                setSelectedArchivador(null);
                setObservacionPrestamo('');
              }}
            >
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={prestarMutation.isPending}
              onClick={handlePrestar}
            >
              Confirmar Préstamo
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <p className="text-sm text-text-base/65">
            Se registrará un préstamo a tu nombre para este archivador.
          </p>

          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">
              Observación (opcional)
            </label>
            <textarea
              rows={2}
              placeholder="Motivo del préstamo..."
              value={observacionPrestamo}
              onChange={(e) => setObservacionPrestamo(e.target.value)}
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
