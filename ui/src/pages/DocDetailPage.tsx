import { useMemo, useState } from 'react';
import { useParams, useSearchParams, Link } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { getDocumentoDetalle } from '../lib/api/documentos';
import DocDetailTemplate from '../components/templates/DocDetailTemplate';
import TabPanel, { type Tab } from '../components/organisms/TabPanel';
import Badge from '../components/atoms/Badge';
import Spinner from '../components/atoms/Spinner';
import { buildDocDetailTabs } from '../components/organisms/docDetailTabs.config';
import Breadcrumb from '../components/molecules/Breadcrumb';
import type { EstadoDocumento } from '../types/bandeja';

const ESTADO_VARIANT: Record<string, 'success' | 'warning' | 'danger' | 'info' | 'neutral' | 'default'> = {
  Pendiente: 'warning',
  Recibido: 'neutral',
  EnProceso: 'success',
  Firmado: 'default',
  Despachado: 'info',
  Archivado: 'neutral',
  Anulado: 'danger',
  Cerrado: 'neutral',
};

export default function DocDetailPage() {
  const { id } = useParams<{ id: string }>();
  const [searchParams, setSearchParams] = useSearchParams();
  const initialTab = searchParams.get('tab') ?? undefined;
  const [activeTab, setActiveTab] = useState(initialTab ?? 'info');

  const { data, isLoading, isError, error } = useQuery({
    queryKey: ['documento-detalle', id],
    queryFn: () => getDocumentoDetalle(id!),
    enabled: !!id,
    staleTime: 30_000,
  });

  const tabs: Tab[] = useMemo(() => {
    if (!data) return [];
    return buildDocDetailTabs(data).map((t) => ({
      ...t,
      id: t.id,
      label: t.label,
      icon: t.icon,
      count: t.count,
      content: t.content,
      visible: t.visible,
    }));
  }, [data]);

  // Fallback: if the URL tab param points to a hidden tab, use the first visible tab
  const actualActiveTab = useMemo(() => {
    if (!tabs.length) return activeTab;
    const visibleTabs = tabs.filter((t) => t.visible !== false);
    if (visibleTabs.length === 0) return activeTab;
    return visibleTabs.some((t) => t.id === activeTab) ? activeTab : visibleTabs[0].id;
  }, [tabs, activeTab]);

  const handleTabChange = (tabId: string) => {
    setActiveTab(tabId);
    const next = new URLSearchParams(searchParams);
    next.set('tab', tabId);
    setSearchParams(next, { replace: true });
  };

  const is404 = error && (error as { response?: { status?: number } })?.response?.status === 404;

  if (isLoading) {
    return (
      <div className="flex justify-center py-12">
        <Spinner size="lg" />
      </div>
    );
  }

  if (is404) {
    return (
      <div className="flex flex-col items-center justify-center py-16 gap-4">
        <p className="text-lg font-semibold text-gray-700">Documento no encontrado</p>
        <p className="text-sm text-gray-500">El documento con ID {id} no existe o fue eliminado.</p>
        <Link to="/documentos" className="text-sm text-blue-600 hover:underline">Volver a Consulta</Link>
      </div>
    );
  }

  if (isError) {
    return (
      <div className="rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
        Error al cargar el detalle del documento.
      </div>
    );
  }

  if (!data) return null;

  const estado = data.estado as EstadoDocumento;

  const header = (
    <div className="flex flex-col gap-2">
      <Breadcrumb
        items={[
          { label: 'Documentos', to: '/documentos' },
          { label: `${data.formato}-${data.correlativo}` },
        ]}
      />
      <div className="flex items-center gap-3 flex-wrap">
        <h2 className="text-lg font-semibold text-gray-800">
          {data.formato}-{data.correlativo}: {data.materia}
        </h2>
        <Badge variant={ESTADO_VARIANT[estado] ?? 'neutral'}>{data.estado}</Badge>
        <Badge variant="neutral">{data.formato}</Badge>
        {data.prioridad === 'Alta' && <Badge variant="danger">{data.prioridad}</Badge>}
      </div>
      <p className="text-sm text-gray-500">
        Remitente: {data.remitente || 'Interno'}
        {data.nombreDestinatario && ` · Destinatario: ${data.nombreDestinatario}`}
        {data.nombreDepartamentoDestino && ` · ${data.nombreDepartamentoDestino}`}
      </p>
    </div>
  );

  return (
    <DocDetailTemplate
      header={header}
      tabs={
        <TabPanel
          tabs={tabs}
          activeTab={actualActiveTab}
          onTabChange={handleTabChange}
        />
      }
    />
  );
}
