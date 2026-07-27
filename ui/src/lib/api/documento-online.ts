import http from '../http';
import type {
  DocumentoOnlineConfig,
  DocumentoOnlineState,
  VersionDocumentoOnline,
  CampoDinamico,
  SaveResult,
  RestoreResult,
} from '../../types/documento-online';

// ─── Config ──────────────────────────────────────────────────────────────────

export async function getDocumentoOnlineConfig(
  documentoId: string,
): Promise<DocumentoOnlineConfig> {
  const { data } = await http.get<DocumentoOnlineConfig>(
    `/documentos/${documentoId}/online/config`,
  );
  return data;
}

// ─── Current State ───────────────────────────────────────────────────────────

export async function getDocumentoOnlineState(
  documentoId: string,
): Promise<DocumentoOnlineState> {
  const { data } = await http.get<DocumentoOnlineState>(
    `/documentos/${documentoId}/online`,
  );
  return data;
}

// ─── Versions ────────────────────────────────────────────────────────────────

export async function getDocumentoOnlineVersions(
  documentoId: string,
): Promise<VersionDocumentoOnline[]> {
  const { data } = await http.get<VersionDocumentoOnline[]>(
    `/documentos/${documentoId}/online/versions`,
  );
  return data;
}

// ─── Version Restore ─────────────────────────────────────────────────────────

export async function restoreVersion(
  documentoId: string,
  version: number,
): Promise<RestoreResult> {
  const { data } = await http.post<RestoreResult>(
    `/documentos/${documentoId}/online/versions/${version}/restore`,
  );
  return data;
}

// ─── PDF Export ──────────────────────────────────────────────────────────────

export async function exportDocumentoOnline(documentoId: string): Promise<Blob> {
  const { data } = await http.post<Blob>(
    `/documentos/${documentoId}/online/export`,
    null,
    { responseType: 'blob' },
  );
  return data;
}

export function downloadFile(blob: Blob, filename: string): void {
  const url = URL.createObjectURL(blob);
  const link = document.createElement('a');
  link.href = url;
  link.download = filename;
  document.body.appendChild(link);
  link.click();
  document.body.removeChild(link);
  URL.revokeObjectURL(url);
}

// ─── Fields ──────────────────────────────────────────────────────────────────

export async function getDocumentoOnlineFields(
  documentoId: string,
): Promise<CampoDinamico[]> {
  const { data } = await http.get<CampoDinamico[]>(
    `/documentos/${documentoId}/online/fields`,
  );
  return data;
}
