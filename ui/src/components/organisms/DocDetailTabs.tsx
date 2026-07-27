import { Fragment, useState, type ReactNode } from 'react';
import {
  useDocumentoOnlineConfig,
} from '../../hooks/useDocumentoOnline';
import { useAuth } from '../../contexts/AuthContext';
import { useQueryClient } from '@tanstack/react-query';
import Icon from '../atoms/Icon';
import Badge from '../atoms/Badge';
import Button from '../atoms/Button';
import Input from '../atoms/Input';
import AlertToast from '../molecules/AlertToast';
import ModalDialog from './ModalDialog';
import UserSearchSelect from '../molecules/UserSearchSelect';
import Spinner from '../atoms/Spinner';
import DocumentEditor from '../organisms/DocumentEditor';
import VersionHistoryPanel from '../molecules/VersionHistoryPanel';
import type {
  DocumentoDetalle as TDocumentoDetalle,
  AdjuntoDetalle,
  TareaDetalle,
  TareaRespuestaDetalle,
  MovimientoDetalle,
  ObservacionDetalle,
  ReferenciaDetalle,
} from '../../types/bandeja';
import {
  anularDocumentoTarea,
  createDocumentoTarea,
  responderDocumentoTarea,
  updateDocumentoTarea,
} from '../../lib/api/documentos';

// ─── Helpers ─────────────────────────────────────────────────────────────────

function formatBytes(bytes: number) {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleString('es-CL', { dateStyle: 'short', timeStyle: 'short' });
}

function parseDate(input?: string | null) {
  if (!input) return null;
  const d = new Date(input);
  return Number.isNaN(d.getTime()) ? null : d;
}

function formatDays(days: number) {
  const abs = Math.abs(days);
  return `${abs} día${abs === 1 ? '' : 's'}`;
}

function RowActionButton({
  label,
  name,
  onClick,
  danger = false,
  disabled = false,
}: {
  label: string;
  name: Parameters<typeof Icon>[0]['name'];
  onClick: () => void;
  danger?: boolean;
  disabled?: boolean;
}) {
  return (
    <Button
      type="button"
      variant="ghost"
      size="sm"
      title={label}
      aria-label={label}
      disabled={disabled}
      onClick={onClick}
      className={[
        '!h-7 !w-7 !gap-0 !rounded-md !px-0 !py-0',
        danger
          ? 'text-primary-700 hover:bg-primary-50 hover:text-primary-800'
          : 'text-text-base/70 hover:bg-surface-secondary hover:text-text-base',
      ].join(' ')}
    >
      <Icon name={name} size={14} className="shrink-0" />
    </Button>
  );
}

function getUserMessage(err: unknown, fallback: string) {
  if (err && typeof err === 'object') {
    const candidate = err as { userMessage?: string; response?: { data?: { mensaje?: string; message?: string; title?: string } } };
    return candidate.userMessage
      ?? candidate.response?.data?.mensaje
      ?? candidate.response?.data?.message
      ?? candidate.response?.data?.title
      ?? fallback;
  }
  return err instanceof Error ? err.message : fallback;
}

function ProgressBar({ percent }: { percent: number }) {
  return (
    <div className="h-2 w-full rounded-full bg-surface-secondary">
      <div
        className="h-2 rounded-full bg-primary-500 transition-all"
        style={{ width: `${Math.min(100, Math.max(0, percent))}%` }}
      />
    </div>
  );
}

function Empty({ msg }: { msg: string }) {
  return <p className="py-2 text-sm text-text-base/45">{msg}</p>;
}

function InfoField({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div className="space-y-1.5">
      <p className="text-xs font-medium text-text-base/65">{label}</p>
      <div className="rounded-md border border-border-base bg-surface px-3 py-2 text-sm text-text-base shadow-sm">
        {value}
      </div>
    </div>
  );
}

function SectionIcon({ children }: { children: ReactNode }) {
  return <span className="inline-flex h-4 w-4 items-center justify-center text-primary-700">{children}</span>;
}

const InfoSectionIcon = () => <SectionIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="h-4 w-4"><circle cx="8" cy="8" r="6.5" /><path d="M8 7v4" strokeLinecap="round" /><path d="M8 4.5h.01" strokeLinecap="round" /></svg></SectionIcon>;
const DestIcon = () => <SectionIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="h-4 w-4"><path d="M2.5 5.5h11M4 3.5v4M8 3.5v4M12 3.5v4" strokeLinecap="round" /><path d="M3 5.5l1 7h8l1-7" strokeLinecap="round" strokeLinejoin="round" /></svg></SectionIcon>;
const ClockIcon = () => <SectionIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="h-4 w-4"><circle cx="8" cy="8" r="6.25" /><path d="M8 4.25v4l2.5 1.5" strokeLinecap="round" strokeLinejoin="round" /></svg></SectionIcon>;
const SendIcon = () => <SectionIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="h-4 w-4"><path d="M2.5 8l10-5-3 10-2-4-5-1z" strokeLinecap="round" strokeLinejoin="round" /></svg></SectionIcon>;
const ContentIcon = () => <SectionIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.7" className="h-4 w-4"><path d="M3 3h10M3 6.5h10M3 10h7" strokeLinecap="round" /></svg></SectionIcon>;

