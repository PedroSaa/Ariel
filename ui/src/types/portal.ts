export interface PortalNavItemDto {
  id: string;
  label: string;
  href: string;
}

export interface PortalHomeDto {
  title: string;
  subtitle: string;
  sections: PortalNavItemDto[];
}

export interface PortalAccesoDto {
  available: boolean;
  message: string;
}

export interface OirsSeguimientoPublicoDto {
  codigoSeguimiento: string;
  materia: string;
  estado: string;
  creadoEn: string;
  actualizadoEn: string;
  respondidoEn?: string | null;
  cerradoEn?: string | null;
  respuestaOficial?: string | null;
}

export interface PortalTramiteDto {
  id: string;
  titulo: string;
  resumen: string;
  categoria: string;
  descripcion: string;
  requisitos: string[];
  publicado: boolean;
  enLinea: boolean;
  plazoDias: number | null;
  urlAtencion: string | null;
}

export interface PaginatedPortalTramitesResponse {
  items: PortalTramiteDto[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface CrearPortalOirsRequest {
  nombre: string;
  email?: string;
  telefono?: string;
  materia: string;
  descripcion?: string;
}

export interface CrearPortalOirsResult {
  solicitudId: string;
  codigoSeguimiento: string;
}
