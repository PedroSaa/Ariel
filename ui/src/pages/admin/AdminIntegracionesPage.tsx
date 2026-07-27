import { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import {
  getIntegraciones,
  actualizarIntegracion,
  type IntegracionDto,
  type ActualizarIntegracionData,
} from '../../lib/api/admin/adminIntegracionesApi';
import Spinner from '../../components/atoms/Spinner';
import IconButton from '../../components/atoms/IconButton';
import ModalDialog from '../../components/organisms/ModalDialog';
import Button from '../../components/atoms/Button';
import { useHasPermission } from '../../hooks/usePermissions';
import { PERMISSIONS } from '../../lib/generated/permissionCatalog';

function getErrorMessage(error: unknown, fallback: string): string {
  if (error && typeof error === 'object') {
    const err = error as { userMessage?: string; message?: string };
    return err.userMessage || err.message || fallback;
  }

  return fallback;
}

function getIntegracionHint(tipo: string): string {
  switch (tipo.toLowerCase()) {
    case 'docdigital':
      return 'Configure la dirección de conexión y la clave más reciente para mantener el servicio operativo.';
    case 'firmagob':
      return 'Verifique que la dirección corresponda al entorno correcto y que la clave sea la adecuada.';
    case 'claveunica':
      return 'Use la dirección del entorno correcto y evite reemplazar la clave si no hubo cambios.';
    default:
      return 'Aún no hay validación automática disponible para esta integración.';
  }
}

export default function AdminIntegracionesPage() {
  const qc = useQueryClient();
  const canEditIntegracion = useHasPermission(PERMISSIONS.ADMIN_INTEGRACIONES_EDITAR);
  const [editing, setEditing] = useState<IntegracionDto | null>(null);
  const [formData, setFormData] = useState<ActualizarIntegracionData>({ baseUrl: '' });
  const [formError, setFormError] = useState<string | null>(null);
  const [actionMessage, setActionMessage] = useState<string | null>(null);

  const { data, isLoading, isError } = useQuery({
    queryKey: ['admin-integraciones'],
    queryFn: getIntegraciones,
  });

  const actualizarMut = useMutation({
    mutationFn: ({ id, body }: { id: string; body: ActualizarIntegracionData }) =>
      actualizarIntegracion(id, body),
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['admin-integraciones'] });
      setEditing(null);
      setFormError(null);
      setActionMessage('Integración actualizada correctamente.');
    },
    onError: (error) => {
      setFormError(getErrorMessage(error, 'No se pudo actualizar la integración.'));
    },
  });

  function openEdit(integracion: IntegracionDto) {
    if (!canEditIntegracion) return;
    setEditing(integracion);
    setFormData({ baseUrl: integracion.baseUrl, apiKey: '', activo: integracion.activo });
    setFormError(null);
    setActionMessage(null);
  }

  function handleSave() {
    if (!canEditIntegracion) return;
    if (!editing) return;

    const trimmedBaseUrl = formData.baseUrl.trim();
    if (!trimmedBaseUrl) {
      setFormError('La dirección es obligatoria.');
      return;
    }

    try {
      new URL(trimmedBaseUrl);
    } catch {
      setFormError('La dirección debe ser válida.');
      return;
    }

    setFormError(null);
    actualizarMut.mutate({ id: editing.id, body: formData });
  }

  return (
    <div>
      <div className="mb-4 flex items-center justify-between gap-3">
        <h2 className="text-lg font-semibold text-gray-800">Integraciones</h2>
        {actionMessage && (
          <span className="rounded border border-green-200 bg-green-50 px-3 py-1.5 text-sm text-green-700">
            {actionMessage}
          </span>
        )}
      </div>

      {isLoading && (
        <div className="flex justify-center py-12"><Spinner size="lg" /></div>
      )}

      {isError && (
        <p className="text-red-600 text-sm">No se pudieron cargar las integraciones.</p>
      )}

      {data && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
          {data.map((integracion) => (
            <div key={integracion.id} className="bg-white border border-gray-200 rounded-lg p-4 shadow-sm">
              <div className="flex items-start justify-between mb-2">
                <div>
                  <h3 className="font-semibold text-gray-800 text-sm">{integracion.nombre}</h3>
                  <span className="text-xs text-gray-400 uppercase tracking-wide">{integracion.tipo}</span>
                </div>
                <span className={`inline-block px-2 py-0.5 rounded-full text-xs font-medium ${integracion.activo ? 'bg-green-100 text-green-700' : 'bg-gray-100 text-gray-500'}`}>
                  {integracion.activo ? 'Activo' : 'Inactivo'}
                </span>
              </div>
              <p className="text-xs text-gray-600 mb-1">
                <span className="font-medium">URL:</span> {integracion.baseUrl}
              </p>
              <p className="text-xs text-gray-600 mb-1">
                <span className="font-medium">Servicio:</span> {integracion.nombre}
              </p>
              <p className="text-xs text-gray-500 font-mono mb-3">{integracion.apiKeyMasked}</p>
              <p className="mb-4 text-xs text-gray-500">{getIntegracionHint(integracion.tipo)}</p>
              {canEditIntegracion && (
                <IconButton
                  name="settings"
                  tooltip="Editar configuración"
                  onClick={() => openEdit(integracion)}
                />
              )}
            </div>
          ))}
          {data.length === 0 && (
            <div className="col-span-full rounded border border-dashed border-gray-300 bg-white px-6 py-10 text-center text-sm text-gray-500">
              No hay integraciones configuradas todavía.
            </div>
          )}
        </div>
      )}

      {editing && canEditIntegracion && (
        <ModalDialog
          open={editing !== null}
          title="Editar integración"
          onClose={() => { setEditing(null); setFormError(null); }}
          footer={(
            <>
              <Button variant="secondary" onClick={() => { setEditing(null); setFormError(null); }}>
                Cancelar
              </Button>
              <Button onClick={handleSave} loading={actualizarMut.isPending}>
                Guardar
              </Button>
            </>
          )}
        >
          <p className="mb-1 text-sm font-medium text-gray-800">{editing.nombre}</p>
          <p className="mb-4 text-sm text-gray-500">{getIntegracionHint(editing.tipo)}</p>

          {formError && (
            <div className="mb-4 rounded border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
              {formError}
            </div>
          )}

          <div className="space-y-3">
            <div>
              <label className="mb-1 block text-xs text-gray-600">Dirección base</label>
              <input
                type="url"
                value={formData.baseUrl ?? ''}
                onChange={(e) => setFormData((f) => ({ ...f, baseUrl: e.target.value }))}
                className="w-full rounded border border-gray-300 px-3 py-2 text-sm"
                placeholder="https://api.ejemplo.gob.cl"
              />
            </div>
            <div>
              <label className="mb-1 block text-xs text-gray-600">Clave de acceso (dejar vacío para mantener)</label>
              <input
                type="password"
                value={formData.apiKey ?? ''}
                onChange={(e) => setFormData((f) => ({ ...f, apiKey: e.target.value || undefined }))}
                className="w-full rounded border border-gray-300 px-3 py-2 text-sm"
                placeholder="Nueva clave de acceso…"
              />
            </div>
            <div className="flex items-center gap-2">
              <input
                type="checkbox"
                id="activo"
                checked={formData.activo ?? false}
                onChange={(e) => setFormData((f) => ({ ...f, activo: e.target.checked }))}
                className="rounded border-gray-300"
              />
              <label htmlFor="activo" className="text-xs text-gray-600">Activo</label>
            </div>
            <div className="rounded border border-blue-100 bg-blue-50 px-3 py-2 text-xs text-blue-700">
              Esta pantalla permite actualizar la configuración, pero todavía no cuenta con una prueba automática de conexión.
            </div>
          </div>
        </ModalDialog>
      )}
    </div>
  );
}