function InfoSection({ title, icon, children }: { title: string; icon?: ReactNode; children: ReactNode }) {
  return (
    <section className="space-y-3 rounded-lg border border-border-base bg-surface-secondary p-4">
      <h3 className="flex items-center gap-2 text-sm font-semibold text-text-base">
        {icon}
        <span>{title}</span>
      </h3>
      {children}
    </section>
  );
}

function ChipList({ items }: { items: string[] }) {
  if (!items.length) return <span className="text-text-base/45">—</span>;
  return (
    <div className="flex flex-wrap gap-2">
      {items.map((item) => (
        <span key={item} className="inline-flex rounded-full border border-border-base bg-surface px-3 py-1 text-xs text-text-base">
          {item}
        </span>
      ))}
    </div>
  );
}

// ─── Tab: Info (metadata) ────────────────────────────────────────────────────

export function InfoTab({ data }: { data: TDocumentoDetalle }) {
  const fechaOrigen = new Date(data.fechaDocumento).toLocaleDateString('es-CL');
  const fechaRecepcion = data.fechaRecepcion ? formatDate(data.fechaRecepcion) : formatDate(data.creadoEn);
  const fechaIngreso = data.fechaIngreso ? formatDate(data.fechaIngreso) : formatDate(data.actualizadoEn);
  const destinos = data.destinosInternos?.length
    ? data.destinosInternos
    : [data.remitente, data.nombreDestinatario, data.nombreDepartamentoDestino].filter(Boolean) as string[];

  return (
    <div className="space-y-4">
      <div className="grid gap-3 md:grid-cols-2 xl:grid-cols-4">
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Documento</p>
          <p className="mt-1 text-base font-semibold text-text-base">{data.numero}</p>
          <p className="text-sm text-text-base/55">{data.formato} · {data.estado}</p>
        </div>
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Origen</p>
          <p className="mt-1 text-base font-semibold text-text-base">{data.remitente || 'Interno'}</p>
          <p className="text-sm text-text-base/55">{data.nombreCreador ?? '—'}</p>
        </div>
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Destino</p>
          <p className="mt-1 text-base font-semibold text-text-base">{data.nombreDestinatario ?? '—'}</p>
          <p className="text-sm text-text-base/55">{data.nombreDepartamentoDestino ?? '—'}</p>
        </div>
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Prioridad</p>
          <p className="mt-1 text-base font-semibold text-text-base">{data.prioridad}</p>
          <p className="text-sm text-text-base/55">{data.tieneDocumentoOnline ? 'Con documento online' : 'Sin documento online'}</p>
        </div>
      </div>

      <InfoSection title="Información del Documento" icon={<InfoSectionIcon />}>
        <div className="grid gap-4 md:grid-cols-3">
          <InfoField label="Tipo de Documento" value={data.tipoDocumento ?? (data.esExterno ? 'Documento Externo' : 'Documento Interno')} />
          <InfoField label="Estado" value={data.estado} />
          <InfoField label="Correlativo" value={data.correlativo} />
          <InfoField label="Formato de Documento" value={data.formato} />
          <InfoField label="Número de Documento" value={data.numero} />
          <InfoField label="Materia" value={data.materia} />
          <InfoField label="Categoría" value={data.categoria ?? (data.esExterno ? 'DocFlow' : 'Interno')} />
          <InfoField label="SubCategoría" value={data.subCategoria ?? (data.formato === 'REC' || data.formato === 'PAR' ? 'ACTUALIZACIÓN' : 'GENERAL')} />
          <InfoField label="Prioridad" value={data.prioridad} />
          <InfoField label="Departamento originador" value={data.departamentoOriginador ?? data.nombreCreador ?? data.remitente ?? '—'} />
          <InfoField label="Clasificación" value={data.clasificacion ?? (data.esExterno ? 'ORDINARIO' : 'INTERNO')} />
        </div>
      </InfoSection>

      <InfoSection title="Destinos" icon={<DestIcon />}>
        <div className="grid gap-4 lg:grid-cols-[1fr_240px] lg:items-start">
          <div>
            <p className="mb-2 text-xs font-medium text-text-base/65">Destinos internos</p>
            <ChipList items={destinos} />
          </div>
          <InfoField label="Origen / Destinos" value={data.origenDestinos ?? data.nombreDestinatario ?? data.nombreDepartamentoDestino ?? '—'} />
        </div>
      </InfoSection>

      <InfoSection title="Fechas" icon={<ClockIcon />}>
        <div className="grid gap-4 md:grid-cols-3">
          <InfoField label="Fecha de origen" value={fechaOrigen} />
          <InfoField label="Fecha de ingreso" value={fechaIngreso} />
          <InfoField label="Fecha de recepción" value={fechaRecepcion} />
          <InfoField label="Fecha de envío" value={data.fechaEnvio ? formatDate(data.fechaEnvio) : '//'} />
          <InfoField label="Fecha de expiración" value={data.fechaExpiracion ? formatDate(data.fechaExpiracion) : '—'} />
          <InfoField label="Responsable" value={data.responsable ?? data.nombreCreador ?? '—'} />
        </div>
      </InfoSection>

      <InfoSection title="Formas de envío" icon={<SendIcon />}>
        <div className="grid gap-4 md:grid-cols-3">
          <InfoField label="Medio" value={data.medioEnvio ?? (data.esExterno ? 'Sin forma de envío' : 'Interno')} />
          <InfoField label="Nombre" value={data.nombreMedioEnvio ?? data.nombreDestinatario ?? '—'} />
          <InfoField label="Rut" value={data.rutMedioEnvio ?? '—'} />
        </div>
      </InfoSection>

      <InfoSection title="Contenido" icon={<ContentIcon />}>
        <InfoField label="Tema" value={data.tema ?? '—'} />
      </InfoSection>
    </div>
  );
}

