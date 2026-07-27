import { useState, useCallback, useMemo } from 'react';
import {
  useProveedoresList,
  useCrearProveedor,
  useActualizarProveedor,
  useToggleProveedor,
  useVerificarChileProveedor,
} from '../hooks/useProveedores';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Badge from '../components/atoms/Badge';
import AlertToast from '../components/molecules/AlertToast';
import type {
  ProveedorListItem,
  ProveedorDto,
  ProveedorFormValues,
} from '../types/proveedor';

// ─── Form defaults ──────────────────────────────────────────────────────────

const EMPTY_FORM: ProveedorFormValues = {
  rut: '',
  nombre: '',
  giro: '',
  direccion: '',
  telefono: '',
  email: '',
  contacto: '',
};

function proveedorToForm(p: ProveedorDto): ProveedorFormValues {
  return {
    rut: p.rut,
    nombre: p.nombre,
    giro: p.giro,
    direccion: p.direccion ?? '',
    telefono: p.telefono ?? '',
    email: p.email ?? '',
    contacto: p.contacto ?? '',
  };
}

// ─── Page ───────────────────────────────────────────────────────────────────

export default function ProveedoresPage() {
  const {
    data,
    isLoading,
    isError,
    filtros,
    setFiltros,
    resetFiltros,
    handlePaginaChange,
    handleTamanoPaginaChange,
    toggleInactivos,
  } = useProveedoresList();

  const createMutation = useCrearProveedor();
  const updateMutation = useActualizarProveedor();
  const { activate, deactivate } = useToggleProveedor();
  const verificarMutation = useVerificarChileProveedor();

  // ─── Modals ────────────────────────────────────────────────────────────
  const [showCreate, setShowCreate] = useState(false);
  const [showEdit, setShowEdit] = useState(false);
  const [editTarget, setEditTarget] = useState<ProveedorDto | null>(null);
  const [form, setForm] = useState<ProveedorFormValues>(EMPTY_FORM);
  const [verificarRutCheck, setVerificarRutCheck] = useState(false);
  const [toast, setToast] = useState<{
    type: 'success' | 'error';
    message: string;
  } | null>(null);

  // ─── ChileProveedor verification state ─────────────────────────────────
  const [verificandoRut, setVerificandoRut] = useState(false);
  const [cpResult, setCpResult] = useState<{
    encontrado: boolean;
    mensaje: string;
  } | null>(null);

  // ─── Handlers: create ──────────────────────────────────────────────────
  const openCreate = useCallback(() => {
    setForm(EMPTY_FORM);
    setVerificarRutCheck(false);
    setCpResult(null);
    setShowCreate(true);
  }, []);

  const handleCreate = useCallback(async () => {
    try {
      await createMutation.mutateAsync({
        rut: form.rut,
        nombre: form.nombre,
        giro: form.giro,
        direccion: form.direccion || undefined,
        telefono: form.telefono || undefined,
        email: form.email || undefined,
        contacto: form.contacto || undefined,
        verificarChileProveedor: verificarRutCheck,
      });
      setToast({ type: 'success', message: 'Proveedor creado correctamente.' });
      setShowCreate(false);
    } catch {
      setToast({ type: 'error', message: 'Error al crear el proveedor.' });
    }
  }, [form, verificarRutCheck, createMutation]);

  // ─── Handlers: edit ────────────────────────────────────────────────────
  const openEdit = useCallback((p: ProveedorDto) => {
    setEditTarget(p);
    setForm(proveedorToForm(p));
    setCpResult(null);
    setShowEdit(true);
  }, []);

  const handleUpdate = useCallback(async () => {
    if (!editTarget) return;
    try {
      await updateMutation.mutateAsync({
        id: editTarget.id,
        req: {
          nombre: form.nombre,
          giro: form.giro,
          direccion: form.direccion || undefined,
          telefono: form.telefono || undefined,
          email: form.email || undefined,
          contacto: form.contacto || undefined,
        },
      });
      setToast({
        type: 'success',
        message: 'Proveedor actualizado correctamente.',
      });
      setShowEdit(false);
    } catch {
      setToast({ type: 'error', message: 'Error al actualizar el proveedor.' });
    }
  }, [editTarget, form, updateMutation]);

  // ─── Handlers: toggle ──────────────────────────────────────────────────
  const handleActivate = useCallback(
    async (row: ProveedorListItem) => {
      try {
        await activate.mutateAsync(row.id);
        setToast({
          type: 'success',
          message: `Proveedor ${row.nombre} activado.`,
        });
      } catch {
        setToast({ type: 'error', message: 'Error al activar el proveedor.' });
      }
    },
    [activate],
  );

  const handleDeactivate = useCallback(
    async (row: ProveedorListItem) => {
      if (!window.confirm(`¿Desactivar al proveedor ${row.nombre}?`)) return;
      try {
        await deactivate.mutateAsync(row.id);
        setToast({
          type: 'success',
          message: `Proveedor ${row.nombre} desactivado.`,
        });
      } catch {
        setToast({
          type: 'error',
          message: 'Error al desactivar el proveedor.',
        });
      }
    },
    [deactivate],
  );

  // ─── Handlers: ChileProveedor check ────────────────────────────────────
  const handleVerificarChileProveedor = useCallback(async () => {
    if (!form.rut.trim()) {
      setCpResult({ encontrado: false, mensaje: 'Ingrese un RUT para verificar.' });
      return;
    }
    setVerificandoRut(true);
    setCpResult(null);
    try {
      const result = await verificarMutation.mutateAsync({ rut: form.rut });
      if (result.encontrado) {
        const nuevaRazon = result.razonSocial ?? '';
        const nuevoGiro = result.giro ?? '';
        const nuevaDir = result.direccion ?? '';

        setForm((prev) => ({
          ...prev,
          nombre: nuevaRazon || prev.nombre,
          giro: nuevoGiro || prev.giro,
          direccion: nuevaDir || prev.direccion,
        }));

        setCpResult({
          encontrado: true,
          mensaje: 'Proveedor encontrado en ChileProveedor. Datos auto-completados.',
        });
      } else {
        setCpResult({
          encontrado: false,
          mensaje: result.advertencia ?? 'No encontrado en ChileProveedor.',
        });
      }
    } catch {
      setCpResult({
        encontrado: false,
        mensaje: 'ChileProveedor no disponible.',
      });
    } finally {
      setVerificandoRut(false);
    }
  }, [form.rut, verificarMutation]);

  // ─── Handlers: filters ─────────────────────────────────────────────────
  const handleSearchChange = useCallback(
    (value: string) => setFiltros({ search: value || undefined }),
    [setFiltros],
  );

  // ─── Columns ───────────────────────────────────────────────────────────
  const columns: ColumnDef<ProveedorListItem>[] = useMemo(
    () => [
      {
        key: 'rut',
        header: 'RUT',
        width: '130px',
        render: (row) => (
          <span className="font-mono text-xs">{row.rut}</span>
        ),
      },
      { key: 'nombre', header: 'Nombre', truncate: true },
      { key: 'giro', header: 'Giro', truncate: true },
      {
        key: 'estado',
        header: 'Estado',
        width: '100px',
        render: (row) => (
          <Badge variant={row.estado === 'Activo' ? 'success' : 'neutral'}>
            {row.estado}
          </Badge>
        ),
      },
      {
        key: 'acciones',
        header: '',
        width: '220px',
        render: (row) => (
          <div
            className="flex gap-1.5"
            onClick={(e) => e.stopPropagation()}
          >
            <Button
              variant="ghost"
              size="sm"
              onClick={() => openEdit(row as unknown as ProveedorDto)}
                className="text-primary-700 hover:text-primary-800 text-xs"
            >
              Editar
            </Button>
            {row.estado === 'Activo' ? (
              <Button
                variant="ghost"
                size="sm"
                onClick={() => handleDeactivate(row)}
                className="text-amber-600 hover:text-amber-800 text-xs"
              >
                Desactivar
              </Button>
            ) : (
              <Button
                variant="ghost"
                size="sm"
                onClick={() => handleActivate(row)}
                className="text-green-600 hover:text-green-800 text-xs"
              >
                Activar
              </Button>
            )}
          </div>
        ),
      },
    ],
    [openEdit, handleActivate, handleDeactivate],
  );

  // ─── Render ────────────────────────────────────────────────────────────

  return (
    <div className="flex flex-col gap-3">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">Proveedores</h2>
        <Button variant="primary" size="sm" onClick={openCreate}>
          + Nuevo Proveedor
        </Button>
      </div>

      {/* Error */}
      {isError && (
        <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          Error al cargar los proveedores. Por favor recargá la página.
        </div>
      )}

      {/* Filters */}
      <div className="bg-surface border border-border-base rounded p-4">
        <div className="flex flex-wrap gap-3 items-end">
          <div className="flex min-w-0 flex-1 flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Búsqueda</label>
            <Input
              type="text"
              placeholder="Nombre, RUT o giro..."
              value={filtros.search ?? ''}
              onChange={(e) => handleSearchChange(e.target.value)}
            />
          </div>

          <label className="flex items-center gap-2 cursor-pointer select-none pb-1">
            <input
              type="checkbox"
              checked={filtros.incluirInactivos}
              onChange={toggleInactivos}
              className="h-4 w-4 rounded border-border-base text-primary-600 cursor-pointer"
            />
            <span className="text-xs font-medium text-text-base/65">
              Incluir inactivos
            </span>
          </label>

          <Button variant="secondary" size="sm" onClick={resetFiltros}>
            Limpiar
          </Button>
        </div>
      </div>

      {/* DataGrid */}
      <DataGrid<ProveedorListItem>
        columns={columns}
        data={data?.items ?? []}
        loading={isLoading}
        emptyMessage="No hay proveedores para los filtros seleccionados."
      />

      {/* Pagination */}
      {data && (
        <Pagination
          pagina={data.pagina}
          totalPaginas={data.totalPaginas}
          totalItems={data.totalItems}
          tamanoPagina={filtros.pageSize}
          onChange={handlePaginaChange}
          onTamanoPaginaChange={handleTamanoPaginaChange}
        />
      )}

      {/* ── Create Modal ───────────────────────────────────────────────── */}
      <ModalDialog
        open={showCreate}
        title="Nuevo Proveedor"
        onClose={() => setShowCreate(false)}
        size="lg"
        footer={
          <>
            <Button
              variant="secondary"
              size="sm"
              onClick={() => setShowCreate(false)}
            >
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={createMutation.isPending}
              onClick={handleCreate}
              disabled={!form.rut.trim() || !form.nombre.trim() || !form.giro.trim()}
            >
              Crear
            </Button>
          </>
        }
      >
        <ProveedorFormContent
          form={form}
          onChange={setForm}
          readOnlyRut={false}
          cpResult={cpResult}
          onVerificar={handleVerificarChileProveedor}
          verificando={verificandoRut}
        />
      </ModalDialog>

      {/* ── Edit Modal ──────────────────────────────────────────────────── */}
      <ModalDialog
        open={showEdit}
        title="Editar Proveedor"
        onClose={() => setShowEdit(false)}
        size="lg"
        footer={
          <>
            <Button
              variant="secondary"
              size="sm"
              onClick={() => setShowEdit(false)}
            >
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={updateMutation.isPending}
              onClick={handleUpdate}
              disabled={!form.nombre.trim() || !form.giro.trim()}
            >
              Guardar
            </Button>
          </>
        }
      >
        <ProveedorFormContent
          form={form}
          onChange={setForm}
          readOnlyRut={true}
          cpResult={cpResult}
          onVerificar={handleVerificarChileProveedor}
          verificando={verificandoRut}
        />
      </ModalDialog>

      {/* Toast */}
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

// ─── Shared Form Content ────────────────────────────────────────────────────

function ProveedorFormContent({
  form,
  onChange,
  readOnlyRut,
  cpResult,
  onVerificar,
  verificando,
}: {
  form: ProveedorFormValues;
  onChange: (f: ProveedorFormValues) => void;
  readOnlyRut: boolean;
  cpResult: { encontrado: boolean; mensaje: string } | null;
  onVerificar: () => void;
  verificando: boolean;
}) {
  const set = (partial: Partial<ProveedorFormValues>) =>
    onChange({ ...form, ...partial });

  return (
    <div className="space-y-4">
      {/* RUT + ChileProveedor row */}
      <div className="flex gap-4 items-end">
        <div className="flex flex-col gap-1 flex-1">
            <label className="text-xs font-medium text-text-base/70">
              RUT <span className="text-red-500">*</span>
          </label>
          <Input
            type="text"
            placeholder="12.345.678-5"
            value={form.rut}
            onChange={(e) => set({ rut: e.target.value })}
            disabled={readOnlyRut}
          />
        </div>
        <Button
          variant="secondary"
          size="sm"
          loading={verificando}
          onClick={onVerificar}
          disabled={!form.rut.trim()}
          className="mb-0.5"
        >
          Verificar en ChileProveedor
        </Button>
      </div>

      {/* ChileProveedor result */}
      {cpResult && (
        <div
          className={`rounded border px-3 py-2 text-xs ${
            cpResult.encontrado
              ? 'border-green-300 bg-green-50 text-green-800'
              : 'border-amber-300 bg-amber-50 text-amber-800'
          }`}
        >
          {cpResult.mensaje}
        </div>
      )}

      {/* Nombre + Giro */}
      <div className="flex gap-4">
        <div className="flex flex-col gap-1 flex-1">
            <label className="text-xs font-medium text-text-base/70">
              Nombre / Razón Social <span className="text-red-500">*</span>
          </label>
          <Input
            type="text"
            placeholder="Nombre del proveedor"
            value={form.nombre}
            onChange={(e) => set({ nombre: e.target.value })}
          />
        </div>

        <div className="flex flex-col gap-1 flex-1">
            <label className="text-xs font-medium text-text-base/70">
              Giro <span className="text-red-500">*</span>
          </label>
          <Input
            type="text"
            placeholder="Giro comercial"
            value={form.giro}
            onChange={(e) => set({ giro: e.target.value })}
          />
        </div>
      </div>

      {/* Dirección */}
      <div className="flex flex-col gap-1">
          <label className="text-xs font-medium text-text-base/65">Dirección</label>
        <Input
          type="text"
          placeholder="Dirección"
          value={form.direccion}
          onChange={(e) => set({ direccion: e.target.value })}
        />
      </div>

      {/* Teléfono + Email */}
      <div className="flex gap-4">
        <div className="flex flex-col gap-1 flex-1">
          <label className="text-xs font-medium text-text-base/65">Teléfono</label>
          <Input
            type="text"
            placeholder="+56 2 2123 4567"
            value={form.telefono}
            onChange={(e) => set({ telefono: e.target.value })}
          />
        </div>

        <div className="flex flex-col gap-1 flex-1">
          <label className="text-xs font-medium text-text-base/65">Email</label>
          <Input
            type="email"
            placeholder="proveedor@email.com"
            value={form.email}
            onChange={(e) => set({ email: e.target.value })}
          />
        </div>
      </div>

      {/* Contacto */}
      <div className="flex flex-col gap-1">
        <label className="text-xs font-medium text-text-base/65">
          Contacto
        </label>
        <Input
          type="text"
          placeholder="Nombre y cargo de la persona de contacto"
          value={form.contacto}
          onChange={(e) => set({ contacto: e.target.value })}
        />
      </div>
    </div>
  );
}
