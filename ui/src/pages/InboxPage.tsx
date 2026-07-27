import { useState, useCallback, useEffect, useMemo } from 'react';
import { useSearchParams } from 'react-router-dom';
import { useBandeja } from '../hooks/useBandeja';
import { useAuth } from '../contexts/AuthContext';
import InboxTemplate from '../components/templates/InboxTemplate';
import ModalDialog from '../components/organisms/ModalDialog';
import InboxDocumentDetail from '../components/organisms/InboxDocumentDetail';
import Button from '../components/atoms/Button';
import AlertToast from '../components/molecules/AlertToast';
import UserSearchSelect from '../components/molecules/UserSearchSelect';
import type { AccionBandeja, BandejaItem, DerivarPayload, FiltrosBandeja, RolUsuario, SubBandeja } from '../types/bandeja';

interface ToastState {
  type: 'success' | 'error' | 'info';
  message: string;
}

interface PendingAccion {
  accion: AccionBandeja;
  ids: string[];
}

const ACCION_LABELS: Record<AccionBandeja, string> = {
  recibir: 'Recibir',
  derivar: 'Derivar',
  reenviar: 'Reenviar',
  devolver: 'Devolver',
  archivar: 'Archivar',
  anular: 'Anular',
  destacar: 'Destacar',
};

const ACCION_CONFIRM_MSG: Partial<Record<AccionBandeja, string>> = {
  anular: '¿Está seguro de que desea anular los documentos seleccionados? Esta acción no se puede revertir.',
  archivar: '¿Confirmar archivo de los documentos seleccionados?',
  devolver: '¿Confirmar devolución al originador?',
};

const DEFAULT_FILTERS: FiltrosBandeja = {
  pagina: 1,
  tamanoPagina: 25,
};

function toPositiveInt(value: string | null | undefined, fallback: number): number {
  if (!value) return fallback;
  const parsed = Number.parseInt(value, 10);
  return Number.isFinite(parsed) && parsed > 0 ? parsed : fallback;
}

function parseSubBandeja(value: string | null): SubBandeja {
  return value === 'docdigital' || value === 'email' || value === 'facturas' || value === 'oc'
    ? value
    : 'principal';
}

function parseInboxFilters(searchParams: URLSearchParams): { subBandeja: SubBandeja; filtros: FiltrosBandeja } {
  const subBandeja = parseSubBandeja(searchParams.get('subBandeja'));
  const formato = searchParams.get('formato');
  const estado = searchParams.get('estado');

  return {
    subBandeja,
    filtros: {
      ...DEFAULT_FILTERS,
      pagina: toPositiveInt(searchParams.get('pagina'), DEFAULT_FILTERS.pagina),
      tamanoPagina: toPositiveInt(searchParams.get('tamanoPagina'), DEFAULT_FILTERS.tamanoPagina),
      busqueda: searchParams.get('busqueda') || undefined,
      formato: formato === 'REC' || formato === 'PAR' || formato === 'MEM' || formato === 'DES' || formato === 'CIR' || formato === 'INF' || formato === 'OFI' || formato === 'RES' || formato === 'ORD' || formato === 'CAR'
        ? formato
        : undefined,
      numero: searchParams.get('numero') || undefined,
      correlativo: (() => {
        const raw = searchParams.get('correlativo');
        if (!raw) return undefined;
        const parsed = Number.parseInt(raw, 10);
        return Number.isFinite(parsed) && parsed > 0 ? parsed : undefined;
      })(),
      materia: searchParams.get('materia') || undefined,
      destinoInterno: searchParams.get('destinoInterno') || undefined,
      fechaDesde: searchParams.get('fechaDesde') || undefined,
      fechaHasta: searchParams.get('fechaHasta') || undefined,
      fechaDocumento: searchParams.get('fechaDocumento') || undefined,
      remitente: searchParams.get('remitente') || undefined,
      destinatario: searchParams.get('destinatario') || undefined,
      estado: estado === 'Pendiente' || estado === 'Recibido' || estado === 'EnProceso' || estado === 'Firmado' || estado === 'Despachado' || estado === 'Archivado' || estado === 'Anulado' || estado === 'Cerrado'
        ? estado
        : undefined,
      sortColumn: searchParams.get('sortColumn') || undefined,
      sortDirection: (() => {
        const value = searchParams.get('sortDirection');
        return value === 'asc' || value === 'desc' ? value : undefined;
      })(),
    },
  };
}

