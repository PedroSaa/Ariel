import { useMemo, useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import DocDetailTemplate from '../templates/DocDetailTemplate';
import TabPanel, { type Tab } from './TabPanel';
import ActionBar from './ActionBar';
import Badge from '../atoms/Badge';
import BadgeGroup from '../molecules/BadgeGroup';
import Spinner from '../atoms/Spinner';
import { EstadoBadge } from './DataGrid';
import { getDocumentoDetalle } from '../../lib/api/bandeja';
import { buildDocDetailTabs } from './docDetailTabs.config';
import type { BandejaItem, AccionBandeja, RolUsuario } from '../../types/bandeja';

interface InboxDocumentDetailProps {
  row: BandejaItem;
  userRole: RolUsuario;
  onAction: (accion: AccionBandeja, ids: string[]) => void;
}

function formatDate(iso: string) {
  return new Date(iso).toLocaleDateString('es-CL');
}

export default function InboxDocumentDetail({ row, userRole, onAction }: InboxDocumentDetailProps) {
  const { data, isLoading, isError } = useQuery({
    queryKey: ['inbox-document-detail', row.id],
    queryFn: () => getDocumentoDetalle(row.id),
    staleTime: 30_000,
  });
  const [activeTab, setActiveTab] = useState('info');

  const tabs: Tab[] = useMemo(() => {
    if (!data) return [];
    return buildDocDetailTabs(data).map((tab) => ({
      id: tab.id,
      label: tab.label,
      icon: tab.icon,
      count: tab.count,
      content: tab.content,
      visible: tab.visible,
    }));
  }, [data]);

  const visibleTabs = useMemo(() => tabs.filter((tab) => tab.visible !== false), [tabs]);
  const resolvedActiveTab = useMemo(() => {
    if (!visibleTabs.length) return activeTab;
    return visibleTabs.some((tab) => tab.id === activeTab) ? activeTab : visibleTabs[0].id;
  }, [activeTab, visibleTabs]);

  if (isLoading) {
    return (
      <div className="px-4 py-6">
        <div className="flex justify-center rounded border border-border-base bg-surface p-6">
          <Spinner />
        </div>
      </div>
    );
  }

  if (isError || !data) {
    return (
      <div className="px-4 py-6">
        <div className="rounded border border-border-base bg-surface p-4 text-sm text-text-base/60">
          No se pudo cargar el detalle del documento.
        </div>
      </div>
    );
  }

  const header = (
    <div className="space-y-4">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="space-y-2">
          <div className="flex flex-wrap items-center gap-2">
            <Badge variant="neutral" size="sm">{data.numero}</Badge>
            <Badge variant="neutral" size="sm">{data.formato}</Badge>
            <Badge variant="neutral" size="sm">Correlativo {data.correlativo}</Badge>
            {data.prioridad === 'Alta' && <Badge variant="danger" size="sm">Prioridad alta</Badge>}
          </div>
          <h3 className="text-lg font-semibold text-text-base">{data.materia}</h3>
          <p className="text-sm text-text-base/65">
            {data.remitente || 'Interno'}
            {data.nombreDestinatario ? ` · ${data.nombreDestinatario}` : ''}
          </p>
        </div>

        <div className="flex flex-wrap items-center gap-2">
          <EstadoBadge estado={data.estado} />
          <Badge variant="neutral" size="sm">{formatDate(data.fechaDocumento)}</Badge>
          <Badge variant={row.destacado ? 'warning' : 'neutral'} size="sm">
            {row.destacado ? 'Destacado' : 'Normal'}
          </Badge>
        </div>
      </div>

      <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
        <div className="rounded-lg border border-border-base bg-surface-secondary px-3 py-2.5">
          <dt className="text-xs font-medium uppercase tracking-wide text-text-base/55">Departamento destino</dt>
          <dd className="mt-1 text-sm text-text-base">{data.nombreDepartamentoDestino ?? '—'}</dd>
        </div>
        <div className="rounded-lg border border-border-base bg-surface-secondary px-3 py-2.5">
          <dt className="text-xs font-medium uppercase tracking-wide text-text-base/55">Creador</dt>
          <dd className="mt-1 text-sm text-text-base">{data.nombreCreador ?? '—'}</dd>
        </div>
        <div className="rounded-lg border border-border-base bg-surface-secondary px-3 py-2.5">
          <dt className="text-xs font-medium uppercase tracking-wide text-text-base/55">Prioridad</dt>
          <dd className="mt-1 text-sm text-text-base">{data.prioridad}</dd>
        </div>
        <div className="rounded-lg border border-border-base bg-surface-secondary px-3 py-2.5">
          <dt className="text-xs font-medium uppercase tracking-wide text-text-base/55">Indicadores</dt>
          <dd className="mt-1"><BadgeGroup indicadores={row.indicadores} /></dd>
        </div>
      </div>
    </div>
  );

  return (
    <div className="px-3 py-3 sm:px-4">
      <DocDetailTemplate
        header={header}
        actionBar={<ActionBar selectedIds={[row.id]} onAction={onAction} userRole={userRole} />}
        tabs={
          <TabPanel
            tabs={visibleTabs}
            activeTab={resolvedActiveTab}
            onTabChange={(tabId) => setActiveTab(tabId)}
          />
        }
      />
    </div>
  );
}
