import http from '../http';
import type { AlertaPlazo } from '../../types/despacho';

export async function despacharDocumento(documentoId: string, observacion?: string): Promise<void> {
  await http.post('/despacho', { documentoId, observacion });
}

export async function getAlertasPlazo(): Promise<AlertaPlazo[]> {
  const { data } = await http.get<AlertaPlazo[]>('/despacho/alertas-plazo');
  return data;
}
