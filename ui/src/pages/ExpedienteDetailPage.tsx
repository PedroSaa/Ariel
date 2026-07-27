import { useState, useCallback, useMemo } from 'react';
import { useParams, Link, useNavigate } from 'react-router-dom';
import {
  useExpedienteDetalle,
  useExpedienteTree,
  useExpedienteBitacora,
  useExpedienteHistorial,
  useCreateHito,
  useCreateTarea,
  useCompletarTarea,
} from '../hooks/useExpedientes';
import TabPanel, { type Tab } from '../components/organisms/TabPanel';
import TreeView from '../components/organisms/TreeView';
import Timeline, { type TimelineEntry } from '../components/organisms/Timeline';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Badge from '../components/atoms/Badge';
import Spinner from '../components/atoms/Spinner';
import AlertToast from '../components/molecules/AlertToast';
import type {
  Hito,
  TareaExpediente,
  CambioCampo,
  CrearHitoRequest,
  CrearTareaRequest,
} from '../types/expediente';

const ESTADO_BADGE_MAP: Record<string, 'warning' | 'success' | 'danger' | 'neutral' | 'info'> = {
  Pendiente: 'warning',
  EnProceso: 'success',
  Cerrado: 'neutral',
  Archivado: 'neutral',
};

function formatFecha(fecha: string): string {
  return new Date(fecha).toLocaleDateString('es-CL');
}

function formatFechaLarga(fecha: string): string {
  const d = new Date(fecha);
  if (isNaN(d.getTime())) return fecha;
  return d.toLocaleDateString('es-CL', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  });
}

// ─── Sub-components ──────────────────────────────────────────────────────

function InfoTab({ expediente }: { expediente: ReturnType<typeof useExpedienteDetalle>['data'] }) {
  if (!expediente) return null;
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 gap-4 text-sm">
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">N° Expediente</p>
        <p className="font-medium text-text-base">{expediente.numeroExpediente}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Título</p>
        <p className="font-medium text-text-base">{expediente.titulo}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Estado</p>
        <Badge variant={ESTADO_BADGE_MAP[expediente.estado] ?? 'neutral'}>
          {expediente.estado}
        </Badge>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Tipo</p>
        <p className="text-text-base/70">{expediente.tipoExpediente ?? '—'}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Descripción</p>
        <p className="text-text-base/70">{expediente.descripcion ?? 'Sin descripción'}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Departamento</p>
        <p className="text-text-base/70">{expediente.departamentoNombre ?? '—'}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Responsable</p>
        <p className="text-text-base/70">{expediente.responsableNombre ?? '—'}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Fecha Creación</p>
        <p className="text-text-base/70">{formatFecha(expediente.fechaCreacion)}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Fecha Cierre</p>
        <p className="text-text-base/70">
          {expediente.fechaCierre ? formatFecha(expediente.fechaCierre) : '—'}
        </p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Documentos</p>
        <p className="text-text-base/70">{expediente.documentos.length}</p>
      </div>
      <div>
        <p className="text-xs text-text-base/45 uppercase tracking-wide mb-1">Tareas</p>
        <p className="text-text-base/70">{expediente.tareas.length}</p>
      </div>
    </div>
  );
}

function DocumentosTab({ expedienteId }: { expedienteId: string }) {
  const { data: tree, isLoading, isError } = useExpedienteTree(expedienteId);

  if (isError) {
    return (
      <div className="p-4 text-center text-sm text-red-600">
        Error al cargar el árbol de documentos.
      </div>
    );
  }

  return <TreeView nodes={tree ?? []} loading={isLoading} emptyMessage="No hay documentos en este expediente." />;
}

