// ─── Enums ───────────────────────────────────────────────────────────────────

export type TipoReporte =
  | 'Correlativo'
  | 'RangoFechas'
  | 'DespachoInterno'
  | 'DiarioMensual'
  | 'NoRecibidos';

export type FormatoExportacion = 'Pantalla' | 'Excel' | 'PDF';

export type TipoFormato =
  | 'REC'
  | 'PAR'
  | 'MEM'
  | 'DES'
  | 'CIR'
  | 'INF'
  | 'OFI'
  | 'RES'
  | 'ORD'
  | 'CAR';

// ─── Filter DTO ──────────────────────────────────────────────────────────────

export interface FiltrosReporte {
  fechaInicio?: string;
  fechaFin?: string;
  formatoDocumento?: TipoFormato;
  departamentoId?: string;
  correlativoInicio?: number;
  correlativoFin?: number;
}

// ─── Request DTO ─────────────────────────────────────────────────────────────

export interface GenerarReporteRequest {
  tipo: TipoReporte;
  filtros: FiltrosReporte;
  formato: FormatoExportacion;
}

// ─── Response DTO ─────────────────────────────────────────────────────────────

export interface ReporteRowDto {
  columnas: Record<string, unknown>;
}

export interface ReporteDto {
  id: string;
  tipo: string;
  filtros: string;
  fechaGeneracion: string;
  generadoPorId: string;
  formato: string;
  archivoRuta: string | null;
  datos: ReporteRowDto[] | null;
}
