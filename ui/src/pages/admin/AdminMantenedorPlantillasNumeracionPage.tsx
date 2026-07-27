import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import Button from '../../components/atoms/Button';
import FormField from '../../components/molecules/FormField';
import ModalDialog from '../../components/organisms/ModalDialog';
import { useHasPermission } from '../../hooks/usePermissions';
import {
  createPlantillaNumeracion,
  listPlantillasNumeracion,
  togglePlantillaNumeracion,
  updatePlantillaNumeracion,
  type PlantillaNumeracionDto,
  type UpdatePlantillaData,
} from '../../lib/api/admin/plantillasNumeracionApi';

function getErrorMessage(error: unknown, fallback: string): string {
  if (error && typeof error === 'object') {
    const err = error as { userMessage?: string; message?: string };
    return err.userMessage || err.message || fallback;
  }
  return fallback;
}

const schema = z.object({
  id: z.coerce.number().int().positive('El Id debe ser un número positivo.'),
  descripcion: z.string().min(1, 'La descripción es obligatoria.').max(255, 'Máximo 255 caracteres.'),
  patron: z.string().min(1, 'El patrón es obligatorio.').max(200, 'Máximo 200 caracteres.'),
});

type FormData = z.infer<typeof schema>;
type Mode = 'crear' | 'editar' | null;