function HitosTab({ expedienteId, hitos }: { expedienteId: string; hitos: Hito[] }) {
  const [showCreate, setShowCreate] = useState(false);
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const createHito = useCreateHito();

  const [form, setForm] = useState<CrearHitoRequest>({
    titulo: '',
    tipo: 0,
    orden: 0,
    descripcion: '',
  });

  const handleCreate = useCallback(async () => {
    try {
      await createHito.mutateAsync({ id: expedienteId, req: form });
      setToast({ type: 'success', message: 'Hito creado correctamente.' });
      setShowCreate(false);
      setForm({ titulo: '', tipo: 0, orden: 0, descripcion: '' });
    } catch {
      setToast({ type: 'error', message: 'Error al crear el hito.' });
    }
  }, [expedienteId, form, createHito]);

  return (
    <div className="space-y-3">
      <div className="flex items-center justify-between">
        <span className="text-sm text-text-base/55">{hitos.length} hitos</span>
        <Button variant="primary" size="sm" onClick={() => setShowCreate(true)}>
          + Nuevo Hito
        </Button>
      </div>

      {hitos.length === 0 ? (
        <p className="p-8 text-center text-sm text-text-base/45">No hay hitos registrados.</p>
      ) : (
        <div className="divide-y divide-border-base border border-border-base rounded bg-surface">
          {hitos.map((h) => (
            <div key={h.id} className="flex items-center gap-3 px-4 py-3 text-sm">
              <span
                className={[
                  'w-2 h-2 rounded-full shrink-0',
                  h.completado ? 'bg-green-500' : 'bg-yellow-400',
                ].join(' ')}
              />
              <div className="flex-1 min-w-0">
                <p className={h.completado ? 'text-text-base/45 line-through' : 'text-text-base/70'}>
                  {h.titulo}
                </p>
                {h.descripcion && (
                  <p className="text-xs text-text-base/45 truncate">{h.descripcion}</p>
                )}
              </div>
              <Badge variant="neutral" size="sm">{h.tipo}</Badge>
              <span className="text-xs text-text-base/45 shrink-0">{formatFecha(h.fecha)}</span>
            </div>
          ))}
        </div>
      )}

      <ModalDialog
        open={showCreate}
        title="Nuevo Hito"
        onClose={() => setShowCreate(false)}
        size="sm"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setShowCreate(false)}>
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={createHito.isPending}
              onClick={handleCreate}
              disabled={!form.titulo.trim()}
            >
              Crear
            </Button>
          </>
        }
      >
        <div className="space-y-3">
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/70">
              Título <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Título del hito"
              value={form.titulo}
              onChange={(e) => setForm((p) => ({ ...p, titulo: e.target.value }))}
            />
          </div>
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Descripción</label>
            <textarea
              rows={2}
              placeholder="Descripción..."
              value={form.descripcion ?? ''}
              onChange={(e) =>
                setForm((p) => ({ ...p, descripcion: e.target.value || undefined }))
              }
              className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
            />
          </div>
        </div>
      </ModalDialog>

      {toast && (
        <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />
      )}
    </div>
  );
}