// ─── Tab: Documento ──────────────────────────────────────────────────────────

export function DocumentoTab({ data }: { data: TDocumentoDetalle }) {
  return (
    <div className="space-y-4">
      <InfoSection title="Resumen del documento">
        <div className="grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          <InfoField label="Número" value={data.numero} />
          <InfoField label="Correlativo" value={data.correlativo} />
          <InfoField label="Formato" value={data.formato} />
          <InfoField label="Estado" value={data.estado} />
          <InfoField label="Remitente" value={data.remitente || 'Interno'} />
          <InfoField label="Destinatario" value={data.nombreDestinatario ?? '—'} />
        </div>
      </InfoSection>

      <InfoSection title="Contenido principal">
        <div className="grid gap-4 md:grid-cols-2">
          <InfoField label="Materia" value={data.materia} />
          <InfoField label="Tema" value={data.tema ?? '—'} />
          <InfoField label="Categoría" value={data.categoria ?? '—'} />
          <InfoField label="Clasificación" value={data.clasificacion ?? '—'} />
        </div>
      </InfoSection>

      <InfoSection title="Ruta del documento">
        <div className="grid gap-4 md:grid-cols-3">
          <InfoField label="Origen" value={data.departamentoOriginador ?? data.nombreCreador ?? data.remitente ?? '—'} />
          <InfoField label="Destino" value={data.nombreDepartamentoDestino ?? data.nombreDestinatario ?? '—'} />
          <InfoField label="Responsable" value={data.responsable ?? '—'} />
        </div>
      </InfoSection>
    </div>
  );
}

// ─── Tab: Tareas ─────────────────────────────────────────────────────────────

