import { useState, useCallback, useMemo } from 'react';
import {
  useEmailCuentas,
  useBandejaEmail,
  useCreateEmailCuenta,
  useToggleEmailCuenta,
  useTestEmailConnection,
  usePollEmailCuenta,
  useEmailMensajes,
  useProcessEmailMensaje,
  useEmailPollingLogs,
} from '../hooks/useEmail';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Badge from '../components/atoms/Badge';
import Spinner from '../components/atoms/Spinner';
import Select from '../components/atoms/Select';
import AlertToast from '../components/molecules/AlertToast';
import type {
  EmailCuentaListItem,
  EmailInboxItemDto,
  EmailMensajeDto,
  EmailPollingLogDto,
  CreateEmailCuentaRequest,
} from '../types/email';

// ─── Estado badge variants ──────────────────────────────────────────────────

const MENSAJE_ESTADO_VARIANTS: Record<string, 'success' | 'warning' | 'danger' | 'info' | 'neutral'> = {
  Pendiente: 'warning',
  Procesado: 'success',
  Error: 'danger',
};

function MensajeEstadoBadge({ estado }: { estado: string }) {
  return (
    <Badge variant={MENSAJE_ESTADO_VARIANTS[estado] ?? 'neutral'}>
      {estado}
    </Badge>
  );
}

function ActivaBadge({ activa }: { activa: boolean }) {
  return (
    <Badge variant={activa ? 'success' : 'neutral'}>
      {activa ? 'Activa' : 'Inactiva'}
    </Badge>
  );
}

// ─── Create form initial values ──────────────────────────────────────────────

const EMPTY_CREATE_FORM: CreateEmailCuentaRequest = {
  nombre: '',
  host: '',
  puerto: 993,
  secure: true,
  username: '',
  password: '',
  protocolo: 'IMAP',
};

const PROTOCOLO_OPTIONS = [
  { value: 'IMAP', label: 'IMAP' },
  { value: 'POP3', label: 'POP3' },
];

// ─── Page ───────────────────────────────────────────────────────────────────