export default function AdminMantenedorPlantillasNumeracionPage() {
  const canEdit = useHasPermission('admin.catalogos.editar');
  const qc = useQueryClient();
  const [modal, setModal] = useState<Mode>(null);
  const [selected, setSelected] = useState<PlantillaNumeracionDto | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [status, setStatus] = useState<string | null>(null);
  const [search, setSearch] = useState('');

  const form = useForm<FormData>({ resolver: zodResolver(schema) });
  const isEdit = modal === 'editar';

  const { data, isLoading, isError, error: queryError } = useQuery({
    queryKey: ['admin-numeracion', 'plantillas'],
    queryFn: () => listPlantillasNumeracion(),
  });

  const filteredData = (data ?? []).filter((item) => {
    const q = search.trim().toLowerCase();
    if (!q) return true;
    return String(item.id).includes(q)
      || item.descripcion.toLowerCase().includes(q)
      || item.patron.toLowerCase().includes(q);
  });

  const createMut = useMutation({
    mutationFn: createPlantillaNumeracion,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-numeracion', 'plantillas'] });
      setModal(null);
      setError(null);
      setStatus('Plantilla creada correctamente.');
    },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo crear la plantilla.')),
  });

  const updateMut = useMutation({
    mutationFn: ({ id, body }: { id: number; body: UpdatePlantillaData }) =>
      updatePlantillaNumeracion(id, body),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-numeracion', 'plantillas'] });
      setModal(null);
      setError(null);
      setStatus('Plantilla actualizada correctamente.');
    },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo actualizar la plantilla.')),
  });

  const toggleMut = useMutation({
    mutationFn: togglePlantillaNumeracion,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-numeracion', 'plantillas'] });
      setStatus('Estado actualizado correctamente.');
    },
    onError: (err) => setError(getErrorMessage(err, 'No se pudo cambiar el estado.')),
  });

  function openCreate() {
    setSelected(null);
    form.reset({ id: 0, descripcion: '', patron: '' });
    setModal('crear');
    setError(null);
  }

  function openEdit(item: PlantillaNumeracionDto) {
    setSelected(item);
    form.reset({ id: item.id, descripcion: item.descripcion, patron: item.patron });
    setModal('editar');
    setError(null);
  }

  function handleSubmit(data: FormData) {
    if (isEdit && selected) {
      updateMut.mutate({ id: selected.id, body: { descripcion: data.descripcion, patron: data.patron } });
    } else {
      createMut.mutate({ id: data.id, descripcion: data.descripcion, patron: data.patron });
    }
  }

  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h2 className="text-lg font-semibold text-gray-800">Plantillas de Numeración</h2>
          <p className="mt-1 text-sm text-gray-500">
            Administración de patrones para numeración automática de documentos.
          </p>
        </div>
        {canEdit && (
          <Button onClick={openCreate} variant="primary">
            Nueva Plantilla
          </Button>
        )}
      </div>

      {/* Búsqueda */}
      <div>
        <input
          type="text"
          placeholder="Buscar por Id, descripción o patrón..."
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
        />
      </div>

      {/* Mensajes */}
      {error && (
        <div className="rounded-md bg-red-50 p-3 text-sm text-red-700">{error}</div>
      )}
      {status && (
        <div className="rounded-md bg-green-50 p-3 text-sm text-green-700">{status}</div>
      )}

      {/* Tabla */}
      <div className="overflow-x-auto rounded-lg border border-gray-200">
        <table className="min-w-full divide-y divide-gray-200 text-sm">
          <thead className="bg-gray-50">
            <tr>
              <th className="px-4 py-3 text-left font-medium text-gray-600">Id</th>
              <th className="px-4 py-3 text-left font-medium text-gray-600">Descripción</th>
              <th className="px-4 py-3 text-left font-medium text-gray-600">Patrón</th>
              <th className="px-4 py-3 text-center font-medium text-gray-600">Activo</th>
              {canEdit && <th className="px-4 py-3 text-center font-medium text-gray-600">Acciones</th>}
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-100">
            {isLoading ? (
              <tr>
                <td colSpan={canEdit ? 5 : 4} className="px-4 py-8 text-center text-gray-400">
                  Cargando...
                </td>
              </tr>
            ) : isError ? (
              <tr>
                <td colSpan={canEdit ? 5 : 4} className="px-4 py-8 text-center text-red-500">
                  Error al cargar: {getErrorMessage(queryError, 'Error de conexión')}
                </td>
              </tr>
            ) : filteredData.length === 0 ? (
              <tr>
                <td colSpan={canEdit ? 5 : 4} className="px-4 py-8 text-center text-gray-400">
                  No hay plantillas registradas.
                </td>
              </tr>
            ) : (
              filteredData.map((item) => (
                <tr key={item.id} className="hover:bg-gray-50">
                  <td className="px-4 py-3 font-mono text-gray-900">{item.id}</td>
                  <td className="px-4 py-3 text-gray-900">{item.descripcion}</td>
                  <td className="px-4 py-3 font-mono text-sm text-gray-600">{item.patron}</td>
                  <td className="px-4 py-3 text-center">
                    <span
                      className={`inline-flex rounded-full px-2 py-0.5 text-xs font-medium ${
                        item.activo
                          ? 'bg-green-100 text-green-700'
                          : 'bg-red-100 text-red-700'
                      }`}
                    >
                      {item.activo ? 'Sí' : 'No'}
                    </span>
                  </td>
                  {canEdit && (
                    <td className="px-4 py-3 text-center">
                      <div className="flex items-center justify-center gap-2">
                        <Button variant="ghost" size="sm" onClick={() => openEdit(item)}>
                          Editar
                        </Button>
                        <Button
                          variant="ghost"
                          size="sm"
                          onClick={() => toggleMut.mutate(item.id)}
                        >
                          {item.activo ? 'Desactivar' : 'Activar'}
                        </Button>
                      </div>
                    </td>
                  )}
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Modal */}
      <ModalDialog
        open={modal !== null}
        onClose={() => setModal(null)}
        title={isEdit ? 'Editar Plantilla' : 'Nueva Plantilla'}
      >
        <form onSubmit={form.handleSubmit(handleSubmit)} className="space-y-4">
          <FormField label="Id" error={form.formState.errors.id?.message}>
            <input
              {...form.register('id')}
              type="number"
              disabled={isEdit}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none disabled:bg-gray-100"
            />
          </FormField>
          <FormField label="Descripción" error={form.formState.errors.descripcion?.message}>
            <input
              {...form.register('descripcion')}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm focus:border-blue-500 focus:outline-none"
            />
          </FormField>
          <FormField label="Patrón" error={form.formState.errors.patron?.message}>
            <input
              {...form.register('patron')}
              className="w-full rounded-md border border-gray-300 px-3 py-2 text-sm font-mono focus:border-blue-500 focus:outline-none"
              placeholder="Ej: DOC-{YYYY}-#####"
            />
          </FormField>
          <div className="flex justify-end gap-3 pt-2">
            <Button variant="secondary" onClick={() => setModal(null)} type="button">
              Cancelar
            </Button>
            <Button variant="primary" type="submit" loading={createMut.isPending || updateMut.isPending}>
              {isEdit ? 'Guardar Cambios' : 'Crear'}
            </Button>
          </div>
        </form>
      </ModalDialog>
    </div>
  );
}