function TareasTab({ expedienteId, tareas }: { expedienteId: string; tareas: TareaExpediente[] }) {
  const [showCreate, setShowCreate] = useState(false);
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const createTarea = useCreateTarea();
  const completarTarea = useCompletarTarea();

  const [form, setForm] = useState<CrearTareaRequest>({
    descripcion: '',
  });

  const getUserMessage = (err: unknown, fallback: string) => {
    if (err && typeof err === 'object') {
      const candidate = err as { userMessage?: string; response?: { data?: { mensaje?: string; message?: string; title?: string } } };
      return candidate.userMessage
        ?? candidate.response?.data?.mensaje
        ?? candidate.response?.data?.message
        ?? candidate.response?.data?.title
        ?? fallback;
    }
    return err instanceof Error ? err.message : fallback;
  };

  const handleCreate = useCallback(async () => {
    try {
      await createTarea.mutateAsync({ id: expedienteId, req: form });
      setToast({ type: 'success', message: 'Tarea creada correctamente.' });
      setShowCreate(false);
      setForm({ descripcion: '' });
    } catch (err) {
      setToast({ type: 'error', message: getUserMessage(err, 'Error al crear la tarea.') });
    }
  }, [expedienteId, form, createTarea]);

  const handleCompletar = useCallback(
    async (tareaId: string) => {
      try {
        await completarTarea.mutateAsync({ id: expedienteId, tareaId });
      } catch (err) {
        setToast({ type: 'error', message: getUserMessage(err, 'Error al completar la tarea.') });
      }
    },
    [expedienteId, completarTarea],
  );

  return (
    <div className="space-y-3">
      <div className="flex items-center justify-between">
        <span className="text-sm text-text-base/55">{tareas.length} tareas</span>
        <Button variant="primary" size="sm" onClick={() => setShowCreate(true)}>
          + Nueva Tarea
        </Button>
      </div>

      {tareas.length === 0 ? (
        <p className="p-8 text-center text-sm text-text-base/45">No hay tareas registradas.</p>
      ) : (
        <div className="divide-y divide-border-base border border-border-base rounded bg-surface">
          {tareas.map((t) => (
            <div key={t.id} className="flex items-start gap-3 px-4 py-3 text-sm">
              <input
                type="checkbox"
                checked={t.completada}
                disabled={completarTarea.isPending}
                onChange={() => !t.completada && handleCompletar(t.id)}
                className="mt-0.5 h-4 w-4 rounded border-border-base text-primary-600 cursor-pointer disabled:cursor-not-allowed"
              />
              <div className="flex-1 min-w-0">
                <p
                  className={t.completada ? 'text-text-base/45 line-through' : 'text-text-base/70'}
                >
                  {t.descripcion}
                </p>
                <div className="flex gap-3 mt-1 text-xs text-text-base/45">
                  {t.asignadoANombre && <span>Asignado: {t.asignadoANombre}</span>}
                  {t.fechaVencimiento && (
                    <span>Vence: {formatFecha(t.fechaVencimiento)}</span>
                  )}
                </div>
              </div>
              <Badge variant={t.completada ? 'success' : 'warning'} size="sm">
                {t.completada ? 'Completada' : 'Pendiente'}
              </Badge>
            </div>
          ))}
        </div>
      )}

      <ModalDialog
        open={showCreate}
        title="Nueva Tarea"
        onClose={() => setShowCreate(false)}
        size="sm"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setShowCreate(false)}>
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={createTarea.isPending}
              onClick={handleCreate}
              disabled={!form.descripcion.trim()}
            >
              Crear
            </Button>
          </>
        }
      >
        <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/70">
              Descripción <span className="text-red-500">*</span>
          </label>
          <textarea
            rows={3}
            placeholder="Descripción de la tarea..."
            value={form.descripcion}
            onChange={(e) =>
              setForm((p) => ({ ...p, descripcion: e.target.value }))
            }
            className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500"
          />
        </div>
      </ModalDialog>

      {toast && (
        <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />
      )}
    </div>
  );
}

function BitacoraTab({ expedienteId }: { expedienteId: string }) {
  const { data, isLoading, isError } = useExpedienteBitacora(expedienteId);

  const entries: TimelineEntry[] = useMemo(
    () =>
      (data?.items ?? []).map((item) => ({
        id: item.id,
        date: item.fecha,
        title: item.accion,
        description: item.detalle,
        actor: item.usuarioNombre,
      })),
    [data],
  );

  if (isError) {
    return (
      <div className="p-4 text-center text-sm text-red-600">
        Error al cargar la bitácora.
      </div>
    );
  }

  return (
    <Timeline
      entries={entries}
      loading={isLoading}
      emptyMessage="No hay entradas en la bitácora de este expediente."
    />
  );
}

