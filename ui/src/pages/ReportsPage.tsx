import { useState, useCallback, useMemo } from 'react';
import Input from '../components/atoms/Input';
import Select from '../components/atoms/Select';
import Button from '../components/atoms/Button';
import Spinner from '../components/atoms/Spinner';
import AlertToast from '../components/molecules/AlertToast';
import DataGrid, { type ColumnDef } from '../components/organisms/DataGrid';
import ChartPanel from '../components/organisms/ChartPanel';
import ReportTypeSelector from '../components/molecules/ReportTypeSelector';
import { useGenerarReporte, useDescargarReporte } from '../hooks/useReportes';
import type {
  TipoReporte,
  FormatoExportacion,
  TipoFormato,
  FiltrosReporte,
  ReporteRowDto,
} from '../types/reporte';

// ─── Constants ──────────────────────────────────────────────────────────────

const FORMATO_OPTIONS: { value: FormatoExportacion; label: string }[] = [
  { value: 'Pantalla', label: 'Pantalla' },
  { value: 'Excel', label: 'Excel (.xlsx)' },
  { value: 'PDF', label: 'PDF' },
];

const TIPO_FORMATO_OPTIONS: { value: string; label: string }[] = [
  { value: '', label: 'Todos' },
  { value: 'REC', label: 'REC — Recibido' },
  { value: 'PAR', label: 'PAR — Parte' },
  { value: 'MEM', label: 'MEM — Memorándum' },
  { value: 'DES', label: 'DES — Decreto' },
  { value: 'CIR', label: 'CIR — Circular' },
  { value: 'INF', label: 'INF — Informe' },
  { value: 'OFI', label: 'OFI — Oficio' },
  { value: 'RES', label: 'RES — Resolución' },
  { value: 'ORD', label: 'ORD — Orden' },
  { value: 'CAR', label: 'CAR — Carta' },
];

const DEFAULT_FILTERS: FiltrosReporte = {};

// ─── DataGrid columns for dynamic report rows ───────────────────────────────

function buildColumns(rows: ReporteRowDto[]): ColumnDef<ReporteRowDto & { id: string }>[] {
  if (rows.length === 0) return [];
  const sampleKeys = Object.keys(rows[0].columnas);
  return sampleKeys.map((key) => ({
    key,
    header: key.charAt(0).toUpperCase() + key.slice(1).replace(/([A-Z])/g, ' $1'),
    truncate: true,
    render: (row: ReporteRowDto) => String(row.columnas[key] ?? ''),
  }));
}

// ─── Page ───────────────────────────────────────────────────────────────────

