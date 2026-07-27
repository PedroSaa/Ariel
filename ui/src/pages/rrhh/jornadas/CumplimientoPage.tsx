import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { useAuth } from '../../../contexts/AuthContext';
import { useMiResumenJornada, useResumenEquipoJornada } from '../../../hooks/useCumplimientoJornada';
import { getDepartamentos } from '../../../lib/api/admin/adminDepartamentosApi';
import { OwnRangeSection, EquipoSection } from './CumplimientoView';

// ─── Helpers ─────────────────────────────────────────────────────────────────

/** Returns a YYYY-MM-DD string using the LOCAL calendar date (not UTC). */
function toLocalDateString(d: Date): string {
  return d.toLocaleDateString('en-CA'); // en-CA yields YYYY-MM-DD in local tz
}

function getMonthBounds(): { fechaDesde: string; fechaHasta: string } {
  const now = new Date();
  const year = now.getFullYear();
  const month = now.getMonth(); // 0-based local month
  const firstDay = new Date(year, month, 1);
  const lastDay = new Date(year, month + 1, 0);
  return {
    fechaDesde: toLocalDateString(firstDay),
    fechaHasta: toLocalDateString(lastDay),
  };
}

function getTodayString(): string {
  return toLocalDateString(new Date());
}

// ─── Page ─────────────────────────────────────────────────────────────────────

export default function CumplimientoPage() {
  const { state } = useAuth();

  const initialBounds = getMonthBounds();
  const [fechaDesde, setFechaDesde] = useState(initialBounds.fechaDesde);
  const [fechaHasta, setFechaHasta] = useState(initialBounds.fechaHasta);

  const [equipoDepartamentoId, setEquipoDepartamentoId] = useState(
    state.user?.departamentoId ?? '',
  );
  const [equipoFecha, setEquipoFecha] = useState(getTodayString());
  const [equipoPage, setEquipoPage] = useState(1);

  const miResumenQuery = useMiResumenJornada(fechaDesde, fechaHasta);

  const equipoQuery = useResumenEquipoJornada(
    { departamentoId: equipoDepartamentoId, fecha: equipoFecha, page: equipoPage, pageSize: 20 },
    Boolean(equipoDepartamentoId),
  );

  const departamentosQuery = useQuery({
    queryKey: ['admin', 'departamentos', 'activos'],
    queryFn: () => getDepartamentos(true),
  });

  const departamentos = departamentosQuery.data ?? [];

  return (
    <div className="space-y-6">
      <header>
        <h1 className="text-2xl font-semibold text-text-base">Cumplimiento de jornada</h1>
        <p className="mt-2 text-sm text-text-base/65">
          Revisá tu historial de asistencia y cumplimiento de horario por período.
        </p>
      </header>

      <OwnRangeSection
        resumen={miResumenQuery.data}
        isLoading={miResumenQuery.isLoading}
        isError={miResumenQuery.isError}
        fechaDesde={fechaDesde}
        fechaHasta={fechaHasta}
        onFechaDesdeChange={setFechaDesde}
        onFechaHastaChange={setFechaHasta}
      />

      <EquipoSection
        data={equipoQuery.data}
        isLoading={equipoQuery.isLoading}
        isError={equipoQuery.isError}
        departamentoId={equipoDepartamentoId}
        fecha={equipoFecha}
        page={equipoPage}
        departamentos={departamentos}
        onDepartamentoChange={(id) => {
          setEquipoDepartamentoId(id);
          setEquipoPage(1);
        }}
        onFechaChange={(v) => {
          setEquipoFecha(v);
          setEquipoPage(1);
        }}
        onPageChange={setEquipoPage}
      />
    </div>
  );
}
