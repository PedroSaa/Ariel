import type { EstadoDocumento, TipoFormato } from './bandeja';

export type FlowType = 'LLEGAN' | 'CIRCULAN' | 'SALEN';

export interface CrearDocumentoRequest {
  flowType: FlowType;
  formato: TipoFormato;
  fechaDocumento: string;
  remitente: string;
  materia: string;
  destinatarioId?: string;
  departamentoDestinoId?: string;
}

export interface DocumentoCreadoResponse {
  id: string;
  correlativo: number;
  numero: string;
  estado: EstadoDocumento;
  flowType: FlowType;
  formato: TipoFormato;
  fechaDocumento: string;
  remitente: string;
  materia: string;
}