export default function ReportsPage() {
  // ─── Form state ─────────────────────────────────────────────────────────
  const [tipo, setTipo] = useState<TipoReporte>('Correlativo');
  const [filtros, setFiltros] = useState<FiltrosReporte>(DEFAULT_FILTERS);
  const [formato, setFormato] = useState<FormatoExportacion>('Pantalla');

  // ─── Mutations ──────────────────────────────────────────────────────────
  const generar = useGenerarReporte();
  const descargar = useDescargarReporte();

  // ─── Toast ──────────────────────────────────────────────────────────────
  const [toast, setToast] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  // ─── Last generated report (for display) ────────────────────────────────
  const lastReport = generar.data;

  // ─── Handlers ───────────────────────────────────────────────────────────
  const handleGenerar = useCallback(async () => {
    try {
      const result = await generar.mutateAsync({ tipo, filtros, formato });

      if (formato === 'Pantalla') {
        setToast({ type: 'success', message: 'Reporte generado correctamente.' });
      } else {
        // Trigger download for Excel/PDF
        const ext = formato === 'Excel' ? 'xlsx' : 'pdf';
        await descargar.mutateAsync({
          id: result.id,
          formato: formato === 'Excel' ? 'excel' : 'pdf',
          filename: `reporte_${tipo.toLowerCase()}.${ext}`,
        });
        setToast({ type: 'success', message: `Reporte descargado como ${formato}.` });
      }
    } catch (err: unknown) {
      const msg =
        (err as { userMessage?: string })?.userMessage ??
        (err instanceof Error ? err.message : 'Error desconocido al generar el reporte.');
      setToast({ type: 'error', message: msg });
    }
  }, [tipo, filtros, formato, generar, descargar]);

  const updateFiltro = useCallback((partial: Partial<FiltrosReporte>) => {
    setFiltros((prev) => ({ ...prev, ...partial }));
  }, []);

  const resetFiltros = useCallback(() => {
    setFiltros(DEFAULT_FILTERS);
  }, []);

  const isGenerating = generar.isPending || descargar.isPending;

  // ─── Prepare grid data ──────────────────────────────────────────────────
  const gridRows: (ReporteRowDto & { id: string })[] = useMemo(() => {
    const datos = lastReport?.datos;
    if (!datos || formato !== 'Pantalla') return [];
    return datos.map((row, index) => ({
      ...row,
      id: `row-${index}`,
    }));
  }, [lastReport, formato]);

  const columns = useMemo(() => buildColumns(gridRows), [gridRows]);
  const chartData = lastReport?.datos ?? [];

  return (
    <div className="flex flex-col gap-6">
      {/* ── Page Header ───────────────────────────────────────────────── */}
      <div>
        <h1 className="text-xl font-semibold text-text-base">Reportes</h1>
        <p className="mt-1 text-sm text-text-base/55">
          Genere reportes de documentos según filtros y tipo de reporte.
        </p>
      </div>

      {/* ── Report Type ────────────────────────────────────────────────── */}
      <ReportTypeSelector value={tipo} onChange={setTipo} disabled={isGenerating} />

      {/* ── Filters ────────────────────────────────────────────────────── */}
      <div className="space-y-3 rounded-lg border border-border-base bg-surface p-4">
        <h2 className="text-sm font-semibold text-text-base/70">Filtros</h2>

        <div className="flex flex-wrap gap-3 items-end">
          {/* Fecha Inicio */}
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Fecha Inicio</label>
            <Input
              type="date"
              value={filtros.fechaInicio ?? ''}
              onChange={(e) => updateFiltro({ fechaInicio: e.target.value || undefined })}
              className="w-full sm:w-40"
            />
          </div>

          {/* Fecha Fin */}
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Fecha Fin</label>
            <Input
              type="date"
              value={filtros.fechaFin ?? ''}
              onChange={(e) => updateFiltro({ fechaFin: e.target.value || undefined })}
              className="w-full sm:w-40"
            />
          </div>

          {/* Correlativo Inicio */}
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Correlativo Desde</label>
            <Input
              type="number"
              placeholder="Desde"
              value={filtros.correlativoInicio ?? ''}
              onChange={(e) =>
                updateFiltro({
                  correlativoInicio: e.target.value ? Number(e.target.value) : undefined,
                })
              }
              className="w-full sm:w-32"
            />
          </div>

          {/* Correlativo Fin */}
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Correlativo Hasta</label>
            <Input
              type="number"
              placeholder="Hasta"
              value={filtros.correlativoFin ?? ''}
              onChange={(e) =>
                updateFiltro({
                  correlativoFin: e.target.value ? Number(e.target.value) : undefined,
                })
              }
              className="w-full sm:w-32"
            />
          </div>

          {/* Formato Documento */}
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Formato Documento</label>
            <Select
              options={TIPO_FORMATO_OPTIONS}
              placeholder="Todos"
              value={filtros.formatoDocumento ?? ''}
              onChange={(e) =>
                updateFiltro({
                  formatoDocumento: (e.target.value as TipoFormato) || undefined,
                })
              }
              className="w-full sm:w-44"
            />
          </div>

          <Button variant="secondary" size="sm" onClick={resetFiltros}>
            Limpiar
          </Button>
        </div>
      </div>

      {/* ── Format + Generate ───────────────────────────────────────────── */}
      <div className="rounded-lg border border-border-base bg-surface p-4">
        <div className="flex items-end gap-4 flex-wrap">
          <div className="flex flex-col gap-1">
            <label className="text-xs font-medium text-text-base/65">Formato de salida</label>
            <Select
              options={FORMATO_OPTIONS}
              value={formato}
              onChange={(e) => setFormato(e.target.value as FormatoExportacion)}
              className="w-full sm:w-44"
            />
          </div>

          <Button
            variant="primary"
            size="md"
            loading={isGenerating}
            onClick={handleGenerar}
            disabled={isGenerating}
          >
            Generar Reporte
          </Button>
        </div>
      </div>

      {/* ── Results ─────────────────────────────────────────────────────── */}
      {generar.isError && !generar.isPending && !lastReport && (
        <div className="rounded-lg border border-red-200 bg-red-50 p-8 text-center">
          <p className="mb-1 text-sm font-medium text-red-600">Error al generar el reporte</p>
          <p className="text-xs text-red-400">
            {(generar.error as { userMessage?: string })?.userMessage ??
              'Ocurrió un error. Revise los filtros e intente nuevamente.'}
          </p>
        </div>
      )}

      {isGenerating && (
        <div className="flex items-center justify-center py-12">
          <Spinner size="lg" />
          <span className="ml-3 text-sm text-text-base/55">Generando reporte...</span>
        </div>
      )}

      {lastReport && formato === 'Pantalla' && (
        <>
          {/* Chart */}
          <ChartPanel
            data={chartData}
            chartType="bar"
            emptyMessage="El reporte no contiene datos para graficar."
          />

          {/* Data Grid */}
          {gridRows.length > 0 && (
            <DataGrid<ReporteRowDto & { id: string }>
              columns={columns}
              data={gridRows}
              emptyMessage="El reporte no contiene registros."
            />
          )}

          {gridRows.length === 0 && lastReport.datos && lastReport.datos.length === 0 && (
            <div className="rounded-lg border border-border-base bg-surface p-8">
              <p className="text-center text-sm text-text-base/45">
                El reporte no contiene registros para los filtros seleccionados.
              </p>
            </div>
          )}
        </>
      )}

      {toast && (
        <AlertToast type={toast.type} message={toast.message} onClose={() => setToast(null)} />
      )}
    </div>
  );
}
