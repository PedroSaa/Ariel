import { useMemo, useState } from 'react';
import { Link, useNavigate, useParams } from 'react-router-dom';
import Badge from '../components/atoms/Badge';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import ModalDialog from '../components/organisms/ModalDialog';
import TabPanel, { type Tab } from '../components/organisms/TabPanel';
import Timeline from '../components/organisms/Timeline';
import Spinner from '../components/atoms/Spinner';
import Breadcrumb from '../components/molecules/Breadcrumb';
import AlertToast from '../components/molecules/AlertToast';
import { useCerrarOirs, useDerivarOirsInterno, useOirsDetail, useOirsTrazabilidad, useResponderOirs } from '../hooks/useOirs';
import type { OirsRespuestaDto, OirsTrazabilidadItemDto } from '../types/oirs';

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
  return Number.isNaN(date.getTime()) ? value : date.toLocaleString('es-CL');
}

function buildTimelineEntries(items: OirsTrazabilidadItemDto[]) {
  return items.map((item) => ({
    id: item.id,
    date: item.ocurridoEn,
    title: `${item.accion} · ${item.estadoNuevo}`,
    description: item.detalle ?? item.estadoAnterior ?? undefined,
    actor: item.usuarioId,
  }));
}

function RespuestaCard({ respuesta }: { respuesta: OirsRespuestaDto }) {
  return (
    <div className="space-y-2 rounded border border-border-base bg-surface p-3">
      <div className="flex items-center justify-between gap-2 text-xs text-text-base/45">
        <span className="font-medium text-text-base/70">{formatDate(respuesta.registradaEn)}</span>
        <span className="font-mono">{respuesta.usuarioId}</span>
      </div>
      <p className="whitespace-pre-wrap text-sm text-text-base">{respuesta.textoRespuesta}</p>
      {respuesta.referenciaDocumento && <p className="text-xs text-text-base/45">Referencia: {respuesta.referenciaDocumento}</p>}
    </div>
  );
}

