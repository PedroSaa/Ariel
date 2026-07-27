import { useCallback, useMemo, useState } from 'react';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import ModalDialog from '../components/organisms/ModalDialog';
import Pagination from '../components/molecules/Pagination';
import Button from '../components/atoms/Button';
import Input from '../components/atoms/Input';
import Select from '../components/atoms/Select';
import Badge from '../components/atoms/Badge';
import Spinner from '../components/atoms/Spinner';
import AlertToast from '../components/molecules/AlertToast';
import {
  useFacturasList,
  useFactura,
  useValidarFactura,
  useAprobarFactura,
  useRechazarFactura,
  usePagarFactura,
  useVincularFactura,
} from '../hooks/useFacturas';
import type { FacturaDetalleDto, FacturaListItemDto, FacturaSubBandeja, FacturaEstado } from '../types/factura';

const SUBBANDEJAS: { value: FacturaSubBandeja; label: string; helper: string }[] = [
  { value: 'recibidas', label: 'Recibidas', helper: 'Nuevas facturas recibidas' },
  { value: 'por-validar', label: 'Por validar', helper: 'En espera de validación' },
  { value: 'en-revision', label: 'En revisión', helper: 'Revisión operativa' },
  { value: 'aprobadas', label: 'Aprobadas', helper: 'Listas para pago' },
  { value: 'rechazadas', label: 'Rechazadas', helper: 'Cerradas con motivo' },
  { value: 'pagadas', label: 'Pagadas', helper: 'Histórico pagado' },
];

const ESTADO_OPTIONS: { value: FacturaEstado; label: string }[] = [
  { value: 'Recibido', label: 'Recibido' },
  { value: 'Validado', label: 'Validado' },
  { value: 'Revision', label: 'Revision' },
  { value: 'Aprobado', label: 'Aprobado' },
  { value: 'Rechazado', label: 'Rechazado' },
  { value: 'Pagado', label: 'Pagado' },
];

const FORMATO_OPTIONS = [
  { value: '', label: 'Todos los formatos' },
  { value: '33', label: '33 - Factura electrónica' },
  { value: '34', label: '34 - Factura exenta' },
  { value: '56', label: '56 - Nota de débito' },
  { value: '61', label: '61 - Nota de crédito' },
];

function formatMoney(value: number) {
  return new Intl.NumberFormat('es-CL', { style: 'currency', currency: 'CLP', maximumFractionDigits: 0 }).format(value);
}

function formatDate(value?: string | null) {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? value : date.toLocaleDateString('es-CL');
}

function estadoVariant(estado: string) {
  if (estado === 'Aprobado' || estado === 'Pagado') return 'success';
  if (estado === 'Revision' || estado === 'Validado') return 'warning';
  if (estado === 'Rechazado') return 'danger';
  return 'neutral';
}

function FacturaSummary({ factura }: { factura: FacturaDetalleDto }) {
  return (
    <div className="grid grid-cols-1 gap-3 text-sm md:grid-cols-2">
       <div><p className="text-xs uppercase text-text-base/45">Proveedor</p><p className="font-medium text-text-base">{factura.proveedorNombre}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">RUT</p><p className="font-medium font-mono text-text-base">{factura.proveedorRut}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">Folio / DTE</p><p className="font-medium text-text-base">{factura.folio} · {factura.tipoDte}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">Monto</p><p className="font-medium text-text-base">{formatMoney(factura.montoTotal)}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">Emisión</p><p className="text-text-base">{formatDate(factura.fechaEmision)}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">Recepción</p><p className="text-text-base">{formatDate(factura.fechaRecepcion)}</p></div>
       <div><p className="text-xs uppercase text-text-base/45">Estado</p><Badge variant={estadoVariant(factura.estado)}>{factura.estado}</Badge></div>
       <div><p className="text-xs uppercase text-text-base/45">Sub-bandeja</p><p className="text-text-base">{factura.subBandeja}</p></div>
    </div>
  );
}

