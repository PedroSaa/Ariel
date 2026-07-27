import { useMemo } from 'react';
import { canReviewTeamMarcajes, useMarcajesHistorial, useMarcajesHoy, useRegistrarMarcaje } from '../../hooks/useMarcajes';
import { useMiResumenJornada } from '../../hooks/useCumplimientoJornada';
import { useAuth } from '../../contexts/AuthContext';
import MarcajesView from './MarcajesView';
import { TIPO_MARCAJE } from '../../types/marcajes';

/** Returns a YYYY-MM-DD string using the LOCAL calendar date (not UTC). */
function getTodayString(): string {
  return new Date().toLocaleDateString('en-CA');
}

function getErrorMessage(error: unknown, fallback: string) {
  const candidate = error as {
    userMessage?: string;
    response?: { data?: { mensaje?: string; message?: string; title?: string } };
  };

  return (
    candidate?.userMessage ??
    candidate?.response?.data?.mensaje ??
    candidate?.response?.data?.message ??
    candidate?.response?.data?.title ??
    fallback
  );
}

export default function MarcajesPage() {
  const { state } = useAuth();
  const hoyQuery = useMarcajesHoy();
  const historialQuery = useMarcajesHistorial({ pageNumber: 1, pageSize: 10 });
  const registrarMutation = useRegistrarMarcaje();

  const today = getTodayString();
  const jornadaHoyQuery = useMiResumenJornada(today, today);

  const registerErrorMessage = registrarMutation.isError
    ? getErrorMessage(registrarMutation.error, 'No se pudo registrar el marcaje.')
    : null;

  const historyErrorMessage = historialQuery.isError
    ? getErrorMessage(historialQuery.error, 'No se pudo cargar el historial de marcajes.')
    : null;

  const lastResult = useMemo(
    () => registrarMutation.data ?? hoyQuery.data?.[hoyQuery.data.length - 1] ?? null,
    [hoyQuery.data, registrarMutation.data],
  );

  const resumenJornadaHoy = jornadaHoyQuery.data?.[0] ?? null;

  return (
    <MarcajesView
      history={historialQuery.data}
      historyErrorMessage={historyErrorMessage}
      isHistoryLoading={historialQuery.isLoading}
      isRegistering={registrarMutation.isPending}
      isTodayLoading={hoyQuery.isLoading}
      lastResult={lastResult}
      onRegistrarEntrada={() => registrarMutation.mutate({ tipo: TIPO_MARCAJE.Entrada })}
      onRegistrarSalida={() => registrarMutation.mutate({ tipo: TIPO_MARCAJE.Salida })}
      registerErrorMessage={registerErrorMessage}
      showTeamEntry={canReviewTeamMarcajes(state.user?.rol)}
      todayItems={hoyQuery.data}
      resumenJornadaHoy={resumenJornadaHoy}
    />
  );
}
