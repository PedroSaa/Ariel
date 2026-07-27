import { type ReactNode } from 'react';
import {
  AdjuntosTab,
  DocumentoOnlineTab,
  DocumentoTab,
  HistorialTab,
  InfoTab,
  ObservacionesTab,
  ReferenciasTab,
  TareasTab,
} from './DocDetailTabs';
import type { DocumentoDetalle as TDocumentoDetalle } from '../../types/bandeja';

const TabIcon = ({ children }: { children: ReactNode }) => (
  <span className="inline-flex h-4.5 w-4.5 items-center justify-center text-current">{children}</span>
);

const InfoIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><circle cx="8" cy="8" r="6.5" /><path d="M8 7v4" strokeLinecap="round" /><path d="M8 4.5h.01" strokeLinecap="round" /></svg></TabIcon>;
const DocIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M4 2.5h4.5L12 6v7.5a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1v-11a1 1 0 0 1 1-1z" /><path d="M8.5 2.5V6H12" strokeLinecap="round" strokeLinejoin="round" /></svg></TabIcon>;
const TaskIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M3 2.75h10a.75.75 0 0 1 .75.75v9.5a.75.75 0 0 1-.75.75H3a.75.75 0 0 1-.75-.75v-9.5A.75.75 0 0 1 3 2.75z" /><path d="M5 6.5l1.25 1.25L10.5 3.5" strokeLinecap="round" strokeLinejoin="round" /></svg></TabIcon>;
const AttachmentIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M6.25 8.5l4.5-4.5a1.75 1.75 0 0 1 2.5 2.5l-5.5 5.5a3 3 0 1 1-4.25-4.25l5-5a2.25 2.25 0 0 1 3.18 3.18l-4.3 4.3" strokeLinecap="round" strokeLinejoin="round" /></svg></TabIcon>;
const OnlineIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M2.5 8a5.5 5.5 0 1 1 11 0" strokeLinecap="round" /><path d="M8 8V3.5" strokeLinecap="round" /><path d="M5.25 8h5.5" strokeLinecap="round" /></svg></TabIcon>;
const NotesIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M2.25 3.5A1.25 1.25 0 0 1 3.5 2.25h9A1.25 1.25 0 0 1 13.75 3.5v6.5a1.25 1.25 0 0 1-1.25 1.25H9.1L6.5 14.25v-3H3.5A1.25 1.25 0 0 1 2.25 10V3.5z" strokeLinejoin="round" /></svg></TabIcon>;
const RefIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M5.25 10.75 4 12a2 2 0 0 0 2.83 2.83l1.25-1.25" strokeLinecap="round" strokeLinejoin="round" /><path d="M10.75 5.25 12 4A2 2 0 1 0 9.17 1.17L7.92 2.42" strokeLinecap="round" strokeLinejoin="round" /><path d="M6 10l4-4" strokeLinecap="round" /></svg></TabIcon>;
const HistoryIcon = () => <TabIcon><svg viewBox="0 0 16 16" fill="none" stroke="currentColor" strokeWidth="1.8" className="h-4.5 w-4.5"><path d="M8 3v5l3 1.75" strokeLinecap="round" strokeLinejoin="round" /><circle cx="8" cy="8" r="6.25" /></svg></TabIcon>;

export function buildDocDetailTabs(data: TDocumentoDetalle): Array<{
  id: string;
  label: string;
  icon?: ReactNode;
  count?: number;
  content: ReactNode;
  visible?: boolean;
}> {
  const hasDocumentoOnline = data.tieneDocumentoOnline === true;

  return [
    { id: 'info', label: 'Info', icon: <InfoIcon />, content: <InfoTab data={data} /> },
    { id: 'documento', label: 'Documento', icon: <DocIcon />, content: <DocumentoTab data={data} /> },
    { id: 'tareas', label: 'Tareas', icon: <TaskIcon />, count: data.tareas.length, content: <TareasTab documentId={data.id} tareas={data.tareas} /> },
    { id: 'adjuntos', label: 'Adjuntos', icon: <AttachmentIcon />, count: data.adjuntos.length, content: <AdjuntosTab adjuntos={data.adjuntos} /> },
    { id: 'doconline', label: 'Doc. Online', icon: <OnlineIcon />, visible: hasDocumentoOnline, content: <DocumentoOnlineTab data={data} /> },
    { id: 'observaciones', label: 'Observaciones', icon: <NotesIcon />, count: data.observaciones.length, content: <ObservacionesTab observaciones={data.observaciones} /> },
    { id: 'referencias', label: 'Referencias', icon: <RefIcon />, count: data.referencias.length, content: <ReferenciasTab referencias={data.referencias} /> },
    { id: 'historial', label: 'Historial', icon: <HistoryIcon />, count: data.historial.length, content: <HistorialTab historial={data.historial} /> },
  ];
}
