import { useState, useCallback, useMemo } from 'react';
import {
  useDocDigitalBandeja,
  useDocDigitalDocumentos,
  useRegistrarDocDigital,
  useEnviarDocDigital,
  useDocDigitalPdf,
  useRefreshTracking,
} from '../hooks/useDocDigital';
import DataGrid, { type ColumnDef, EstadoBadge } from '../components/organisms/DataGrid';
import Pagination from '../components/molecules/Pagination';
import ModalDialog from '../components/organisms/ModalDialog';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Badge from '../components/atoms/Badge';
import Spinner from '../components/atoms/Spinner';
import Select from '../components/atoms/Select';
import AlertToast from '../components/molecules/AlertToast';
import type { DocDigitalBandejaItem, DocDigitalDocumentoDto, RegistrarDocDigitalRequest } from '../types/docdigital';

// ─── Tracking status badge variants ─────────────────────────────────────────

const ESTADO_VARIANTS: Record<string, 'success' | 'warning' | 'info' | 'neutral'> = {
  Pendiente: 'warning',
  Entregado: 'success',
  Lectura: 'info',
  Archivado: 'neutral',
};

function TrackingBadge({ estado }: { estado: string }) {
  return (
    <Badge variant={ESTADO_VARIANTS[estado] ?? 'neutral'}>
      {estado}
    </Badge>
  );
}

// ─── Registrar form values ──────────────────────────────────────────────────

const EMPTY_REGISTRAR: RegistrarDocDigitalRequest = {
  docDigitalId: '',
  cite: '',
  remitente: '',
  materia: '',
};

// ─── Page ───────────────────────────────────────────────────────────────────