export default function EmailPage() {
  // ── Toggle state ────────────────────────────────────────────────────────
  const [incluirInactivas, setIncluirInactivas] = useState(false);

  // ── Selected account for inbox ──────────────────────────────────────────
  const [cuentaSeleccionadaId, setCuentaSeleccionadaId] = useState<string | null>(null);

  // ── Queries ────────────────────────────────────────────────────────────
  const {
    data: cuentasData,
    isLoading: cuentasLoading,
    isError: cuentasError,
    refetch: refetchCuentas,
  } = useEmailCuentas(incluirInactivas);

  const {
    data: bandejaData,
    isLoading: bandejaLoading,
    isError: bandejaError,
  } = useBandejaEmail(cuentaSeleccionadaId ?? undefined);

  const {
    data: mensajesData,
    isLoading: mensajesLoading,
    isError: mensajesError,
    filtros: mensajesFiltros,
    setFiltros: setMensajesFiltros,
    resetFiltros: resetMensajesFiltros,
    handlePaginaChange: handleMensajesPaginaChange,
    handleTamanoPaginaChange: handleMensajesTamanoPaginaChange,
  } = useEmailMensajes();

  const {
    data: pollingLogsData,
    isLoading: pollingLogsLoading,
    isError: pollingLogsError,
    filtros: pollingLogsFiltros,
    setFiltros: setPollingLogsFiltros,
    resetFiltros: resetPollingLogsFiltros,
    handlePaginaChange: handlePollingLogsPaginaChange,
    handleTamanoPaginaChange: handlePollingLogsTamanoPaginaChange,
  } = useEmailPollingLogs();

  // ── Mutations ──────────────────────────────────────────────────────────
  const createMutation = useCreateEmailCuenta();
  const toggleMutation = useToggleEmailCuenta();
  const testMutation = useTestEmailConnection();
  const pollMutation = usePollEmailCuenta();
  const processMutation = useProcessEmailMensaje();

  // ── Modal state ────────────────────────────────────────────────────────
  const [showCreate, setShowCreate] = useState(false);
  const [createForm, setCreateForm] = useState<CreateEmailCuentaRequest>(EMPTY_CREATE_FORM);

  // ── Toast state ────────────────────────────────────────────────────────
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  // ── Selected cuenta name (for bandeja header) ──────────────────────────
  const selectedCuentaNombre = useMemo(() => {
    if (!cuentaSeleccionadaId || !cuentasData) return '';
    const cuenta = cuentasData.find((c) => c.id === cuentaSeleccionadaId);
    return cuenta?.nombre ?? '';
  }, [cuentaSeleccionadaId, cuentasData]);

  // ── Handlers: toggle inactive ──────────────────────────────────────────
  const handleToggleInactivas = useCallback(() => {
    setIncluirInactivas((prev) => !prev);
  }, []);

  // ── Handlers: account row click ────────────────────────────────────────
  const handleCuentaRowClick = useCallback((row: EmailCuentaListItem & { id: string }) => {
    setCuentaSeleccionadaId((prev) => (prev === row.id ? null : row.id));
  }, []);

  // ── Handlers: toggle cuenta ────────────────────────────────────────────
  const handleToggleCuenta = useCallback(
    async (row: EmailCuentaListItem & { id: string }) => {
      try {
        await toggleMutation.mutateAsync({
          id: row.id,
          req: { activar: !row.activa },
        });
        setToast({
          type: 'success',
          message: `Cuenta "${row.nombre}" ${row.activa ? 'desactivada' : 'activada'} correctamente.`,
        });
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al cambiar estado de la cuenta.';
        setToast({ type: 'error', message: msg });
      }
    },
    [toggleMutation],
  );

  // ── Handlers: test connection ──────────────────────────────────────────
  const handleTestConexion = useCallback(
    async (id: string, nombre: string) => {
      try {
        const result = await testMutation.mutateAsync(id);
        if (result.success) {
          setToast({ type: 'success', message: `Conexión exitosa con "${nombre}".` });
        } else {
          setToast({
            type: 'error',
            message: result.errorMessage ?? `Error de conexión con "${nombre}".`,
          });
        }
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al probar la conexión.';
        setToast({ type: 'error', message: msg });
      }
    },
    [testMutation],
  );

  // ── Handlers: poll ─────────────────────────────────────────────────────
  const handlePollNow = useCallback(
    async (cuentaId: string, nombre: string) => {
      try {
        const result = await pollMutation.mutateAsync(cuentaId);
        setToast({
          type: 'success',
          message: `Polling completado para "${nombre}". ${result.received} mensaje(s) recibido(s).`,
        });
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al ejecutar polling.';
        setToast({ type: 'error', message: msg });
      }
    },
    [pollMutation],
  );

  // ── Handlers: process mensaje ──────────────────────────────────────────
  const handleProcessMensaje = useCallback(
    async (row: EmailMensajeDto) => {
      try {
        await processMutation.mutateAsync(row.id);
        setToast({
          type: 'success',
          message: `Mensaje de "${row.from}" procesado como documento.`,
        });
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al procesar el mensaje.';
        setToast({ type: 'error', message: msg });
      }
    },
    [processMutation],
  );

  // ── Handlers: create cuenta ────────────────────────────────────────────
  const openCreateModal = useCallback(() => {
    setCreateForm({ ...EMPTY_CREATE_FORM });
    setShowCreate(true);
  }, []);

  const handleCreateCuenta = useCallback(async () => {
    try {
      await createMutation.mutateAsync(createForm);
      setToast({ type: 'success', message: 'Cuenta de correo creada correctamente.' });
      setShowCreate(false);
    } catch (err: unknown) {
      const msg =
        (err as { userMessage?: string })?.userMessage ??
        (err as Error)?.message ??
        'Error al crear la cuenta de correo.';
      setToast({ type: 'error', message: msg });
    }
  }, [createForm, createMutation]);

  // ── Columns: cuentas ───────────────────────────────────────────────────
  const cuentasColumns: ColumnDef<EmailCuentaListItem & { id: string }>[] = useMemo(
    () => [
      { key: 'nombre', header: 'Nombre', truncate: true },
      { key: 'host', header: 'Host', truncate: true },
      { key: 'protocolo', header: 'Protocolo', width: '90px' },
      {
        key: 'activa',
        header: 'Estado',
        width: '100px',
        render: (row) => <ActivaBadge activa={row.activa} />,
      },
      {
        key: 'ultimaVerificacion',
        header: 'Última Verificación',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {row.ultimaVerificacion
              ? new Date(row.ultimaVerificacion).toLocaleDateString('es-CL', {
                  day: '2-digit',
                  month: '2-digit',
                  year: 'numeric',
                  hour: '2-digit',
                  minute: '2-digit',
                })
              : '—'}
          </span>
        ),
      },
      {
        key: 'acciones',
        header: '',
        width: '240px',
        render: (row) => (
          <div className="flex gap-1.5" onClick={(e) => e.stopPropagation()}>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => handleTestConexion(row.id, row.nombre)}
              disabled={testMutation.isPending}
                className="text-primary-700 hover:text-primary-800 text-xs"
            >
              Test
            </Button>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => handleToggleCuenta(row)}
              disabled={toggleMutation.isPending}
              className={row.activa ? 'text-orange-600 hover:text-orange-800 text-xs' : 'text-green-600 hover:text-green-800 text-xs'}
            >
              {row.activa ? 'Desactivar' : 'Activar'}
            </Button>
          </div>
        ),
      },
    ],
    [handleTestConexion, handleToggleCuenta, testMutation.isPending, toggleMutation.isPending],
  );

  // ── Columns: bandeja ───────────────────────────────────────────────────
  const bandejaColumns: ColumnDef<EmailInboxItemDto & { id: string }>[] = useMemo(
    () => [
      { key: 'from', header: 'Remitente', truncate: true },
      { key: 'subject', header: 'Asunto', truncate: true },
      {
        key: 'receivedAt',
        header: 'Recibido',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {new Date(row.receivedAt).toLocaleDateString('es-CL', {
              day: '2-digit',
              month: '2-digit',
              year: 'numeric',
              hour: '2-digit',
              minute: '2-digit',
            })}
          </span>
        ),
      },
      {
        key: 'hasAttachments',
        header: 'Adjuntos',
        width: '90px',
        render: (row) =>
          row.hasAttachments ? (
            <Badge variant="info">Sí</Badge>
          ) : (
            <span className="text-text-base/45 text-xs">No</span>
          ),
      },
    ],
    [],
  );

  // ── Columns: mensajes importados ───────────────────────────────────────
  const mensajesColumns: ColumnDef<EmailMensajeDto>[] = useMemo(
    () => [
      { key: 'from', header: 'Remitente', truncate: true },
      { key: 'subject', header: 'Asunto', truncate: true },
      {
        key: 'estado',
        header: 'Estado',
        width: '110px',
        render: (row) => <MensajeEstadoBadge estado={row.estado} />,
      },
      {
        key: 'receivedAt',
        header: 'Recibido',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {new Date(row.receivedAt).toLocaleDateString('es-CL', {
              day: '2-digit',
              month: '2-digit',
              year: 'numeric',
              hour: '2-digit',
              minute: '2-digit',
            })}
          </span>
        ),
      },
      {
        key: 'acciones',
        header: '',
        width: '120px',
        render: (row) => (
          <div className="flex gap-1.5" onClick={(e) => e.stopPropagation()}>
            {row.estado === 'Pendiente' && (
              <Button
                variant="ghost"
                size="sm"
                onClick={() => handleProcessMensaje(row)}
                disabled={processMutation.isPending}
                className="text-primary-700 hover:text-primary-800 text-xs"
              >
                Procesar
              </Button>
            )}
          </div>
        ),
      },
    ],
    [handleProcessMensaje, processMutation.isPending],
  );

  // ── Columns: polling logs ──────────────────────────────────────────────
  const pollingLogsColumns: ColumnDef<EmailPollingLogDto>[] = useMemo(
    () => [
      { key: 'cuentaNombre', header: 'Cuenta', truncate: true },
      {
        key: 'startedAt',
        header: 'Inicio',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {new Date(row.startedAt).toLocaleDateString('es-CL', {
              day: '2-digit',
              month: '2-digit',
              year: 'numeric',
              hour: '2-digit',
              minute: '2-digit',
            })}
          </span>
        ),
      },
      {
        key: 'finishedAt',
        header: 'Fin',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {row.finishedAt
              ? new Date(row.finishedAt).toLocaleDateString('es-CL', {
                  day: '2-digit',
                  month: '2-digit',
                  year: 'numeric',
                  hour: '2-digit',
                  minute: '2-digit',
                })
              : '—'}
          </span>
        ),
      },
      {
        key: 'receivedCount',
        header: 'Recibidos',
        width: '100px',
        render: (row) => (
          <span className="font-mono text-xs font-medium">{row.receivedCount}</span>
        ),
      },
      {
        key: 'processedCount',
        header: 'Procesados',
        width: '110px',
        render: (row) => (
          <span className="font-mono text-xs font-medium">{row.processedCount}</span>
        ),
      },
      {
        key: 'errorCount',
        header: 'Errores',
        width: '90px',
        render: (row) =>
          row.errorCount > 0 ? (
            <span className="font-mono text-xs font-medium text-red-600">{row.errorCount}</span>
          ) : (
            <span className="font-mono text-xs font-medium text-green-600">{row.errorCount}</span>
          ),
      },
    ],
    [],
  );

  // ── Map bandeja items to add `id` for DataGrid ─────────────────────────
  const bandejaRows = useMemo(
    () =>
      (bandejaData ?? []).map((item) => ({
        ...item,
        id: item.messageId,
      })),
    [bandejaData],
  );

  // ── Cuentas for filter dropdown ───────────────────────────────────────
  const cuentaOptions = useMemo(
    () => [
      { value: '', label: 'Todas las cuentas' },
      ...(cuentasData ?? []).map((c) => ({ value: c.id, label: c.nombre })),
    ],
    [cuentasData],
  );

  const estadoOptions = [
    { value: '', label: 'Todos los estados' },
    { value: 'Pendiente', label: 'Pendiente' },
    { value: 'Procesado', label: 'Procesado' },
    { value: 'Error', label: 'Error' },
  ];

  // ── Render ────────────────────────────────────────────────────────────

  return (
    <div className="flex flex-col gap-6">
      {/* ── Page header ────────────────────────────────────────────────── */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">Email Corporativo</h2>
        <label className="flex items-center gap-2 text-sm text-text-base/65 cursor-pointer">
          <input
            type="checkbox"
            checked={incluirInactivas}
            onChange={handleToggleInactivas}
            className="h-4 w-4 rounded border-border-base text-primary-600"
          />
          Mostrar cuentas inactivas
        </label>
      </div>

      {/* ── SECTION 1: Cuentas de Correo ───────────────────────────────── */}
      <section>
        <div className="flex items-center justify-between mb-3">
          <h3 className="text-md font-medium text-text-base/70">Cuentas de Correo</h3>
          <Button variant="primary" size="sm" onClick={openCreateModal}>
            + Nueva Cuenta
          </Button>
        </div>

        {cuentasError && (
          <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
            Error al cargar las cuentas de correo. Verifique la conexión e intente nuevamente.
          </div>
        )}

        <DataGrid<EmailCuentaListItem & { id: string }>
          columns={cuentasColumns}
          data={cuentasData ?? []}
          loading={cuentasLoading}
          onRowClick={handleCuentaRowClick}
          emptyMessage="No hay cuentas de correo configuradas."
        />
      </section>

      {/* ── SECTION 2: Bandeja de Entrada ──────────────────────────────── */}
      {cuentaSeleccionadaId && (
        <section>
          <div className="flex items-center justify-between mb-3">
          <h3 className="text-md font-medium text-text-base/70">
              Bandeja de Entrada — {selectedCuentaNombre}
            </h3>
            <Button
              variant="secondary"
              size="sm"
              onClick={() => handlePollNow(cuentaSeleccionadaId, selectedCuentaNombre)}
              loading={pollMutation.isPending}
            >
              Poll Now
            </Button>
          </div>

          {bandejaError && (
            <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
              Error al cargar la bandeja de entrada. Verifique la conexión de la cuenta.
            </div>
          )}

          <DataGrid<EmailInboxItemDto & { id: string }>
            columns={bandejaColumns}
            data={bandejaRows}
            loading={bandejaLoading}
            emptyMessage="No hay mensajes pendientes en la bandeja."
          />
        </section>
      )}

      {/* ── SECTION 3: Mensajes Importados ─────────────────────────────── */}
      <section>
          <h3 className="text-md font-medium text-text-base/70 mb-3">Mensajes Importados</h3>

        {mensajesError && (
          <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
            Error al cargar los mensajes importados.
          </div>
        )}

        {/* Filters */}
        <div className="bg-surface border border-border-base rounded p-4 mb-3">
          <div className="flex flex-wrap gap-3 items-end">
            <div className="flex min-w-0 flex-col gap-1 sm:min-w-44">
              <label className="text-xs font-medium text-text-base/65">Cuenta</label>
              <Select
                value={mensajesFiltros.cuentaId ?? ''}
                onChange={(e) => setMensajesFiltros({ cuentaId: e.target.value || undefined })}
                options={cuentaOptions}
              />
            </div>

            <div className="flex min-w-0 flex-col gap-1 sm:min-w-44">
              <label className="text-xs font-medium text-text-base/65">Estado</label>
              <Select
                value={mensajesFiltros.estado ?? ''}
                onChange={(e) => setMensajesFiltros({ estado: e.target.value || undefined })}
                options={estadoOptions}
              />
            </div>

            <Button variant="secondary" size="sm" onClick={resetMensajesFiltros}>
              Limpiar
            </Button>
          </div>
        </div>

        <DataGrid<EmailMensajeDto>
          columns={mensajesColumns}
          data={mensajesData?.items ?? []}
          loading={mensajesLoading}
          emptyMessage="No hay mensajes importados para los filtros seleccionados."
        />

        {mensajesData && (
          <Pagination
            pagina={mensajesData.pagina}
            totalPaginas={mensajesData.totalPaginas}
            totalItems={mensajesData.totalItems}
            tamanoPagina={mensajesFiltros.tamanoPagina}
            onChange={handleMensajesPaginaChange}
            onTamanoPaginaChange={handleMensajesTamanoPaginaChange}
          />
        )}
      </section>

      {/* ── SECTION 4: Polling Logs ────────────────────────────────────── */}
      <section>
          <h3 className="text-md font-medium text-text-base/70 mb-3">Historial de Polling</h3>

        {pollingLogsError && (
          <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
            Error al cargar el historial de polling.
          </div>
        )}

        {/* Filters */}
        <div className="bg-surface border border-border-base rounded p-4 mb-3">
          <div className="flex flex-wrap gap-3 items-end">
            <div className="flex min-w-0 flex-col gap-1 sm:min-w-44">
              <label className="text-xs font-medium text-text-base/65">Cuenta</label>
              <Select
                value={pollingLogsFiltros.cuentaId ?? ''}
                onChange={(e) => setPollingLogsFiltros({ cuentaId: e.target.value || undefined })}
                options={cuentaOptions}
              />
            </div>

            <Button variant="secondary" size="sm" onClick={resetPollingLogsFiltros}>
              Limpiar
            </Button>
          </div>
        </div>

        <DataGrid<EmailPollingLogDto>
          columns={pollingLogsColumns}
          data={pollingLogsData?.items ?? []}
          loading={pollingLogsLoading}
          emptyMessage="No hay registros de polling."
        />

        {pollingLogsData && (
          <Pagination
            pagina={pollingLogsData.pagina}
            totalPaginas={pollingLogsData.totalPaginas}
            totalItems={pollingLogsData.totalItems}
            tamanoPagina={pollingLogsFiltros.tamanoPagina}
            onChange={handlePollingLogsPaginaChange}
            onTamanoPaginaChange={handlePollingLogsTamanoPaginaChange}
          />
        )}
      </section>

      {/* ── Create Cuenta Modal ───────────────────────────────────────── */}
      <ModalDialog
        open={showCreate}
        title="Nueva Cuenta de Correo"
        onClose={() => setShowCreate(false)}
        size="lg"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setShowCreate(false)}>
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={createMutation.isPending}
              onClick={handleCreateCuenta}
              disabled={
                !createForm.nombre.trim() ||
                !createForm.host.trim() ||
                !createForm.username.trim() ||
                !createForm.password.trim()
              }
            >
              Crear Cuenta
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Nombre <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Ej: Correo institucional"
              value={createForm.nombre}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, nombre: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Host <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Ej: mail.dominio.cl"
              value={createForm.host}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, host: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Puerto <span className="text-red-500">*</span>
            </label>
            <Input
              type="number"
              placeholder="993"
              value={createForm.puerto}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, puerto: Number(e.target.value) }))
              }
            />
          </div>

          <div className="flex items-center gap-2">
            <input
              type="checkbox"
              id="secure"
              checked={createForm.secure}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, secure: e.target.checked }))
              }
              className="h-4 w-4 rounded border-border-base text-primary-600"
            />
            <label htmlFor="secure" className="text-xs font-medium text-text-base/70">
              Conexión segura (SSL/TLS)
            </label>
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Protocolo <span className="text-red-500">*</span>
            </label>
            <Select
              value={createForm.protocolo}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, protocolo: e.target.value }))
              }
              options={PROTOCOLO_OPTIONS}
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Usuario <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="correo@dominio.cl"
              value={createForm.username}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, username: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Contraseña <span className="text-red-500">*</span>
            </label>
            <Input
              type="password"
              placeholder="••••••••"
              value={createForm.password}
              onChange={(e) =>
                setCreateForm((prev) => ({ ...prev, password: e.target.value }))
              }
            />
          </div>
        </div>
      </ModalDialog>

      {/* Toast */}
      {toast && (
        <AlertToast
          type={toast.type}
          message={toast.message}
          onClose={() => setToast(null)}
        />
      )}
    </div>
  );
}
