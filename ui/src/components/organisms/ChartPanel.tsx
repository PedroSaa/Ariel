import type { ReporteRowDto } from '../../types/reporte';
import {
  BarChart,
  Bar,
  PieChart,
  Pie,
  Cell,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend,
  ResponsiveContainer,
} from 'recharts';
import Spinner from '../atoms/Spinner';

// ─── Color palette ──────────────────────────────────────────────────────────

const COLORS = [
  'var(--primary-500)',
  'var(--primary-600)',
  'var(--primary-700)',
  'var(--primary-200)',
  'var(--primary-100)',
  'var(--primary-50)',
];

// ─── Helpers ────────────────────────────────────────────────────────────────

function extractChartData(rows: ReporteRowDto[]): { name: string; value: number }[] {
  if (rows.length === 0) return [];

  const firstRow = rows[0].columnas;
  const keys = Object.keys(firstRow);

  // Find the first string column for labels and first numeric column for values
  const labelKey = keys.find(
    (k) => typeof firstRow[k] === 'string',
  ) ?? keys[0];
  const valueKey = keys.find(
    (k) => typeof firstRow[k] === 'number',
  ) ?? keys[1] ?? keys[0];

  return rows.map((row) => ({
    name: String(row.columnas[labelKey] ?? ''),
    value: Number(row.columnas[valueKey]) || 0,
  }));
}

// ─── Loading fallback ───────────────────────────────────────────────────────

function ChartLoading() {
  return (
    <div className="flex items-center justify-center h-64">
      <Spinner size="md" />
    </div>
  );
}

// ─── Props ──────────────────────────────────────────────────────────────────

interface ChartPanelProps {
  data: ReporteRowDto[];
  chartType?: 'bar' | 'pie';
  loading?: boolean;
  error?: string | null;
  emptyMessage?: string;
}

// ─── Component ──────────────────────────────────────────────────────────────

export default function ChartPanel({
  data,
  chartType = 'bar',
  loading = false,
  error = null,
  emptyMessage = 'No hay datos para mostrar.',
}: ChartPanelProps) {
  if (loading) {
    return (
      <div className="rounded-lg border border-border-base bg-surface p-6">
        <ChartLoading />
      </div>
    );
  }

  if (error) {
    return (
      <div className="rounded-lg border border-border-base bg-surface-secondary p-6">
        <div className="text-center text-sm text-text-base">
          <p className="font-medium mb-1">Error al cargar el gráfico</p>
          <p className="text-text-base/65">{error}</p>
        </div>
      </div>
    );
  }

  const chartData = extractChartData(data);

  if (chartData.length === 0) {
    return (
      <div className="rounded-lg border border-border-base bg-surface p-12">
        <p className="text-center text-sm text-text-base/45">{emptyMessage}</p>
      </div>
    );
  }

  return (
    <div className="rounded-lg border border-border-base bg-surface p-6">
      <ResponsiveContainer width="100%" height={320}>
        {chartType === 'pie' ? (
          <PieChart>
            <Pie
              data={chartData}
              dataKey="value"
              nameKey="name"
              cx="50%"
              cy="50%"
              outerRadius={100}
              label={({ name, value }) => `${name}: ${value}`}
            >
              {chartData.map((_, index) => (
                <Cell
                  key={`cell-${index}`}
                  fill={COLORS[index % COLORS.length]}
                />
              ))}
            </Pie>
            <Tooltip />
            <Legend />
          </PieChart>
        ) : (
          <BarChart data={chartData}>
            <CartesianGrid strokeDasharray="3 3" />
            <XAxis dataKey="name" />
            <YAxis />
            <Tooltip />
            <Legend />
            <Bar dataKey="value" fill={COLORS[0]} name="Cantidad" />
          </BarChart>
        )}
      </ResponsiveContainer>
    </div>
  );
}