export default function DocDigitalPage() {
  // ── Queries ────────────────────────────────────────────────────────────
  const {
    data: bandejaData,
    isLoading: bandejaLoading,
    isError: bandejaError,
    refetch: refetchBandeja,
  } = useDocDigitalBandeja();

  const {
    data: docData,
    isLoading: docLoading,
    isError: docError,
    filtros,
    setFiltros,
    resetFiltros,
    handlePaginaChange,
    handleTamanoPaginaChange,
  } = useDocDigitalDocumentos();

  // ── Mutations ──────────────────────────────────────────────────────────
  const registrarMutation = useRegistrarDocDigital();
  const enviarMutation = useEnviarDocDigital();
  const pdfMutation = useDocDigitalPdf();
  const refreshMutation = useRefreshTracking();

  // ── Modal state ────────────────────────────────────────────────────────
  const [showRegistrar, setShowRegistrar] = useState(false);
  const [registrarForm, setRegistrarForm] = useState<RegistrarDocDigitalRequest>(EMPTY_REGISTRAR);

  // ── Toast state ────────────────────────────────────────────────────────
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  // ── Handlers: registrar ────────────────────────────────────────────────
  const openRegistrarModal = useCallback((item?: DocDigitalBandejaItem) => {
    if (item) {
      setRegistrarForm({
        docDigitalId: item.docDigitalId,
        cite: item.cite,
        remitente: item.remitente,
        materia: '',
      });
    } else {
      setRegistrarForm({
        ...EMPTY_REGISTRAR,
        docDigitalId: `manual-${Date.now()}`,
      });
    }
    setShowRegistrar(true);
  }, []);

  const handleRegistrar = useCallback(async () => {
    try {
      await registrarMutation.mutateAsync(registrarForm);
      setToast({ type: 'success', message: 'Documento registrado correctamente.' });
      setShowRegistrar(false);
      refetchBandeja();
    } catch (err: unknown) {
      const msg =
        (err as { userMessage?: string })?.userMessage ??
        (err as Error)?.message ??
        'Error al registrar el documento.';
      setToast({ type: 'error', message: msg });
    }
  }, [registrarForm, registrarMutation, refetchBandeja]);

  // ── Handlers: enviar ───────────────────────────────────────────────────
  const handleEnviar = useCallback(
    async (row: DocDigitalDocumentoDto) => {
      if (!window.confirm(`¿Enviar documento "${row.cite}" a DocDigital?`)) return;
      try {
        await enviarMutation.mutateAsync({ documentoId: row.documentoId });
        setToast({ type: 'success', message: 'Documento enviado a DocDigital.' });
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al enviar el documento.';
        setToast({ type: 'error', message: msg });
      }
    },
    [enviarMutation],
  );

  // ── Handlers: download PDF ─────────────────────────────────────────────
  const handleDownloadPdf = useCallback(
    async (id: string) => {
      try {
        await pdfMutation.mutateAsync(id);
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al descargar el PDF.';
        setToast({ type: 'error', message: msg });
      }
    },
    [pdfMutation],
  );

  // ── Handlers: refresh tracking ─────────────────────────────────────────
  const handleRefreshTracking = useCallback(
    async (documentoId?: string) => {
      try {
        const result = await refreshMutation.mutateAsync(documentoId);
        setToast({
          type: 'success',
          message: `Seguimiento actualizado. ${result.documentosActualizados} documento(s) actualizado(s).`,
        });
      } catch (err: unknown) {
        const msg =
          (err as { userMessage?: string })?.userMessage ??
          (err as Error)?.message ??
          'Error al actualizar el seguimiento.';
        setToast({ type: 'error', message: msg });
      }
    },
    [refreshMutation],
  );

  // ── Handlers: filters ──────────────────────────────────────────────────
  const handleEstadoFilter = useCallback(
    (value: string) => setFiltros({ estado: value || undefined }),
    [setFiltros],
  );

  // ── Map bandeja items to satisfy DataGrid's `id: string` constraint ─────
  const bandejaRows = useMemo(
    () =>
      (bandejaData ?? []).map((item) => ({
        ...item,
        id: item.docDigitalId,
      })),
    [bandejaData],
  );

  // ── Columns: bandeja inbox ─────────────────────────────────────────────
  const bandejaColumns: ColumnDef<DocDigitalBandejaItem & { id: string }>[] = useMemo(
    () => [
      { key: 'cite', header: 'Cite', truncate: true },
      { key: 'remitente', header: 'Remitente', truncate: true },
      {
        key: 'fechaRecepcion',
        header: 'Fecha Recepción',
        width: '140px',
        render: (row) => (
          <span className="font-mono text-xs">{row.fechaRecepcion}</span>
        ),
      },
      {
        key: 'acciones',
        header: '',
        width: '100px',
        render: (row) => (
          <div onClick={(e) => e.stopPropagation()}>
            <Button
              variant="primary"
              size="sm"
              onClick={() => openRegistrarModal(row)}
              className="text-xs"
            >
              Registrar
            </Button>
          </div>
        ),
      },
    ],
    [openRegistrarModal],
  );

  // ── Columns: registered documentos ─────────────────────────────────────
  const docColumns: ColumnDef<DocDigitalDocumentoDto>[] = useMemo(
    () => [
      { key: 'cite', header: 'Cite', truncate: true },
      { key: 'docDigitalId', header: 'DocDigital ID', truncate: true, width: '140px' },
      {
        key: 'estado',
        header: 'Estado',
        width: '110px',
        render: (row) => <TrackingBadge estado={row.estado} />,
      },
      {
        key: 'fechaUltimaActualizacion',
        header: 'Última Actualización',
        width: '160px',
        render: (row) => (
          <span className="font-mono text-xs">
            {new Date(row.fechaUltimaActualizacion).toLocaleDateString('es-CL', {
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
        width: '240px',
        render: (row) => (
          <div className="flex gap-1.5" onClick={(e) => e.stopPropagation()}>
            {row.estado === 'Pendiente' && (
              <Button
                variant="ghost"
                size="sm"
                onClick={() => handleEnviar(row)}
                disabled={enviarMutation.isPending}
                className="text-green-600 hover:text-green-800 text-xs"
              >
                Enviar
              </Button>
            )}
            <Button
              variant="ghost"
              size="sm"
              onClick={() => handleRefreshTracking(row.documentoId)}
              disabled={refreshMutation.isPending}
                className="text-primary-700 hover:text-primary-800 text-xs"
            >
              Actualizar
            </Button>
            <Button
              variant="ghost"
              size="sm"
              onClick={() => handleDownloadPdf(row.id)}
              loading={pdfMutation.isPending}
                className="text-primary-700 hover:text-primary-800 text-xs"
            >
              PDF
            </Button>
          </div>
        ),
      },
    ],
    [handleEnviar, handleRefreshTracking, handleDownloadPdf, enviarMutation.isPending, refreshMutation.isPending, pdfMutation.isPending],
  );

  // ── Estado filter options ──────────────────────────────────────────────
  const estadoOptions = [
    { value: '', label: 'Todos los estados' },
    { value: 'Pendiente', label: 'Pendiente' },
    { value: 'Entregado', label: 'Entregado' },
    { value: 'Lectura', label: 'Lectura' },
    { value: 'Archivado', label: 'Archivado' },
  ];

  // ── Render ────────────────────────────────────────────────────────────

  return (
    <div className="flex flex-col gap-6">
      {/* Page header */}
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-text-base">DocDigital</h2>
        <Button
          variant="primary"
          size="sm"
          onClick={() => handleRefreshTracking()}
          loading={refreshMutation.isPending}
        >
          Actualizar Seguimiento
        </Button>
      </div>

      {/* ── SECTION 1: Bandeja DocDigital (Inbox) ────────────────────────── */}
      <section>
        <div className="flex items-center justify-between mb-3">
          <h3 className="text-md font-medium text-text-base/70">Bandeja de Entrada</h3>
          <Button variant="secondary" size="sm" onClick={() => openRegistrarModal()}>
            + Registrar Manual
          </Button>
        </div>

        {/* Bandjea error */}
        {bandejaError && (
          <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
            Error al cargar la bandeja DocDigital. Verifique la conexión e intente nuevamente.
          </div>
        )}

        <DataGrid<DocDigitalBandejaItem & { id: string }>
          columns={bandejaColumns}
          data={bandejaRows}
          loading={bandejaLoading}
          emptyMessage="No hay documentos pendientes en la bandeja DocDigital."
        />
      </section>

      {/* ── SECTION 2: Documentos Registrados ────────────────────────────── */}
      <section>
        <h3 className="text-md font-medium text-text-base/70 mb-3">Documentos Registrados</h3>

        {/* Doc error */}
        {docError && (
          <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
            Error al cargar los documentos registrados. Por favor recargá la página.
          </div>
        )}

        {/* Filters */}
        <div className="bg-surface border border-border-base rounded p-4 mb-3">
          <div className="flex flex-wrap gap-3 items-end">
            <div className="flex min-w-0 flex-col gap-1 sm:min-w-44">
              <label className="text-xs font-medium text-text-base/65">Estado</label>
              <Select
                value={filtros.estado ?? ''}
                onChange={(e) => handleEstadoFilter(e.target.value)}
                options={estadoOptions}
              />
            </div>

            <Button variant="secondary" size="sm" onClick={resetFiltros}>
              Limpiar
            </Button>
          </div>
        </div>

        {/* DataGrid */}
        <DataGrid<DocDigitalDocumentoDto>
          columns={docColumns}
          data={docData?.items ?? []}
          loading={docLoading}
          emptyMessage="No hay documentos registrados para los filtros seleccionados."
        />

        {/* Pagination */}
        {docData && (
          <Pagination
            pagina={docData.pagina}
            totalPaginas={docData.totalPaginas}
            totalItems={docData.totalItems}
            tamanoPagina={filtros.tamanoPagina}
            onChange={handlePaginaChange}
            onTamanoPaginaChange={handleTamanoPaginaChange}
          />
        )}
      </section>

      {/* ── Registrar Modal ────────────────────────────────────────────── */}
      <ModalDialog
        open={showRegistrar}
        title="Registrar Documento DocDigital"
        onClose={() => setShowRegistrar(false)}
        size="lg"
        footer={
          <>
            <Button
              variant="secondary"
              size="sm"
              onClick={() => setShowRegistrar(false)}
            >
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={registrarMutation.isPending}
              onClick={handleRegistrar}
              disabled={
                !registrarForm.docDigitalId.trim() ||
                !registrarForm.cite.trim() ||
                !registrarForm.remitente.trim() ||
                !registrarForm.materia.trim()
              }
            >
              Registrar
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                DocDigital ID <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="ID del documento en DocDigital"
              value={registrarForm.docDigitalId}
              onChange={(e) =>
                setRegistrarForm((prev) => ({ ...prev, docDigitalId: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Cite <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Cite del documento"
              value={registrarForm.cite}
              onChange={(e) =>
                setRegistrarForm((prev) => ({ ...prev, cite: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Remitente <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Organismo o persona remitente"
              value={registrarForm.remitente}
              onChange={(e) =>
                setRegistrarForm((prev) => ({ ...prev, remitente: e.target.value }))
              }
            />
          </div>

          <div className="flex flex-col gap-1">
              <label className="text-xs font-medium text-text-base/70">
                Materia <span className="text-red-500">*</span>
            </label>
            <Input
              type="text"
              placeholder="Materia o asunto del documento"
              value={registrarForm.materia}
              onChange={(e) =>
                setRegistrarForm((prev) => ({ ...prev, materia: e.target.value }))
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
