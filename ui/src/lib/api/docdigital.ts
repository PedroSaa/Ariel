import http from '../http';
import type {
  DocDigitalBandejaItem,
  PaginatedDocDigitalResponse,
  DocDigitalDocumentoDto,
  RegistrarDocDigitalRequest,
  EnviarDocDigitalRequest,
  RefreshTrackingRequest,
  RefreshTrackingResult,
  DocDigitalFilters,
} from '../../types/docdigital';

// ─── Inbox (bandeja DocDigital) ──────────────────────────────────────────────

export async function getDocDigitalBandeja(): Promise<DocDigitalBandejaItem[]> {
  const { data } = await http.get<DocDigitalBandejaItem[]>('/docdigital/bandeja');
  return data;
}

// ─── List registered documents (paginated + filterable) ───────────────────────

export async function listDocDigitalDocumentos(
  params: DocDigitalFilters,
): Promise<PaginatedDocDigitalResponse> {
  const cleanParams: Record<string, string | number | undefined> = {
    estado: params.estado || undefined,
    fechaDesde: params.fechaDesde || undefined,
    fechaHasta: params.fechaHasta || undefined,
    pagina: params.pagina,
    tamanoPagina: params.tamanoPagina,
  };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedDocDigitalResponse>(
    '/docdigital/documentos',
    { params: cleanParams },
  );
  return data;
}

// ─── Register a document from the DocDigital inbox ────────────────────────────

export async function registrarDocDigital(
  req: RegistrarDocDigitalRequest,
): Promise<DocDigitalDocumentoDto> {
  const { data } = await http.post<DocDigitalDocumentoDto>(
    '/docdigital/registrar',
    req,
  );
  return data;
}

// ─── Send a signed document to DocDigital ─────────────────────────────────────

export async function enviarDocDigital(
  req: EnviarDocDigitalRequest,
): Promise<DocDigitalDocumentoDto> {
  const { data } = await http.post<DocDigitalDocumentoDto>(
    '/docdigital/enviar',
    req,
  );
  return data;
}

// ─── Download official PDF ────────────────────────────────────────────────────

export async function getDocDigitalPdfUrl(id: string): Promise<string> {
  // Return a blob URL that can be used to trigger a browser download.
  // The actual download is handled by the browser because the backend returns
  // application/pdf with Content-Disposition.
  const response = await http.get(`/docdigital/documentos/${id}/pdf`, {
    responseType: 'blob',
  });
  const blob = response.data as Blob;
  return URL.createObjectURL(blob);
}

// ─── Force tracking refresh ──────────────────────────────────────────────────

export async function refreshTracking(
  req?: RefreshTrackingRequest,
): Promise<RefreshTrackingResult> {
  const { data } = await http.post<RefreshTrackingResult>(
    '/docdigital/tracking/refresh',
    req ?? {},
  );
  return data;
}
