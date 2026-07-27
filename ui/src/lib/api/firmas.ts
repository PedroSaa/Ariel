import http from '../http';
import type {
  FirmaTicketDetalle,
  FirmaTicketResumen,
  SolicitarFirmaRequest,
  SolicitarFirmaResponse,
  PagedResult,
  HistorialFirmasParams,
} from '../../types/firmas';

export async function solicitarFirma(
  data: SolicitarFirmaRequest,
): Promise<SolicitarFirmaResponse> {
  const { data: res } = await http.post<SolicitarFirmaResponse>(
    '/firmas/tickets',
    data,
  );
  return res;
}

export async function validarFirma(ticketId: string): Promise<FirmaTicketDetalle> {
  const { data } = await http.post<FirmaTicketDetalle>(
    `/firmas/tickets/${ticketId}/validate`,
  );
  return data;
}

export async function getFirmaTicket(ticketId: string): Promise<FirmaTicketDetalle> {
  const { data } = await http.get<FirmaTicketDetalle>(
    `/firmas/tickets/${ticketId}`,
  );
  return data;
}

export async function getHistorialFirmas(
  params: HistorialFirmasParams = {},
): Promise<PagedResult<FirmaTicketResumen>> {
  const query: Record<string, string | number | undefined> = {
    documentoId: params.documentoId,
    estado: params.estado,
    solicitadoPor: params.solicitadoPor,
    pageNumber: params.pageNumber,
    pageSize: params.pageSize,
  };

  // Remove undefined keys
  Object.keys(query).forEach((k) => query[k] === undefined && delete query[k]);

  const { data } = await http.get<PagedResult<FirmaTicketResumen>>(
    '/firmas/historial',
    { params: query },
  );
  return data;
}
