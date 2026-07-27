import { useHasPermission } from '../../hooks/usePermissions';
import { CorforSection } from './AdminCatalogosPage';

export default function AdminMantenedorCorrelativosPage() {
  const canEdit = useHasPermission('admin.catalogos.editar');

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-lg font-semibold text-gray-800">Correlativos</h2>
        <p className="mt-1 text-sm text-gray-500">Administración de SECORFOR.</p>
      </div>
      <CorforSection canEdit={canEdit} />
    </div>
  );
}
