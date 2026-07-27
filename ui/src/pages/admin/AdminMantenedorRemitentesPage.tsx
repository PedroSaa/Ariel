import { useHasPermission } from '../../hooks/usePermissions';
import { SeremSection } from './AdminRemitentesPage';

export default function AdminMantenedorRemitentesPage() {
  const canEdit = useHasPermission('admin.catalogos.editar');

  return (
    <div className="space-y-6">
      <div>
        <h2 className="text-lg font-semibold text-gray-800">Remitente</h2>
        <p className="mt-1 text-sm text-gray-500">Administración de SEREM.</p>
      </div>
      <SeremSection canEdit={canEdit} />
    </div>
  );
}
