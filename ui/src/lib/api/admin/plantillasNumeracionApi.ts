import http from '../../http';

export interface PlantillaNumeracionDto {
  id: number;
  descripcion: string;
  patron: string | null;
  activo: boolean;
}

export interface CreatePlantillaData {
  id: number;
  descripcion: string;
  patron: string;
}

export interface UpdatePlantillaData {
  descripcion: string;
  patron: string;
}

export async function listPlantillasNumeracion(soloActivos?: boolean): Promise<PlantillaNumeracionDto[]> {
  const params = soloActivos === undefined ? '' : `?soloActivos=${soloActivos}`;
  const { data } = await http.get<PlantillaNumeracionDto[]>(`/admin/numeracion/plantillas${params}`);
  return data;
}

export async function createPlantillaNumeracion(body: CreatePlantillaData): Promise<PlantillaNumeracionDto> {
  const { data } = await http.post<PlantillaNumeracionDto>('/admin/numeracion/plantillas', body);
  return data;
}

export async function updatePlantillaNumeracion(id: number, body: UpdatePlantillaData): Promise<PlantillaNumeracionDto> {
  const { data } = await http.put<PlantillaNumeracionDto>(`/admin/numeracion/plantillas/${id}`, body);
  return data;
}

export async function togglePlantillaNumeracion(id: number): Promise<void> {
  await http.put(`/admin/numeracion/plantillas/${id}/toggle`);
}