function syncSearchParams(
  current: URLSearchParams,
  subBandeja: SubBandeja,
  filtros: FiltrosBandeja,
): URLSearchParams {
  const next = new URLSearchParams(current);

  next.set('subBandeja', subBandeja);
  next.set('pagina', String(filtros.pagina));
  next.set('tamanoPagina', String(filtros.tamanoPagina));

  const map: Array<[keyof FiltrosBandeja, string]> = [
    ['busqueda', 'busqueda'],
    ['formato', 'formato'],
    ['numero', 'numero'],
    ['materia', 'materia'],
    ['destinoInterno', 'destinoInterno'],
    ['fechaDesde', 'fechaDesde'],
    ['fechaHasta', 'fechaHasta'],
    ['fechaDocumento', 'fechaDocumento'],
    ['remitente', 'remitente'],
    ['destinatario', 'destinatario'],
    ['sortColumn', 'sortColumn'],
    ['sortDirection', 'sortDirection'],
  ];

  for (const [key, param] of map) {
    const value = filtros[key];
    if (value === undefined || value === null || value === '') next.delete(param);
    else next.set(param, String(value));
  }

  if (filtros.correlativo === undefined || filtros.correlativo === null) next.delete('correlativo');
  else next.set('correlativo', String(filtros.correlativo));

  return next;
}

