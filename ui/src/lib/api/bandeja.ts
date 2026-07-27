import http from '../http';
import type {
  BandejaItem,
  FiltrosBandeja,
  PaginatedBandeja,
  SubBandeja,
  AccionBandeja,
  DerivarPayload,
  DocumentoDetalle,
} from '../../types/bandeja';

// ---------------------------------------------------------------------------
// API real — conecta con GET /api/bandeja y POST /api/bandeja/{id}/accion
// ---------------------------------------------------------------------------

export async function getBandeja(
  subBandeja: SubBandeja,
  filtros: FiltrosBandeja,
): Promise<PaginatedBandeja> {
  const params: Record<string, string | number | undefined> = {
    subBandeja,
    pagina: filtros.pagina,
    tamanoPagina: filtros.tamanoPagina,
    fechaDesde: filtros.fechaDesde,
    fechaHasta: filtros.fechaHasta,
    fechaDocumento: filtros.fechaDocumento,
    busqueda: filtros.busqueda,
    formato: filtros.formato,
    numero: filtros.numero,
    correlativo: filtros.correlativo,
    remitente: filtros.remitente,
    destinatario: filtros.destinatario,
    materia: filtros.materia,
    destinoInterno: filtros.destinoInterno,
    estado: filtros.estado,
    sortColumn: filtros.sortColumn,
    sortDirection: filtros.sortDirection,
  };

  // Eliminar undefined para no enviar params vacíos
  Object.keys(params).forEach((k) => params[k] === undefined && delete params[k]);

  const { data } = await http.get<PaginatedBandeja>('/bandeja', { params });
  return data;
}

export async function getDocumentoDetalle(id: string): Promise<DocumentoDetalle> {
  const { data } = await http.get<DocumentoDetalle>(`/bandeja/${id}/detalle`);
  return data;
}

export async function ejecutarAccion(
  accion: AccionBandeja,
  ids: string[],
  payload?: DerivarPayload,
): Promise<void> {
  // Las acciones de bandeja operan sobre un documento a la vez en la API REST,
  // pero el frontend puede seleccionar múltiples. Se envían en secuencia.
  await Promise.all(
    ids.map((id) => {
      if (accion === 'derivar' || accion === 'reenviar') {
        return http.post(`/bandeja/${id}/${accion}`, payload ?? {});
      }
      if (accion === 'devolver') {
        return http.post(`/bandeja/${id}/devolver`, { observacion: payload?.observacion });
      }
      return http.post(`/bandeja/${id}/${accion}`);
    }),
  );
}

// ---------------------------------------------------------------------------
// Mock data — solo para desarrollo sin backend. Importar desde aquí si se
// necesita usar: import { getBandejaMock } from './bandeja'
// ---------------------------------------------------------------------------

const FORMATOS = ['REC', 'PAR', 'MEM', 'OFI', 'RES', 'DES', 'CIR', 'INF'] as const;
const ESTADOS = ['Pendiente', 'Recibido', 'EnProceso', 'Firmado'] as const;
const REMITENTES = [
  'Ministerio de Salud', 'Contraloría Regional', 'Gobernación Provincial',
  'Dirección de Obras', 'Juzgado de Letras', 'SEREMI Educación',
  'Municipalidad de Santiago', 'Subdere',
];
const MATERIAS = [
  'Solicitud de informe técnico sobre pavimentación Av. Principal',
  'Resolución de aprobación de presupuesto anual 2024',
  'Decreto de nombramiento de personal contrata',
  'Memorándum sobre procedimientos internos RRHH',
  'Oficio respuesta a consulta ciudadana OIRS',
  'Circular informativa sobre nuevas disposiciones',
  'Informe de fiscalización obras menores',
  'Orden de compra materiales oficina',
];

function dateOffset(days: number) {
  const d = new Date();
  d.setDate(d.getDate() - days);
  return d.toISOString().split('T')[0];
}

const MOCK_ITEMS: BandejaItem[] = Array.from({ length: 60 }, (_, i) => ({
  id: `doc-${i + 1}`,
  correlativo: 1000 + i,
  numero: `${FORMATOS[i % FORMATOS.length]}-2024-${String(i + 1).padStart(4, '0')}`,
  fecha: dateOffset(i % 30),
  formato: FORMATOS[i % FORMATOS.length] as BandejaItem['formato'],
  remitente: REMITENTES[i % REMITENTES.length],
  destinatario: 'Oficina de Partes',
  estado: ESTADOS[i % ESTADOS.length] as BandejaItem['estado'],
  prioridad: i % 5 === 0 ? 'Alta' : i % 3 === 0 ? 'Media' : 'Baja',
  materia: MATERIAS[i % MATERIAS.length],
  destacado: i % 7 === 0,
  indicadores: {
    tieneTareas: Math.random() < 0.4,
    tieneImagen: Math.random() < 0.2,
    tieneAdjuntos: Math.random() < 0.6,
    tieneReferencias: Math.random() < 0.3,
    tieneObservaciones: Math.random() < 0.35,
    tieneFirma: Math.random() < 0.25,
  },
}));

const SUB_SETS: Record<SubBandeja, BandejaItem[]> = {
  principal: MOCK_ITEMS,
  docdigital: MOCK_ITEMS.filter((_, i) => i % 4 === 0).map((d) => ({ ...d, formato: 'OFI' as BandejaItem['formato'] })),
  email: MOCK_ITEMS.filter((_, i) => i % 5 === 0).map((d) => ({ ...d, formato: 'REC' as BandejaItem['formato'] })),
  facturas: MOCK_ITEMS.filter((_, i) => i % 6 === 0).map((d) => ({ ...d, formato: 'REC' as BandejaItem['formato'] })),
  oc: MOCK_ITEMS.filter((_, i) => i % 7 === 0).map((d) => ({ ...d, formato: 'ORD' as BandejaItem['formato'] })),
};

export async function getBandejaMock(subBandeja: SubBandeja, filtros: FiltrosBandeja): Promise<PaginatedBandeja> {
  await new Promise((r) => setTimeout(r, 400));
  let items = [...SUB_SETS[subBandeja]];
  if (filtros.busqueda) {
    const q = filtros.busqueda.toLowerCase();
    items = items.filter((d) =>
      d.materia.toLowerCase().includes(q) || d.remitente.toLowerCase().includes(q) || d.numero.toLowerCase().includes(q),
    );
  }
  if (filtros.fechaDesde) items = items.filter((d) => d.fecha >= filtros.fechaDesde!);
  if (filtros.fechaHasta) items = items.filter((d) => d.fecha <= filtros.fechaHasta!);
  if (filtros.formato) items = items.filter((d) => d.formato === filtros.formato);
  if (filtros.numero) items = items.filter((d) => d.numero.toLowerCase().includes(filtros.numero!.toLowerCase()));
  if (filtros.correlativo) items = items.filter((d) => d.correlativo === filtros.correlativo);
  if (filtros.materia) items = items.filter((d) => d.materia.toLowerCase().includes(filtros.materia!.toLowerCase()));
  const totalItems = items.length;
  const totalPaginas = Math.max(1, Math.ceil(totalItems / filtros.tamanoPagina));
  const pagina = Math.min(filtros.pagina, totalPaginas);
  const start = (pagina - 1) * filtros.tamanoPagina;
  return { items: items.slice(start, start + filtros.tamanoPagina), totalItems, pagina, totalPaginas };
}
