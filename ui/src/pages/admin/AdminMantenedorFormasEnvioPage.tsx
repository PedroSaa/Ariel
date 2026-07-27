import { useHasPermission } from '../../hooks/usePermissions';
import { FormaEnvioSection } from './AdminCatalogosPage';

export default function AdminMantenedorFormasEnvioPage() {
  const canEdit = useHasPermission('admin.catalogos.editar');

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-lg font-semibold text-gray-800">Formas de envío</h2>
        <p className="mt-1 text-sm text-gray-500">Administración de SeFormaEnvio.</p>
      </div>
      <FormaEnvioSection canEdit={canEdit} />
    </div>
  );
}
