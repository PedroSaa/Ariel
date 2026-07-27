import http from '../http';
import type {
  EmailCuentaListItem,
  EmailCuentaDto,
  EmailMensajeDto,
  EmailInboxItemDto,
  EmailPollingLogDto,
  PaginatedEmailResponse,
  CreateEmailCuentaRequest,
  UpdateEmailCuentaRequest,
  ToggleEmailCuentaRequest,
  EmailConnectionResult,
  EmailFilters,
  EmailPollingLogFilters,
} from '../../types/email';

// ─── Cuentas de correo ────────────────────────────────────────────────────────

export async function listEmailCuentas(
  incluirInactivas = false,
): Promise<EmailCuentaListItem[]> {
  const { data } = await http.get<EmailCuentaListItem[]>('/email/cuentas', {
    params: { incluirInactivas },
  });
  return data;
}

export async function getEmailCuenta(
  id: string,
): Promise<EmailCuentaDto> {
  const { data } = await http.get<EmailCuentaDto>(`/email/cuentas/${id}`);
  return data;
}

export async function createEmailCuenta(
  req: CreateEmailCuentaRequest,
): Promise<EmailCuentaDto> {
  const { data } = await http.post<EmailCuentaDto>('/email/cuentas', req);
  return data;
}

export async function updateEmailCuenta(
  id: string,
  req: UpdateEmailCuentaRequest,
): Promise<EmailCuentaDto> {
  const { data } = await http.put<EmailCuentaDto>(`/email/cuentas/${id}`, req);
  return data;
}

export async function toggleEmailCuenta(
  id: string,
  req: ToggleEmailCuentaRequest,
): Promise<void> {
  await http.post(`/email/cuentas/${id}/toggle`, req);
}

export async function testEmailCuentaConnection(
  id: string,
): Promise<EmailConnectionResult> {
  const { data } = await http.post<EmailConnectionResult>(
    `/email/cuentas/${id}/test`,
  );
  return data;
}

// ─── Bandeja (inbox) ──────────────────────────────────────────────────────────

export async function getBandejaEmail(
  cuentaId: string,
): Promise<EmailInboxItemDto[]> {
  const { data } = await http.get<EmailInboxItemDto[]>(
    `/email/cuentas/${cuentaId}/bandeja`,
  );
  return data;
}

// ─── Polling ──────────────────────────────────────────────────────────────────

export async function pollEmailCuenta(
  cuentaId: string,
): Promise<{ received: number }> {
  const { data } = await http.post<{ received: number }>(
    `/email/cuentas/${cuentaId}/poll`,
  );
  return data;
}

// ─── Mensajes importados ──────────────────────────────────────────────────────

export async function listEmailMensajes(
  params: EmailFilters,
): Promise<PaginatedEmailResponse<EmailMensajeDto>> {
  const cleanParams: Record<string, string | number | undefined> = {
    cuentaId: params.cuentaId || undefined,
    estado: params.estado || undefined,
    pagina: params.pagina,
    tamanoPagina: params.tamanoPagina,
  };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedEmailResponse<EmailMensajeDto>>(
    '/email/mensajes',
    { params: cleanParams },
  );
  return data;
}

export async function processEmailMensaje(
  id: string,
): Promise<void> {
  await http.post(`/email/mensajes/${id}/process`);
}

// ─── Polling logs ─────────────────────────────────────────────────────────────

export async function listEmailPollingLogs(
  params: EmailPollingLogFilters,
): Promise<PaginatedEmailResponse<EmailPollingLogDto>> {
  const cleanParams: Record<string, string | number | undefined> = {
    cuentaId: params.cuentaId || undefined,
    pagina: params.pagina,
    tamanoPagina: params.tamanoPagina,
  };
  Object.keys(cleanParams).forEach(
    (k) => cleanParams[k] === undefined && delete cleanParams[k],
  );
  const { data } = await http.get<PaginatedEmailResponse<EmailPollingLogDto>>(
    '/email/polling-logs',
    { params: cleanParams },
  );
  return data;
}
