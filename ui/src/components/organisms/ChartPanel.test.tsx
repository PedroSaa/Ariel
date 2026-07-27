import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import ChartPanel from './ChartPanel';
import type { ReporteRowDto } from '../../types/reporte';

// ─── Mock recharts ────────────────────────────────────────────────────────────

vi.mock('recharts', () => ({
  BarChart: ({ children }: { children: React.ReactNode }) => (
    <div data-testid="bar-chart">{children}</div>
  ),
  Bar: () => <div data-testid="bar" />,
  PieChart: ({ children }: { children: React.ReactNode }) => (
    <div data-testid="pie-chart">{children}</div>
  ),
  Pie: ({ children }: { children: React.ReactNode }) => (
    <div data-testid="pie">{children}</div>
  ),
  Cell: () => null,
  XAxis: () => null,
  YAxis: () => null,
  CartesianGrid: () => null,
  Tooltip: () => null,
  Legend: () => null,
  ResponsiveContainer: ({ children }: { children: React.ReactNode }) => (
    <div data-testid="responsive-container">{children}</div>
  ),
}));

// ─── Sample data ──────────────────────────────────────────────────────────────

const sampleData: ReporteRowDto[] = [
  { columnas: { mes: 'Enero', cantidad: 45 } },
  { columnas: { mes: 'Febrero', cantidad: 32 } },
  { columnas: { mes: 'Marzo', cantidad: 58 } },
];

const emptyData: ReporteRowDto[] = [];

// ═══════════════════════════════════════════════════════════════════════════════
// ChartPanel rendering states
// ═══════════════════════════════════════════════════════════════════════════════

describe('ChartPanel', () => {
  // ── Loading state ──────────────────────────────────────────────────────────

  it('renders loading spinner when loading is true', () => {
    render(<ChartPanel data={emptyData} loading={true} />);

    // Should show spinner (aria-label="Cargando")
    expect(screen.getByRole('status', { name: 'Cargando' })).toBeDefined();
    // Should NOT show chart or empty message
    expect(screen.queryByTestId('responsive-container')).toBeNull();
  });

  // ── Error state ────────────────────────────────────────────────────────────

  it('renders error message when error is provided', () => {
    render(
      <ChartPanel data={emptyData} error="Error de conexión" />,
    );

    expect(screen.getByText('Error al cargar el gráfico')).toBeDefined();
    expect(screen.getByText('Error de conexión')).toBeDefined();
    expect(screen.queryByTestId('responsive-container')).toBeNull();
  });

  // ── Empty state ────────────────────────────────────────────────────────────

  it('renders empty message when data is empty', () => {
    render(<ChartPanel data={emptyData} emptyMessage="Sin resultados." />);

    expect(screen.getByText('Sin resultados.')).toBeDefined();
    expect(screen.queryByTestId('responsive-container')).toBeNull();
  });

  it('renders default empty message when no custom message provided', () => {
    render(<ChartPanel data={emptyData} />);

    expect(screen.getByText('No hay datos para mostrar.')).toBeDefined();
  });

  // ── Bar chart rendering ────────────────────────────────────────────────────

  it('renders bar chart with data (default chartType)', () => {
    render(<ChartPanel data={sampleData} chartType="bar" />);

    // ResponsiveContainer should be visible
    expect(screen.getByTestId('responsive-container')).toBeDefined();
    // Bar chart should render
    expect(screen.getByTestId('bar-chart')).toBeDefined();
    // Pie should NOT render
    expect(screen.queryByTestId('pie-chart')).toBeNull();
  });

  // ── Pie chart rendering ────────────────────────────────────────────────────

  it('renders pie chart when chartType is pie', () => {
    render(<ChartPanel data={sampleData} chartType="pie" />);

    expect(screen.getByTestId('responsive-container')).toBeDefined();
    expect(screen.getByTestId('pie-chart')).toBeDefined();
    expect(screen.queryByTestId('bar-chart')).toBeNull();
  });

  // ── Error takes precedence over data ────────────────────────────────────────

  it('shows error even when data is provided', () => {
    render(
      <ChartPanel
        data={sampleData}
        error="Ha ocurrido un fallo"
      />,
    );

    expect(screen.getByText('Error al cargar el gráfico')).toBeDefined();
    expect(screen.queryByTestId('responsive-container')).toBeNull();
  });

  // ── Single row data still renders chart ─────────────────────────────────────

  it('renders chart with single row of data', () => {
    const singleRow: ReporteRowDto[] = [
      { columnas: { categoria: 'Única', total: 100 } },
    ];

    render(<ChartPanel data={singleRow} chartType="bar" />);

    expect(screen.getByTestId('responsive-container')).toBeDefined();
    expect(screen.getByTestId('bar-chart')).toBeDefined();
  });
});