export default function FacturasPage() {
  const { data: list, isLoading, isError, filters, setFilters, resetFilters, setPage, setPageSize } = useFacturasList();
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [action, setAction] = useState<'validar' | 'aprobar' | 'rechazar' | 'pagar' | 'vincular' | null>(null);
  const [toast, setToast] = useState<{ type: 'success' | 'error' | 'info'; message: string } | null>(null);
  const [resultado, setResultado] = useState('');
  const [motivo, setMotivo] = useState('');
  const [fechaPago, setFechaPago] = useState(new Date().toISOString().slice(0, 10));
  const [expedienteId, setExpedienteId] = useState('');
  const [contratoReferencia, setContratoReferencia] = useState('');

  const detailQuery = useFactura(selectedId);
  const validarMutation = useValidarFactura();
  const aprobarMutation = useAprobarFactura();
  const rechazarMutation = useRechazarFactura();
  const pagarMutation = usePagarFactura();
  const vincularMutation = useVincularFactura();

  const selectedFactura = detailQuery.data;

  const columns: ColumnDef<FacturaListItemDto>[] = useMemo(() => [
    { key: 'folio', header: 'Folio', width: '90px', render: (row) => <span className="font-mono">{row.folio}</span> },
      { key: 'proveedorNombre', header: 'Proveedor', truncate: true, render: (row) => (<div><p className="font-medium text-text-base">{row.proveedorNombre}</p><p className="text-xs text-text-base/55 font-mono">{row.proveedorRut}</p></div>) },
    { key: 'tipoDte', header: 'DTE', width: '80px', render: (row) => <span>{row.tipoDte}</span> },
    { key: 'montoTotal', header: 'Monto', width: '120px', render: (row) => formatMoney(row.montoTotal) },
    { key: 'estado', header: 'Estado', width: '120px', render: (row) => <Badge variant={estadoVariant(row.estado)}>{row.estado}</Badge> },
     { key: 'subBandeja', header: 'Sub-bandeja', width: '130px', render: (row) => <span className="text-xs text-text-base/65">{row.subBandeja}</span> },
    { key: 'fechaRecepcion', header: 'Recepción', width: '120px', render: (row) => formatDate(row.fechaRecepcion) },
     { key: 'acciones', header: '', width: '120px', render: (row) => (<Button variant="ghost" size="sm" onClick={(e) => { e.stopPropagation(); setSelectedId(row.id); }} className="text-primary-700">Detalle</Button>) },
  ], []);

  const handleFilterChange = useCallback((partial: Partial<typeof filters>) => setFilters(partial), [setFilters]);

  const openDetail = useCallback((row: FacturaListItemDto) => {
    setSelectedId(row.id);
    setAction(null);
    setResultado('');
    setMotivo('');
    setExpedienteId(row.expedienteId ?? '');
    setContratoReferencia(row.contratoReferencia ?? '');
  }, []);

  const closeDetail = useCallback(() => {
    setSelectedId(null);
    setAction(null);
  }, []);

  const submitAction = useCallback(async () => {
    if (!selectedId || !selectedFactura || !action) return;
    try {
      switch (action) {
        case 'validar':
          await validarMutation.mutateAsync({ id: selectedId, req: { resultado } });
          setToast({ type: 'success', message: 'Factura validada.' });
          break;
        case 'aprobar':
          await aprobarMutation.mutateAsync({ id: selectedId });
          setToast({ type: 'success', message: 'Factura aprobada.' });
          break;
        case 'rechazar':
          await rechazarMutation.mutateAsync({ id: selectedId, req: { motivo } });
          setToast({ type: 'success', message: 'Factura rechazada.' });
          break;
        case 'pagar':
          await pagarMutation.mutateAsync({ id: selectedId, req: { fechaPago } });
          setToast({ type: 'success', message: 'Factura pagada.' });
          break;
        case 'vincular':
          await vincularMutation.mutateAsync({
            id: selectedId,
            req: {
              expedienteId: expedienteId || undefined,
              contratoReferencia: contratoReferencia || undefined,
            },
          });
          setToast({ type: 'success', message: 'Vinculación actualizada.' });
          break;
      }
      setAction(null);
    } catch {
      setToast({ type: 'error', message: 'No se pudo completar la acción.' });
    }
  }, [action, selectedFactura, selectedId, resultado, motivo, fechaPago, expedienteId, contratoReferencia, validarMutation, aprobarMutation, rechazarMutation, pagarMutation, vincularMutation]);

  const canValidate = selectedFactura?.estado === 'Recibido';
  const canReview = selectedFactura?.estado === 'Revision';
  const canPay = selectedFactura?.estado === 'Aprobado';

  return (
    <div className="space-y-4">
      <div className="flex flex-col gap-2">
        <h2 className="text-xl font-semibold text-text-base">Facturas DTE</h2>
        <p className="text-sm text-text-base/55">Seguimiento operativo de intake, revisión y pago.</p>
      </div>

      <div className="rounded border border-amber-200 bg-amber-50 p-4 text-sm text-amber-900 space-y-1">
        <p className="font-medium">Integraciones diferidas</p>
        <p>SII polling, Mercado Público, ChileProveedor, libro de compras y automatización XML siguen fuera de este MVP.</p>
      </div>

      <div className="rounded border border-border-base bg-surface p-4 space-y-4">
        <div className="flex flex-wrap gap-2">
          {SUBBANDEJAS.map((item) => (
            <Button key={item.value} variant={filters.subBandeja === item.value ? 'primary' : 'secondary'} size="sm" onClick={() => handleFilterChange({ subBandeja: item.value })}>
              {item.label}
            </Button>
          ))}
        </div>

        <div className="grid gap-3 md:grid-cols-5">
          <Input placeholder="Proveedor" value={filters.proveedor ?? ''} onChange={(e) => handleFilterChange({ proveedor: e.target.value || undefined })} />
          <Select
            options={FORMATO_OPTIONS}
            value={filters.formato ?? ''}
            onChange={(e) => handleFilterChange({ formato: e.target.value || undefined })}
          />
          <Select
            options={ESTADO_OPTIONS}
            placeholder="Estado"
            value={filters.estado ?? ''}
            onChange={(e) => handleFilterChange({ estado: (e.target.value || undefined) as FacturaEstado | undefined })}
          />
          <Input type="date" value={filters.fechaDesde ?? ''} onChange={(e) => handleFilterChange({ fechaDesde: e.target.value || undefined })} />
          <Input type="date" value={filters.fechaHasta ?? ''} onChange={(e) => handleFilterChange({ fechaHasta: e.target.value || undefined })} />
        </div>

        <div className="flex justify-between gap-2">
          <Button variant="ghost" size="sm" onClick={resetFilters}>Limpiar filtros</Button>
          <div className="text-xs text-text-base/55 self-center">{SUBBANDEJAS.find((s) => s.value === filters.subBandeja)?.helper}</div>
        </div>
      </div>

      {isError && <div className="rounded border border-red-200 bg-red-50 p-3 text-sm text-red-700">Error al cargar las facturas.</div>}

      <DataGrid columns={columns} data={list?.items ?? []} loading={isLoading} emptyMessage="No hay facturas para los filtros seleccionados." onRowClick={openDetail} />

      {list && (
        <Pagination
          pagina={list.pagina}
          totalPaginas={list.totalPaginas}
          totalItems={list.totalItems}
          tamanoPagina={filters.pageSize}
          onChange={setPage}
          onTamanoPaginaChange={setPageSize}
        />
      )}

      <ModalDialog open={!!selectedId} title="Detalle de factura" onClose={closeDetail} size="lg" footer={<Button variant="secondary" size="sm" onClick={closeDetail}>Cerrar</Button>}>
        {detailQuery.isLoading ? (
          <div className="flex items-center justify-center py-12"><Spinner size="lg" /></div>
        ) : detailQuery.isError ? (
          <div className="text-sm text-red-600">Error al cargar el detalle.</div>
        ) : selectedFactura ? (
          <div className="space-y-4">
            <FacturaSummary factura={selectedFactura} />

            <div className="flex flex-wrap gap-2 border-y border-border-base py-3">
              <Button variant="primary" size="sm" disabled={!canValidate} onClick={() => setAction('validar')}>Validar</Button>
              <Button variant="secondary" size="sm" disabled={!canReview} onClick={() => setAction('aprobar')}>Aprobar</Button>
              <Button variant="danger" size="sm" disabled={!canReview} onClick={() => setAction('rechazar')}>Rechazar</Button>
              <Button variant="secondary" size="sm" disabled={!canPay} onClick={() => setAction('pagar')}>Pagar</Button>
              <Button variant="ghost" size="sm" onClick={() => setAction('vincular')}>Vincular</Button>
            </div>

            <div className="grid gap-4 md:grid-cols-2">
              <div>
                <h3 className="mb-2 text-sm font-semibold text-text-base">Vínculos</h3>
                <p className="text-sm text-text-base/65">Expediente: {selectedFactura.expedienteId ?? '—'}</p>
                <p className="text-sm text-text-base/65">Contrato: {selectedFactura.contratoReferencia ?? '—'}</p>
                <p className="text-sm text-text-base/65">Validación: {selectedFactura.validacionResultado ?? 'Sin validar'}</p>
                <p className="text-sm text-text-base/65">Pago: {formatDate(selectedFactura.fechaPago)}</p>
              </div>
              <div>
                <h3 className="mb-2 text-sm font-semibold text-text-base">Historial</h3>
                <div className="max-h-60 space-y-2 overflow-auto rounded border border-border-base bg-surface-secondary p-3">
                  {selectedFactura.historial.map((item) => (
                    <div key={item.id} className="rounded bg-surface p-3 text-xs text-text-base/65 shadow-sm">
                      <div className="flex items-center justify-between gap-2">
                        <span className="font-medium text-text-base/70">{item.accion}</span>
                        <span>{formatDate(item.ocurridoEn)}</span>
                      </div>
                      <p>{item.estadoAnterior ?? '—'} → {item.estadoNuevo}</p>
                      {item.detalle && <p className="text-text-base/55">{item.detalle}</p>}
                    </div>
                  ))}
                </div>
              </div>
            </div>

            {action && (
              <div className="rounded border border-primary-200 bg-primary-50 p-4 space-y-3">
                <p className="text-sm font-medium text-primary-800">Acción: {action}</p>
                {action === 'validar' && <Input placeholder="Resultado de validación" value={resultado} onChange={(e) => setResultado(e.target.value)} />}
                {action === 'rechazar' && <Input placeholder="Motivo de rechazo" value={motivo} onChange={(e) => setMotivo(e.target.value)} />}
                {action === 'pagar' && <Input type="date" value={fechaPago} onChange={(e) => setFechaPago(e.target.value)} />}
                {action === 'vincular' && (
                  <div className="grid gap-2 md:grid-cols-2">
                    <Input placeholder="Expediente ID" value={expedienteId} onChange={(e) => setExpedienteId(e.target.value)} />
                    <Input placeholder="Contrato referencia" value={contratoReferencia} onChange={(e) => setContratoReferencia(e.target.value)} />
                  </div>
                )}
                <div className="flex justify-end gap-2">
                  <Button variant="ghost" size="sm" onClick={() => setAction(null)}>Cancelar</Button>
                  <Button
                    variant="primary"
                    size="sm"
                    loading={validarMutation.isPending || aprobarMutation.isPending || rechazarMutation.isPending || pagarMutation.isPending || vincularMutation.isPending}
                    onClick={submitAction}
                    disabled={action === 'validar' ? !resultado.trim() : action === 'rechazar' ? !motivo.trim() : action === 'vincular' ? (!expedienteId.trim() && !contratoReferencia.trim()) : false}
                  >
                    Confirmar
                  </Button>
                </div>
              </div>
            )}
          </div>
        ) : null}
      </ModalDialog>

      {toast && <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />}
    </div>
  );
}