function HistorialTab({ expedienteId }: { expedienteId: string }) {
  const { data, isLoading, isError } = useExpedienteHistorial(expedienteId);

  if (isLoading) {
    return (
        <div className="animate-pulse space-y-2 p-4">
          {Array.from({ length: 4 }).map((_, i) => (
          <div key={i} className="h-8 rounded bg-surface-secondary" />
          ))}
        </div>
    );
  }

  if (isError) {
    return (
      <div className="p-4 text-center text-sm text-red-600">
        Error al cargar el historial.
      </div>
    );
  }

  const cambios: CambioCampo[] = data ?? [];

  if (cambios.length === 0) {
    return (
      <p className="p-8 text-center text-sm text-text-base/45">
        No hay cambios registrados en el historial.
      </p>
    );
  }

  return (
    <div className="overflow-x-auto border border-border-base rounded bg-surface">
      <table className="w-full text-sm">
        <thead className="bg-surface-secondary">
          <tr>
              <th className="px-3 py-2.5 text-left text-xs font-semibold text-text-base/55 uppercase">
              Campo
            </th>
              <th className="px-3 py-2.5 text-left text-xs font-semibold text-text-base/55 uppercase">
              Valor Anterior
            </th>
              <th className="px-3 py-2.5 text-left text-xs font-semibold text-text-base/55 uppercase">
              Valor Nuevo
            </th>
              <th className="px-3 py-2.5 text-left text-xs font-semibold text-text-base/55 uppercase">
              Usuario
            </th>
              <th className="px-3 py-2.5 text-left text-xs font-semibold text-text-base/55 uppercase">
              Fecha
            </th>
          </tr>
        </thead>
        <tbody className="divide-y divide-border-base">
          {cambios.map((c, i) => (
            <tr key={i} className="hover:bg-surface-secondary">
              <td className="px-3 py-2 text-text-base/70 font-medium">{c.campo}</td>
              <td className="px-3 py-2 text-text-base/45">{c.valorAnterior ?? '—'}</td>
              <td className="px-3 py-2 text-text-base/70">{c.valorNuevo ?? '—'}</td>
              <td className="px-3 py-2 text-text-base/55">{c.usuarioNombre ?? '—'}</td>
              <td className="px-3 py-2 text-text-base/45 text-xs">
                {formatFechaLarga(c.fecha)}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

// ─── Main Page ────────────────────────────────────────────────────────────

export default function ExpedienteDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { data: expediente, isLoading, isError } = useExpedienteDetalle(id!);

  if (isLoading) {
    return (
      <div className="flex h-64 items-center justify-center">
        <Spinner size="lg" />
      </div>
    );
  }

  if (isError || !expediente) {
    return (
      <div className="text-center py-12">
        <p className="text-text-base/55 mb-4">Expediente no encontrado.</p>
        <Button variant="secondary" size="sm" onClick={() => navigate('/expedientes')}>
          Volver a Expedientes
        </Button>
      </div>
    );
  }

  const tabs: Tab[] = [
    {
      id: 'info',
      label: 'Información',
      content: <InfoTab expediente={expediente} />,
    },
    {
      id: 'documentos',
      label: 'Documentos',
      badge: expediente.documentos.length,
      content: <DocumentosTab expedienteId={expediente.id} />,
    },
    {
      id: 'hitos',
      label: 'Hitos',
      badge: expediente.hitos.length,
      content: <HitosTab expedienteId={expediente.id} hitos={expediente.hitos} />,
    },
    {
      id: 'tareas',
      label: 'Tareas',
      badge: expediente.tareas.length,
      content: <TareasTab expedienteId={expediente.id} tareas={expediente.tareas} />,
    },
    {
      id: 'bitacora',
      label: 'Bitácora',
      content: <BitacoraTab expedienteId={expediente.id} />,
    },
    {
      id: 'historial',
      label: 'Historial',
      content: <HistorialTab expedienteId={expediente.id} />,
    },
  ];

  return (
    <div className="flex flex-col gap-4">
      {/* Breadcrumb */}
      <nav className="flex items-center gap-1.5 text-xs text-text-base/45">
        <Link to="/expedientes" className="hover:text-primary-700 transition-colors">
          Expedientes
        </Link>
        <span>/</span>
        <span className="text-text-base/65 font-medium truncate">{expediente.numeroExpediente}</span>
      </nav>

      {/* Header */}
      <div className="bg-surface border border-border-base rounded p-5">
        <div className="flex items-start justify-between gap-4">
          <div className="space-y-1 min-w-0">
            <h1 className="text-xl font-semibold text-text-base truncate">
              {expediente.titulo}
            </h1>
            <p className="text-sm text-text-base/55">
              {expediente.numeroExpediente} ·{' '}
              {expediente.departamentoNombre ?? 'Sin departamento'}
            </p>
            {expediente.descripcion && (
              <p className="text-sm text-text-base/65 mt-2">{expediente.descripcion}</p>
            )}
          </div>
          <div className="flex items-center gap-2 shrink-0">
            <Badge variant={ESTADO_BADGE_MAP[expediente.estado] ?? 'neutral'}>
              {expediente.estado}
            </Badge>
            <Badge variant="info">
              {expediente.documentos.length} doc{expediente.documentos.length !== 1 ? 's' : ''}
            </Badge>
          </div>
        </div>
      </div>

      {/* Tabs */}
      <div className="bg-surface border border-border-base rounded p-4">
        <TabPanel tabs={tabs} defaultTab="documentos" />
      </div>
    </div>
  );
}