export function TareasTab({ documentId, tareas }: { documentId: string; tareas: TareaDetalle[] }) {
  const queryClient = useQueryClient();
  const { state: authState } = useAuth();
  const currentUserId = authState.user?.id ?? '';
  const currentUserName = authState.user?.nombre ?? 'Usuario';

  const [mode, setMode] = useState<'create' | 'edit' | 'response' | null>(null);
  const [selected, setSelected] = useState<TareaDetalle | null>(null);
  const [loading, setLoading] = useState(false);
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);
  const [descripcion, setDescripcion] = useState('');
  const [asignadoAId, setAsignadoAId] = useState('');
  const [asignadoANombre, setAsignadoANombre] = useState('');
  const [observacion, setObservacion] = useState('');
  const [respuesta, setRespuesta] = useState('');
  const [completarRespuesta, setCompletarRespuesta] = useState(false);
  const [fechaRespuesta, setFechaRespuesta] = useState('');
  const [fechaCumplimiento, setFechaCumplimiento] = useState('');
  const [pendingAnnul, setPendingAnnul] = useState<TareaDetalle | null>(null);
  const [expandedRows, setExpandedRows] = useState<Set<string>>(() => new Set());

  const completadas = tareas.filter((t) => t.completada).length;
  const pendientes = tareas.filter((t) => !t.completada && !t.anulada).length;
  const hoy = new Date();
  const hoyInput = toDateInputValue(hoy);

  const getRemainingDays = (tarea: { fechaCumplimiento?: string | null; fechaRespuesta?: string | null }) => {
    const deadline = parseDate(tarea.fechaCumplimiento ?? tarea.fechaRespuesta);
    if (!deadline) return null;
    const today = new Date(hoy);
    today.setHours(0, 0, 0, 0);
    const diff = deadline.getTime() - today.getTime();
    return Math.ceil(diff / (1000 * 60 * 60 * 24));
  };

  const closeModal = () => {
    setMode(null);
    setSelected(null);
    setDescripcion('');
    setAsignadoAId('');
    setAsignadoANombre('');
    setObservacion('');
    setRespuesta('');
    setCompletarRespuesta(false);
    setFechaRespuesta('');
    setFechaCumplimiento('');
  };

  const closeAnnulConfirm = () => setPendingAnnul(null);

  const getAdvanceItems = (tarea: TareaDetalle): TareaRespuestaDetalle[] => {
    const historial = tarea.respuestas ?? [];
    const legacyText = tarea.respuesta?.trim();

    if (!legacyText) return historial;

    const hasLegacyInHistory = historial.some((r) => r.texto.trim() === legacyText);
    if (hasLegacyInHistory) return historial;

    return [
      {
        id: `legacy-${tarea.id}`,
        usuarioNombre: tarea.asignadoANombre ?? currentUserName,
        texto: tarea.respuesta,
        completa: tarea.completada,
        creadoEn: tarea.fechaRespuesta ?? tarea.creadoEn,
      },
      ...historial,
    ];
  };

  const toggleRowResponses = (id: string) => {
    setExpandedRows((current) => {
      const next = new Set(current);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  };

  const openCreate = () => {
    setMode('create');
    setDescripcion('');
    setAsignadoAId(currentUserId);
    setAsignadoANombre(currentUserName);
    setObservacion('');
    setRespuesta('');
    setCompletarRespuesta(false);
    setFechaRespuesta(hoyInput);
    setFechaCumplimiento(hoyInput);
  };

  const openEdit = (tarea: TareaDetalle) => {
    setSelected(tarea);
    setMode('edit');
    setDescripcion(tarea.descripcion);
    setAsignadoAId(tarea.asignadoAId ?? '');
    setAsignadoANombre(tarea.asignadoANombre ?? '');
    setObservacion(tarea.observacion ?? '');
    setFechaRespuesta(tarea.fechaRespuesta ? tarea.fechaRespuesta.slice(0, 10) : '');
    setFechaCumplimiento(tarea.fechaCumplimiento ? tarea.fechaCumplimiento.slice(0, 10) : '');
    setCompletarRespuesta(false);
  };

  const openResponse = (tarea: TareaDetalle, complete = false) => {
    setSelected(tarea);
    setMode('response');
    setRespuesta('');
    setObservacion(tarea.observacion ?? '');
    setFechaRespuesta(hoyInput);
    setFechaCumplimiento(hoyInput);
    setCompletarRespuesta(complete);
  };

  const invalidate = async () => {
    await queryClient.invalidateQueries({ queryKey: ['documento-detalle', documentId] });
    await queryClient.invalidateQueries({ queryKey: ['inbox-document-detail'] });
    await queryClient.refetchQueries({ queryKey: ['documento-detalle', documentId] });
  };

  const handleSubmit = async () => {
    setLoading(true);
    try {
      let successMessage = 'Tarea guardada correctamente.';
      const resolvedAsignadoAId = asignadoAId || currentUserId || null;
      if (mode === 'create') {
        await createDocumentoTarea(documentId, {
          descripcion,
          asignadoAId: resolvedAsignadoAId,
          observacion: observacion || null,
          fechaRespuesta: fechaRespuesta || null,
          fechaCumplimiento: fechaCumplimiento || null,
        });
        successMessage = 'Tarea creada correctamente.';
      } else if (mode === 'edit' && selected) {
        await updateDocumentoTarea(documentId, selected.id, {
          descripcion,
          asignadoAId: resolvedAsignadoAId,
          observacion: observacion || null,
          fechaRespuesta: fechaRespuesta || null,
          fechaCumplimiento: fechaCumplimiento || null,
        });
        successMessage = 'Tarea actualizada correctamente.';
      } else if (mode === 'response' && selected) {
        await responderDocumentoTarea(documentId, selected.id, {
          respuesta,
          completar: completarRespuesta,
        });
        successMessage = completarRespuesta ? 'Tarea cumplida correctamente.' : 'Avance guardado correctamente.';
      }

      await invalidate();
      if (mode === 'response' && selected) {
        setExpandedRows((current) => new Set(current).add(selected.id));
      }
      setToast({ type: 'success', message: successMessage });
      closeModal();
    } catch (err) {
      setToast({ type: 'error', message: getUserMessage(err, 'No se pudo guardar la tarea.') });
    } finally {
      setLoading(false);
    }
  };

  const canEdit = (tarea: { anulada: boolean; mandanteId?: string | null }) => !tarea.anulada && tarea.mandanteId === currentUserId;
  const canRespond = (tarea: { anulada: boolean; asignadoAId?: string | null }) => !tarea.anulada && Boolean(tarea.asignadoAId && tarea.asignadoAId === currentUserId);

  const handleAnnul = async (tarea: TareaDetalle) => {
    setLoading(true);
    try {
      await anularDocumentoTarea(documentId, tarea.id);
      await invalidate();
      setToast({ type: 'success', message: 'Tarea anulada correctamente.' });
    } catch (err) {
      setToast({ type: 'error', message: getUserMessage(err, 'No se pudo anular la tarea.') });
    } finally {
      setLoading(false);
    }
  };

  const confirmAnnul = async () => {
    if (!pendingAnnul) return;
    const tarea = pendingAnnul;
    setPendingAnnul(null);
    await handleAnnul(tarea);
  };

  const advanceCount = (tarea: TareaDetalle) => getAdvanceItems(tarea).length;

  const renderResponseAccordion = (tarea: TareaDetalle) => {
    const items = getAdvanceItems(tarea).slice().sort((a, b) => new Date(a.creadoEn).getTime() - new Date(b.creadoEn).getTime());

    return (
      <div className="ml-3 rounded-md border-l-4 border-primary-200 bg-primary-50/30 p-3 pl-4">
        <div className="flex items-center justify-between gap-2">
          <p className="text-xs font-semibold uppercase tracking-wide text-text-base/55">Listado de avances</p>
          <Badge variant="neutral" size="sm">{items.length}</Badge>
        </div>

        {items.length > 0 ? (
          <>
            <div className="mt-3 space-y-2 sm:hidden">
              {items.map((r, index) => (
                <div key={r.id} className="rounded-md border border-border-base bg-surface px-3 py-2 shadow-sm">
                  <div className="flex items-center justify-between gap-2 text-[11px] text-text-base/55">
                    <span className="font-semibold text-primary-700">#{String(index + 1).padStart(2, '0')}</span>
                    <span>{r.completa ? 'Cumplida' : 'Avance'}</span>
                  </div>
                  <p className="mt-1 text-xs font-medium text-text-base/70">{r.usuarioNombre}</p>
                  <p className="mt-1 whitespace-pre-wrap text-sm text-text-base">{r.texto}</p>
                  <p className="mt-1 text-[11px] text-text-base/45">{formatDate(r.creadoEn)}</p>
                </div>
              ))}
            </div>

            <div className="mt-3 hidden overflow-hidden rounded-md border border-border-base bg-surface sm:block">
              <div className="overflow-x-auto">
              <table className="min-w-full divide-y divide-border-base text-sm">
                <thead className="bg-surface-secondary/70 text-xs uppercase tracking-wide text-text-base/55">
                  <tr>
                    <th className="px-3 py-2 text-left">#</th>
                    <th className="px-3 py-2 text-left">Usuario</th>
                    <th className="px-3 py-2 text-left">Avance</th>
                    <th className="hidden sm:table-cell px-3 py-2 text-left">Estado</th>
                    <th className="hidden md:table-cell px-3 py-2 text-left">Fecha</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-border-base">
                  {items.map((r, index) => (
                    <tr key={r.id} className="align-top odd:bg-surface even:bg-surface-secondary/20">
                      <td className="px-3 py-2 text-xs font-semibold text-text-base/55">{String(index + 1).padStart(2, '0')}</td>
                      <td className="px-3 py-2">
                        <div className="font-medium text-text-base">{r.usuarioNombre}</div>
                      </td>
                      <td className="px-3 py-2">
                        <p className="whitespace-pre-wrap text-text-base">{r.texto}</p>
                      </td>
                      <td className="hidden sm:table-cell px-3 py-2 text-text-base/70">{r.completa ? 'Cumplida' : 'Avance'}</td>
                      <td className="hidden md:table-cell px-3 py-2 text-text-base/55">{formatDate(r.creadoEn)}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
            </div>
          </>
        ) : (
          <p className="mt-3 text-sm text-text-base/45">Sin avances aún.</p>
        )}
      </div>
    );
  };

  const modalTitle =
    mode === 'response'
      ? 'Nuevo Avance'
      : mode === 'edit'
        ? 'Modificar Tarea'
        : 'Nueva Tarea';

  const isSaveDisabled =
    (mode === 'create' && !descripcion.trim()) ||
    (mode === 'response' && !respuesta.trim());

  const entryDatesInvalid =
    mode === 'create' && (
      !fechaRespuesta ||
      !fechaCumplimiento ||
      fechaRespuesta < hoyInput ||
      fechaCumplimiento < hoyInput
    );

  const saveDisabled = isSaveDisabled || entryDatesInvalid;

  const renderBody = () => {
    return (
      <div className="space-y-3">
        {mode === 'response' && selected && (
          <div className="rounded-lg border border-border-base bg-surface-secondary px-3 py-2 text-sm text-text-base">
            <p className="text-xs font-semibold uppercase tracking-wide text-text-base/55">Datos de la tarea</p>
            <div className="mt-2 grid gap-2 md:grid-cols-2">
              <p><span className="font-medium">Tarea:</span> {selected.descripcion}</p>
              <p><span className="font-medium">Mandante:</span> {selected.mandanteNombre ?? currentUserName}</p>
              <p><span className="font-medium">Ejecutor:</span> {selected.asignadoANombre ?? '—'}</p>
              <p><span className="font-medium">Estado actual:</span> {selected.completada ? 'Cumplida' : 'Pendiente'}</p>
            </div>
          </div>
        )}

        {mode !== 'response' && (
          <div className="space-y-1">
            <label className="text-xs font-medium text-text-base/70">Tarea</label>
            <Input value={descripcion} onChange={(e) => setDescripcion(e.target.value)} placeholder="Descripción de la tarea" />
          </div>
        )}

        {mode !== 'response' && (
          <>
            <div className="space-y-1">
              <label className="text-xs font-medium text-text-base/70">Ejecutor</label>
              <UserSearchSelect
                value={asignadoAId}
                onChange={(id, nombre) => { setAsignadoAId(id); setAsignadoANombre(nombre); }}
                placeholder="Buscar usuario responsable..."
                disabled={mode === 'edit'}
              />
              {asignadoANombre && <p className="text-xs text-primary-700">✓ {asignadoANombre}</p>}
            </div>

            <div className="space-y-1">
              <label className="text-xs font-medium text-text-base/70">Observación</label>
              <textarea className="w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base" rows={3} value={observacion} onChange={(e) => setObservacion(e.target.value)} />
            </div>
          </>
        )}

        {mode === 'response' ? (
          <div className="space-y-3">
            <div className="space-y-1">
              <label className="text-xs font-medium text-text-base/70">Nuevo avance</label>
              <textarea className="w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base" rows={4} value={respuesta} onChange={(e) => setRespuesta(e.target.value)} />
            </div>
            <label className="flex items-center gap-2 text-sm text-text-base/70">
              <input type="checkbox" checked={completarRespuesta} onChange={(e) => setCompletarRespuesta(e.target.checked)} />
              Dar por cumplida la tarea
            </label>
          </div>
        ) : null}

        {mode !== 'response' && (
          <div className="grid gap-3 md:grid-cols-2">
            <div className="space-y-1">
              <label className="text-xs font-medium text-text-base/70">Fecha de respuesta (dd-mm-aaaa)</label>
              <Input type="date" min={mode !== 'edit' ? hoyInput : undefined} value={fechaRespuesta} onChange={(e) => setFechaRespuesta(e.target.value)} />
            </div>
            <div className="space-y-1">
              <label className="text-xs font-medium text-text-base/70">Fecha de cumplimiento (dd-mm-aaaa)</label>
              <Input type="date" min={mode !== 'edit' ? hoyInput : undefined} value={fechaCumplimiento} onChange={(e) => setFechaCumplimiento(e.target.value)} />
            </div>
          </div>
        )}

        <p className="text-xs text-text-base/45">Mandante: {currentUserName}</p>
      </div>
    );
  };

  if (!tareas.length) {
    return (
      <div className="space-y-4">
        <div className="flex items-center justify-between">
          <div className="flex flex-wrap items-center gap-2 text-xs">
            <Badge variant="neutral" size="sm">0 tareas</Badge>
          </div>
          <Button variant="primary" size="sm" onClick={openCreate}>+ Nueva Tarea</Button>
        </div>
        <Empty msg="Sin tareas." />
        <ModalDialog
          open={mode !== null}
          title={modalTitle}
          onClose={closeModal}
          size="lg"
          footer={(
            <>
              <Button variant="secondary" size="sm" onClick={closeModal}>Cancelar</Button>
              <Button variant="primary" size="sm" loading={loading} onClick={handleSubmit} disabled={saveDisabled}>
                Guardar
              </Button>
            </>
          )}
        >
          {renderBody()}
        </ModalDialog>
      </div>
    );
  }

  return (
    <div className="space-y-4">
      {toast && <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />}
      <div className="grid gap-3 md:grid-cols-3">
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Tareas</p>
          <p className="mt-1 text-2xl font-semibold text-text-base">{tareas.length}</p>
          <p className="text-sm text-text-base/55">Total registradas</p>
        </div>
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Completadas</p>
          <p className="mt-1 text-2xl font-semibold text-emerald-700">{completadas}</p>
          <p className="text-sm text-text-base/55">Con avance cerrado</p>
        </div>
        <div className="rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Pendientes</p>
          <p className="mt-1 text-2xl font-semibold text-amber-700">{pendientes}</p>
          <p className="text-sm text-text-base/55">Requieren seguimiento</p>
        </div>
      </div>

      <div className="flex flex-col gap-3 rounded-lg border border-border-base bg-surface px-4 py-3 shadow-sm sm:flex-row sm:items-center sm:justify-between">
        <div className="min-w-0">
          <p className="text-xs font-medium uppercase tracking-wide text-text-base/55">Gestión de tareas</p>
          <p className="text-sm text-text-base/65">Seguimiento y avances del documento.</p>
        </div>
        <Button variant="primary" size="sm" onClick={openCreate} className="w-full sm:w-auto">+ Nueva Tarea</Button>
      </div>

      <div className="relative isolate overflow-visible rounded-lg border border-border-base bg-surface shadow-sm">
        <div className="overflow-x-auto overflow-y-visible">
        <table className="min-w-full text-sm">
          <thead className="sticky top-0 z-10 bg-surface-secondary/95 text-xs uppercase text-text-base/55 backdrop-blur supports-[backdrop-filter]:bg-surface-secondary/85">
            <tr>
              <th className="px-4 py-3 text-left">Tarea</th>
              <th className="px-4 py-3 text-left">Ejecutor</th>
              <th className="px-4 py-3 text-left">Fecha Respuesta</th>
              <th className="px-4 py-3 text-left">Restantes</th>
              <th className="px-4 py-3 text-left">Progreso</th>
              <th className="px-4 py-3 text-left">Mandante</th>
              <th className="px-4 py-3 text-left">Respuesta</th>
              <th className="px-4 py-3 text-left">Estado</th>
              <th className="px-4 py-3 text-left">Acciones</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-border-base">
            {tareas.map((t) => (
              <Fragment key={t.id}>
                <tr className={`align-top odd:bg-surface even:bg-surface-secondary/30 hover:bg-primary-50/40 ${t.anulada ? 'bg-red-50/30 text-text-base/60' : ''}`}>
                  <td className="relative px-4 py-3">
                    <div className="flex items-center gap-2">
                      <p className="font-medium text-primary-700">{t.descripcion}</p>
                    </div>
                    <p className="mt-1 text-xs text-text-base/55">{t.observacion ?? '—'}</p>
                    {t.anulada && (
                      <p className="mt-1 inline-flex rounded-full border border-red-200 bg-red-50 px-2 py-0.5 text-[10px] font-semibold uppercase tracking-wide text-red-700">
                        Anulada
                      </p>
                    )}
                  </td>
                  <td className="px-4 py-3 text-text-base/70">{t.asignadoANombre ?? '—'}</td>
                  <td className="px-4 py-3 text-text-base/70">{t.fechaRespuesta ? formatDate(t.fechaRespuesta) : '—'}</td>
                  <td className="px-4 py-3 text-text-base/70">
                    {(() => {
                      const remaining = getRemainingDays(t);
                      if (remaining === null) return '—';
                      if (remaining < 0) return <span className="font-medium text-red-600">Atrasado {formatDays(remaining)}</span>;
                      return <span className="font-medium text-green-600">{formatDays(remaining)} restantes</span>;
                    })()}
                  </td>
                  <td className="px-4 py-3 min-w-0 md:min-w-40">
                    <div className="space-y-2">
                      <ProgressBar
                        percent={t.anulada ? 0 : (t.completada ? 100 : Math.min(90, (t.respuestas?.length ?? 0) * 30))}
                      />
                      <div className="text-xs text-text-base/45">
                        {(t.respuestas?.length ?? 0) > 0
                          ? `${t.respuestas?.length} avances`
                          : t.respuesta?.trim()
                            ? '1 avance'
                            : 'Sin avances'}
                      </div>
                    </div>
                  </td>
                  <td className="px-4 py-3 text-text-base/70">{t.mandanteNombre ?? currentUserName}</td>
                  <td className="px-4 py-3 text-text-base/70">
                    <button
                      type="button"
                      className="inline-flex items-center gap-1.5 rounded px-1.5 py-1 text-primary-700 hover:bg-primary-50 hover:text-primary-800"
                      onClick={() => toggleRowResponses(t.id)}
                      aria-expanded={expandedRows.has(t.id)}
                      aria-label={`Ver avances de ${t.descripcion}`}
                    >
                      <Icon name={expandedRows.has(t.id) ? 'chevron-up' : 'chevron-down'} size={14} />
                      <span>{advanceCount(t) > 0 ? `Avances (${advanceCount(t)})` : 'Avances'}</span>
                    </button>
                  </td>
                  <td className="px-4 py-3">
                    <Badge variant={t.anulada ? 'danger' : t.completada ? 'success' : 'warning'} size="sm">
                      {t.anulada ? 'Anulada' : t.completada ? 'Cumplida' : 'Pendiente'}
                    </Badge>
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex flex-wrap items-center justify-end gap-1.5">
                      <RowActionButton
                        label="Agregar avance"
                        name="plus"
                        onClick={() => openResponse(t)}
                        disabled={!canRespond(t) || t.completada}
                      />
                      <RowActionButton
                        label="Dar por cumplida"
                        name="check-circle"
                        onClick={() => openResponse(t, true)}
                        disabled={!canRespond(t) || t.completada}
                      />
                      {canEdit(t) && (
                        <RowActionButton label="Modificar Tarea (solo Mandante)" name="edit" onClick={() => openEdit(t)} />
                      )}
                      {canEdit(t) && (
                        <RowActionButton
                          label="Anular tarea"
                          name="trash"
                          danger
                          disabled={loading || pendingAnnul !== null}
                          onClick={() => setPendingAnnul({ tarea: t, kind: 'parent', parent: null })}
                        />
                      )}
                    </div>
                  </td>
                </tr>
                {expandedRows.has(t.id) && (
                  <tr className="bg-surface-secondary/20">
                    <td colSpan={9} className="px-4 py-3">
                      <div className="animate-[slideDown_150ms_ease-out] overflow-hidden">
                        {renderResponseAccordion(t)}
                      </div>
                    </td>
                  </tr>
                )}
              </Fragment>
            ))}
          </tbody>
        </table>
        </div>
      </div>

      <ModalDialog
        open={mode !== null}
        title={modalTitle}
        onClose={closeModal}
        size="lg"
        footer={(
          <>
            <Button variant="secondary" size="sm" onClick={closeModal}>Cancelar</Button>
            <Button variant="primary" size="sm" loading={loading} onClick={handleSubmit} disabled={saveDisabled}>
              Guardar
            </Button>
          </>
        )}
      >
        {renderBody()}
      </ModalDialog>

      <ModalDialog
        open={pendingAnnul !== null}
        title={pendingAnnul?.kind === 'child' ? 'Anular Tarea Hija' : 'Anular Tarea'}
        onClose={closeAnnulConfirm}
        size="md"
        footer={(
          <>
            <Button variant="secondary" size="sm" onClick={closeAnnulConfirm}>Cancelar</Button>
            <Button variant="danger" size="sm" loading={loading} onClick={() => { void confirmAnnul(); }}>
              Anular
            </Button>
          </>
        )}
      >
        <p className="text-sm text-text-base/70">
          {pendingAnnul?.kind === 'child'
            ? '¿Seguro que querés anular esta tarea hija?'
            : '¿Seguro que querés anular esta tarea?'}
        </p>
      </ModalDialog>
    </div>
  );
}

function toDateInputValue(date: Date) {
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
  return local.toISOString().slice(0, 10);
}

// ─── Tab: Adjuntos ───────────────────────────────────────────────────────────

export function AdjuntosTab({ adjuntos }: { adjuntos: AdjuntoDetalle[] }) {
  if (!adjuntos.length) return <Empty msg="Sin adjuntos." />;
  return (
    <ul className="divide-y divide-border-base">
      {adjuntos.map((a) => (
        <li key={a.id} className="flex items-center justify-between py-2">
          <div className="flex items-center gap-2">
            <span className="text-lg">{'\uD83D\uDCCE'}</span>
            <div>
              <p className="text-sm font-medium text-text-base">{a.nombreArchivo}</p>
              <p className="text-xs text-text-base/45">{formatBytes(a.tamano)} \u00B7 {formatDate(a.creadoEn)}</p>
            </div>
          </div>
          <a href={a.url} target="_blank" rel="noopener noreferrer"
            className="text-xs text-primary-700 hover:underline">Descargar</a>
        </li>
      ))}
    </ul>
  );
}

// ─── Tab: Observaciones ──────────────────────────────────────────────────────

export function ObservacionesTab({ observaciones }: { observaciones: ObservacionDetalle[] }) {
  if (!observaciones.length) return <Empty msg="Sin observaciones." />;
  return (
    <ul className="space-y-3">
      {observaciones.map((o) => (
        <li key={o.id} className="rounded-lg border border-border-base bg-surface p-3 shadow-sm">
          <div className="flex items-center justify-between mb-1">
            <span className="text-xs font-medium text-text-base/70">{o.nombreUsuario}</span>
            <span className="text-xs text-text-base/45">{formatDate(o.creadoEn)}</span>
          </div>
          <p className="text-sm text-text-base">{o.texto}</p>
        </li>
      ))}
    </ul>
  );
}

// ─── Tab: Referencias ────────────────────────────────────────────────────────

export function ReferenciasTab({ referencias }: { referencias: ReferenciaDetalle[] }) {
  if (!referencias.length) return <Empty msg="Sin referencias." />;
  return (
    <ul className="space-y-2">
      {referencias.map((r) => (
        <li key={r.id} className="flex items-center gap-2 text-sm text-text-base">
          <span>{'\uD83D\uDD17'}</span>
          <span className="font-mono text-xs text-primary-700">{r.documentoReferenciadoId}</span>
          <span className="text-xs text-text-base/45">\u00B7 {formatDate(r.creadoEn)}</span>
        </li>
      ))}
    </ul>
  );
}

// ─── Tab: Documento Online ──────────────────────────────────────────────────

export function DocumentoOnlineTab({ data }: { data: TDocumentoDetalle }) {
  const {
    data: config,
    isLoading,
    isError,
  } = useDocumentoOnlineConfig(data.id);

  if (isLoading) {
    return (
      <div className="flex justify-center py-12">
        <Spinner size="lg" />
        <span className="ml-3 text-sm text-text-base/55">Verificando disponibilidad del editor...</span>
      </div>
    );
  }

  if (isError || !config) {
    return (
      <div className="rounded border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base">
        Este documento no tiene una plantilla de documento online disponible.
      </div>
    );
  }

  return (
    <div className="space-y-4">
      <DocumentEditor config={config} />
      <details className="mt-4">
        <summary className="cursor-pointer text-sm font-medium text-primary-700 hover:text-primary-800">
          Historial de versiones
        </summary>
        <div className="mt-2">
          <VersionHistoryPanel documentoId={data.id} />
        </div>
      </details>
    </div>
  );
}

// ─── Tab: Historial ──────────────────────────────────────────────────────────

export function HistorialTab({ historial }: { historial: MovimientoDetalle[] }) {
  if (!historial.length) return <Empty msg="Sin movimientos registrados." />;
  return (
    <ol className="relative space-y-4 border-l border-border-base pl-4">
      {historial.map((m) => (
        <li key={m.id} className="relative">
          <div className="absolute -left-[21px] top-1 h-3 w-3 rounded-full border-2 border-primary-400 bg-surface" />
          <p className="text-xs text-text-base/45">{formatDate(m.fechaMovimiento)}</p>
          <p className="text-sm font-medium text-text-base">
            <span className="mr-1 font-semibold text-primary-700">{m.accion}</span>
            por {m.nombreUsuario}
          </p>
          {m.nombreDestinatario && (
            <p className="text-xs text-text-base/55">{'\u2192'} {m.nombreDestinatario}</p>
          )}
          {m.observacion && (
            <p className="mt-0.5 text-xs italic text-text-base/55">"{m.observacion}"</p>
          )}
        </li>
      ))}
    </ol>
  );
}