export default function OirsDetailPage() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const [activeTab, setActiveTab] = useState('resumen');
  const [toast, setToast] = useState<{ type: 'success' | 'error' | 'info'; message: string } | null>(null);
  const [modal, setModal] = useState<'derivar' | 'responder' | 'cerrar' | null>(null);
  const [unidadDestino, setUnidadDestino] = useState('');
  const [observacion, setObservacion] = useState('');
  const [respuestaOficial, setRespuestaOficial] = useState('');
  const [referenciaDocumento, setReferenciaDocumento] = useState('');
  const [observacionCierre, setObservacionCierre] = useState('');

  const detailQuery = useOirsDetail(id ?? null);
  const trazabilidadQuery = useOirsTrazabilidad(id ?? null);
  const derivarMutation = useDerivarOirsInterno();
  const responderMutation = useResponderOirs();
  const cerrarMutation = useCerrarOirs();

  const detail = detailQuery.data;
  const trazabilidad = trazabilidadQuery.data ?? detail?.historial ?? [];

  const tabs: Tab[] = useMemo(() => {
    if (!detail) return [];
    return [
      {
        id: 'resumen',
        label: 'Resumen',
        content: (
          <div className="grid gap-4 md:grid-cols-2">
            <div className="space-y-3 rounded border border-border-base bg-surface p-4">
              <h3 className="text-sm font-semibold text-text-base/70">Datos generales</h3>
              <p className="text-sm text-text-base/65"><span className="font-medium">Solicitante:</span> {detail.solicitanteNombre}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Materia:</span> {detail.materia}</p>
              <p className="text-sm whitespace-pre-wrap text-text-base/65"><span className="font-medium">Descripción:</span> {detail.descripcion ?? '—'}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Unidad destino:</span> {detail.unidadDestino ?? '—'}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Estado:</span> <Badge variant={ESTADO_VARIANT[detail.estado] ?? 'neutral'}>{detail.estado}</Badge></p>
            </div>

            <div className="space-y-3 rounded border border-border-base bg-surface p-4">
              <h3 className="text-sm font-semibold text-text-base/70">Trazabilidad rápida</h3>
              <p className="text-sm text-text-base/65"><span className="font-medium">Creado:</span> {formatDate(detail.creadoEn)}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Actualizado:</span> {formatDate(detail.actualizadoEn)}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Derivado:</span> {formatDate(detail.derivadoEn)}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Respondido:</span> {formatDate(detail.respondidoEn)}</p>
              <p className="text-sm text-text-base/65"><span className="font-medium">Cerrado:</span> {formatDate(detail.cerradoEn)}</p>
            </div>

            <div className="space-y-3 rounded border border-border-base bg-surface p-4 md:col-span-2">
              <h3 className="text-sm font-semibold text-text-base/70">Respuesta oficial</h3>
              {detail.respuestaOficial ? (
                <p className="whitespace-pre-wrap text-sm text-text-base">{detail.respuestaOficial}</p>
              ) : (
                <p className="text-sm text-text-base/45">Sin respuesta oficial todavía.</p>
              )}
            </div>
          </div>
        ),
      },
      {
        id: 'trazabilidad',
        label: 'Trazabilidad',
        count: trazabilidad.length,
        content: <Timeline entries={buildTimelineEntries(trazabilidad)} emptyMessage="Sin movimientos registrados todavía." />,
      },
      {
        id: 'respuestas',
        label: 'Respuestas',
        count: detail.respuestas.length,
        content: detail.respuestas.length > 0 ? (
          <div className="space-y-3">
            {detail.respuestas.map((respuesta) => <RespuestaCard key={respuesta.id} respuesta={respuesta} />)}
          </div>
        ) : (
          <div className="p-6 text-center text-sm text-text-base/45">No hay respuestas registradas.</div>
        ),
      },
    ];
  }, [detail, trazabilidad]);

  const handleSubmit = async () => {
    if (!detail || !id || !modal) return;
    try {
      if (modal === 'derivar') {
        await derivarMutation.mutateAsync({ id, req: { unidadDestino: unidadDestino || undefined, observacion: observacion || undefined } });
        setToast({ type: 'success', message: 'Derivación registrada.' });
      }
      if (modal === 'responder') {
        await responderMutation.mutateAsync({ id, req: { respuestaOficial, referenciaDocumento: referenciaDocumento || undefined } });
        setToast({ type: 'success', message: 'Respuesta registrada.' });
      }
      if (modal === 'cerrar') {
        await cerrarMutation.mutateAsync({ id });
        setToast({ type: 'success', message: 'Solicitud cerrada.' });
      }
      setModal(null);
      setObservacion('');
      setUnidadDestino('');
      setRespuestaOficial('');
      setReferenciaDocumento('');
      setObservacionCierre('');
    } catch (error) {
      const message = (error as { userMessage?: string })?.userMessage ?? 'No se pudo completar la acción.';
      setToast({ type: 'error', message });
    }
  };

  if (detailQuery.isLoading) {
    return <div className="flex justify-center py-12"><Spinner size="lg" /></div>;
  }

  const is404 = detailQuery.error && (detailQuery.error as { response?: { status?: number } })?.response?.status === 404;

  if (is404) {
    return (
      <div className="space-y-3 text-center py-12">
        <p className="text-lg font-semibold text-text-base/70">Solicitud OIRS no encontrada</p>
        <p className="text-sm text-text-base/55">El caso solicitado no existe o fue eliminado.</p>
        <Button variant="secondary" size="sm" onClick={() => navigate('/oirs')}>Volver al listado</Button>
      </div>
    );
  }

  if (detailQuery.isError || !detail) {
    return <div className="rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">Error al cargar el detalle OIRS.</div>;
  }

  return (
    <div className="space-y-4">
      <Breadcrumb items={[{ label: 'OIRS', to: '/oirs' }, { label: detail.codigoSeguimiento }]} />

      <div className="flex flex-wrap items-center justify-between gap-3">
        <div className="space-y-1">
          <div className="flex flex-wrap items-center gap-2">
            <h2 className="text-lg font-semibold text-text-base">{detail.codigoSeguimiento}</h2>
            <Badge variant={ESTADO_VARIANT[detail.estado] ?? 'neutral'}>{detail.estado}</Badge>
          </div>
          <p className="text-sm text-text-base/55">{detail.solicitanteNombre} · {detail.materia}</p>
        </div>
        <div className="flex flex-wrap gap-2">
          <Button variant="secondary" size="sm" onClick={() => { setUnidadDestino(''); setObservacion(''); setModal('derivar'); }}>Derivar interno</Button>
          <Button variant="primary" size="sm" onClick={() => { setRespuestaOficial(''); setReferenciaDocumento(''); setModal('responder'); }}>Responder</Button>
          <Button variant="danger" size="sm" onClick={() => { setObservacionCierre(''); setModal('cerrar'); }}>Cerrar</Button>
        </div>
      </div>

      <div className="flex items-center justify-between gap-3 rounded border border-border-base bg-surface px-4 py-3 text-sm">
        <span className="text-text-base/55">Creado {formatDate(detail.creadoEn)} · Actualizado {formatDate(detail.actualizadoEn)}</span>
        <Link to="/oirs/oficina" className="text-primary-700 hover:underline">Ver oficina</Link>
      </div>

      <TabPanel tabs={tabs} activeTab={activeTab} onTabChange={setActiveTab} />

      <ModalDialog
        open={modal === 'derivar'}
        title="Derivar internamente"
        onClose={() => setModal(null)}
        footer={(
          <>
            <Button variant="secondary" size="sm" onClick={() => setModal(null)}>Cancelar</Button>
            <Button variant="primary" size="sm" loading={derivarMutation.isPending} onClick={handleSubmit}>Confirmar</Button>
          </>
        )}
      >
        <div className="space-y-3">
          <Input placeholder="Unidad destino" value={unidadDestino} onChange={(e) => setUnidadDestino(e.target.value)} />
          <textarea
            rows={4}
            placeholder="Observación"
            value={observacion}
            onChange={(e) => setObservacion(e.target.value)}
            className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500"
          />
        </div>
      </ModalDialog>

      <ModalDialog
        open={modal === 'responder'}
        title="Registrar respuesta"
        onClose={() => setModal(null)}
        footer={(
          <>
            <Button variant="secondary" size="sm" onClick={() => setModal(null)}>Cancelar</Button>
            <Button variant="primary" size="sm" loading={responderMutation.isPending} onClick={handleSubmit} disabled={!respuestaOficial.trim()}>Confirmar</Button>
          </>
        )}
      >
        <div className="space-y-3">
          <textarea
            rows={5}
            placeholder="Respuesta oficial"
            value={respuestaOficial}
            onChange={(e) => setRespuestaOficial(e.target.value)}
            className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500"
          />
          <Input placeholder="Referencia documento (opcional)" value={referenciaDocumento} onChange={(e) => setReferenciaDocumento(e.target.value)} />
        </div>
      </ModalDialog>

      <ModalDialog
        open={modal === 'cerrar'}
        title="Cerrar solicitud"
        onClose={() => setModal(null)}
        footer={(
          <>
            <Button variant="secondary" size="sm" onClick={() => setModal(null)}>Cancelar</Button>
            <Button variant="danger" size="sm" loading={cerrarMutation.isPending} onClick={handleSubmit}>Cerrar</Button>
          </>
        )}
      >
        <div className="space-y-3">
          <p className="text-sm text-text-base/65">El cierre se ejecuta contra la API y puede fallar si todavía falta una respuesta completa.</p>
          <textarea
            rows={4}
            placeholder="Observación de cierre (opcional)"
            value={observacionCierre}
            onChange={(e) => setObservacionCierre(e.target.value)}
            className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500 focus:border-primary-500"
          />
        </div>
      </ModalDialog>

      {toast && <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />}
    </div>
  );
}