export default function InboxPage() {
  const { state } = useAuth();
  const [searchParams, setSearchParams] = useSearchParams();
  const initial = useMemo(() => parseInboxFilters(searchParams), []);
  const [subBandeja, setSubBandeja] = useState<SubBandeja>(initial.subBandeja);
  const [filtros, setFiltros] = useState<FiltrosBandeja>(initial.filtros);
  const bandeja = useBandeja(subBandeja, filtros);
  const [toast, setToast] = useState<ToastState | null>(null);
  const [pendingAccion, setPendingAccion] = useState<PendingAccion | null>(null);
  const [expandedId, setExpandedId] = useState<string | null>(null);
  const [derivarDestinatarioId, setDerivarDestinatarioId] = useState('');
  const [derivarDestinatarioNombre, setDerivarDestinatarioNombre] = useState('');
  const [derivarObs, setDerivarObs] = useState('');

  useEffect(() => {
    const next = syncSearchParams(searchParams, subBandeja, filtros).toString();
    if (next !== searchParams.toString()) {
      setSearchParams(next, { replace: true });
    }
  }, [filtros, searchParams, setSearchParams, subBandeja]);

  const showToast = useCallback((type: ToastState['type'], message: string) => {
    setToast({ type, message });
  }, []);

  const handleAction = useCallback(
    (accion: AccionBandeja, ids: string[]) => {
      if (accion === 'derivar' || accion === 'reenviar') {
        setPendingAccion({ accion, ids });
        setDerivarDestinatarioId('');
        setDerivarDestinatarioNombre('');
        setDerivarObs('');
        return;
      }
      if (ACCION_CONFIRM_MSG[accion]) {
        setPendingAccion({ accion, ids });
        return;
      }
      bandeja.ejecutar(accion, ids);
      showToast('success', `${ACCION_LABELS[accion]} ejecutado correctamente.`);
    },
    [bandeja, showToast],
  );

  const handleConfirm = useCallback(() => {
    if (!pendingAccion) return;
    const { accion, ids } = pendingAccion;

    const payload: DerivarPayload | undefined =
      accion === 'derivar' || accion === 'reenviar'
        ? {
            destinatarioId: derivarDestinatarioId || undefined,
            observacion: derivarObs || undefined,
          }
        : undefined;

    bandeja.ejecutar(accion, ids, payload);
    showToast('success', `${ACCION_LABELS[accion]} ejecutado correctamente.`);
    setPendingAccion(null);
  }, [pendingAccion, derivarObs, bandeja, showToast]);

  const handleRowClick = useCallback((row: BandejaItem) => {
    setExpandedId((prev) => (prev === row.id ? null : row.id));
  }, []);

  const handleSubBandejaChange = useCallback((value: SubBandeja) => {
    setSubBandeja(value);
  }, []);

  const handleFiltrosChange = useCallback((patch: Partial<FiltrosBandeja>) => {
    setFiltros((prev) => ({ ...prev, ...patch, pagina: 1 }));
  }, []);

  const handleFiltrosReset = useCallback(() => {
    setFiltros(DEFAULT_FILTERS);
  }, []);

  const handlePaginaChange = useCallback((pagina: number) => {
    setFiltros((prev) => ({ ...prev, pagina }));
  }, []);

  const handleTamanoPaginaChange = useCallback((tamanoPagina: number) => {
    setFiltros((prev) => ({ ...prev, tamanoPagina, pagina: 1 }));
  }, []);

  const renderExpanded = useCallback(
    (row: BandejaItem) => (
      <InboxDocumentDetail
        row={row}
        userRole={(state.user?.rol as RolUsuario | undefined) ?? 'Usuario'}
        onAction={(accion, ids) => bandeja.ejecutar(accion, ids)}
      />
    ),
    [bandeja, state.user?.rol],
  );

  const isDerivacion =
    pendingAccion?.accion === 'derivar' || pendingAccion?.accion === 'reenviar';

  const count = pendingAccion?.ids.length ?? 0;

  return (
    <>
      {bandeja.isError && (
        <div className="mb-3 rounded border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-700">
          Error al cargar la bandeja. Por favor recargá la página.
        </div>
      )}

      <InboxTemplate
        data={bandeja.data}
        loading={bandeja.isLoading}
        filtros={filtros}
        subBandeja={subBandeja}
        selectedIds={bandeja.selectedIds}
        onFiltrosChange={handleFiltrosChange}
        onFiltrosReset={handleFiltrosReset}
        onSubBandejaChange={handleSubBandejaChange}
        onSelectRow={bandeja.handleSelectRow}
        onSelectAll={bandeja.handleSelectAll}
        onRowClick={handleRowClick}
        onPaginaChange={handlePaginaChange}
        onTamanoPaginaChange={handleTamanoPaginaChange}
        onAction={handleAction}
        expandedId={expandedId}
        renderExpanded={renderExpanded}
        userPermissions={state.user?.permissions}
        userRole={state.user?.rol}
      />

      {/* Modal Derivar / Reenviar */}
      <ModalDialog
        open={!!pendingAccion && isDerivacion}
        title={pendingAccion ? ACCION_LABELS[pendingAccion.accion] : ''}
        onClose={() => setPendingAccion(null)}
        size="md"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setPendingAccion(null)}>
              Cancelar
            </Button>
            <Button
              variant="primary"
              size="sm"
              loading={bandeja.isMutating}
              onClick={handleConfirm}
              disabled={!derivarDestinatarioId}
            >
              Confirmar
            </Button>
          </>
        }
      >
        <div className="space-y-4">
          <p className="text-sm text-gray-600">
            {count} documento{count !== 1 ? 's' : ''} seleccionado{count !== 1 ? 's' : ''}.
          </p>
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-gray-700">
              Destinatario <span className="text-red-500">*</span>
            </label>
            <UserSearchSelect
              value={derivarDestinatarioId}
              onChange={(id, nombre) => {
                setDerivarDestinatarioId(id);
                setDerivarDestinatarioNombre(nombre);
              }}
              placeholder="Buscar usuario..."
            />
            {derivarDestinatarioNombre && (
              <p className="text-xs text-green-600">✓ {derivarDestinatarioNombre}</p>
            )}
          </div>
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-gray-600">Observación (opcional)</label>
            <textarea
              rows={3}
              placeholder="Agregar observación..."
              value={derivarObs}
              onChange={(e) => setDerivarObs(e.target.value)}
              className="block w-full rounded border border-gray-300 px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
            />
          </div>
        </div>
      </ModalDialog>

      {/* Modal Confirmación */}
      <ModalDialog
        open={!!pendingAccion && !isDerivacion}
        title={pendingAccion ? `Confirmar: ${ACCION_LABELS[pendingAccion.accion]}` : ''}
        onClose={() => setPendingAccion(null)}
        size="sm"
        footer={
          <>
            <Button variant="secondary" size="sm" onClick={() => setPendingAccion(null)}>
              Cancelar
            </Button>
            <Button
              variant={pendingAccion?.accion === 'anular' ? 'danger' : 'primary'}
              size="sm"
              loading={bandeja.isMutating}
              onClick={handleConfirm}
            >
              Confirmar
            </Button>
          </>
        }
      >
        <p className="text-sm text-gray-700">
          {pendingAccion ? (ACCION_CONFIRM_MSG[pendingAccion.accion] ?? '¿Confirmar esta acción?') : ''}
        </p>
      </ModalDialog>

      {toast && (
        <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />
      )}
    </>
  );
}
