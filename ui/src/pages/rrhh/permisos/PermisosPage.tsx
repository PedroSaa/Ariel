import { usePermisosList } from '../../../hooks/useRrhh';
import { PermisosView } from './PermisosView';

export default function PermisosPage() {
  const { data, isLoading, filters, setPage } = usePermisosList();

  return (
    <PermisosView
      data={data}
      isLoading={isLoading}
      page={filters.page ?? 1}
      onPageChange={setPage}
    />
  );
}
