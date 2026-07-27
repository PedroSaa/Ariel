import { useHorasExtrasList } from '../../../hooks/useRrhh';
import { HorasExtrasView } from './HorasExtrasView';

export default function HorasExtrasPage() {
  const { data, isLoading, filters, setPage } = useHorasExtrasList();

  return (
    <HorasExtrasView
      data={data}
      isLoading={isLoading}
      page={filters.page ?? 1}
      onPageChange={setPage}
    />
  );
}
