import { useState } from 'react';
import { useAlertasPlazo, useDespacharDocumento } from '../hooks/useDespacho';
import { Button, Input, Spinner } from '../components/atoms';

export default function DespachoPage() {
  const { data: alertas, isLoading } = useAlertasPlazo();
  const { mutate: despachar, isPending, error: despachoError, reset } = useDespacharDocumento();
  const [documentoId, setDocumentoId] = useState('');
  const [observacion, setObservacion] = useState('');
  const [successMsg, setSuccessMsg] = useState('');

  const handleDespachar = () => {
    reset();
    setSuccessMsg('');
    despachar(
      { documentoId, observacion: observacion || undefined },
      {
        onSuccess: () => {
          setSuccessMsg('Documento despachado exitosamente.');
          setDocumentoId('');
          setObservacion('');
        },
      },
    );
  };

  return (
    <div className="space-y-8">
      <h1 className="text-xl font-bold text-gray-900">Despacho de Documentos</h1>

      {/* Formulario */}
      <section className="rounded border border-gray-200 bg-white p-6 space-y-4 max-w-lg">
        <h2 className="text-sm font-semibold text-gray-700">Despachar Documento</h2>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">
            ID del Documento <span className="text-red-500">*</span>
          </label>
          <Input value={documentoId} onChange={(e) => setDocumentoId(e.target.value)} placeholder="Ingrese el GUID del documento" />
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Observación</label>
          <Input value={observacion} onChange={(e) => setObservacion(e.target.value)} placeholder="Opcional" />
        </div>

        <Button onClick={handleDespachar} loading={isPending} disabled={!documentoId.trim()}>
          Despachar
        </Button>

        {successMsg && <p className="text-sm text-green-600">{successMsg}</p>}
        {despachoError && (
          <p className="text-sm text-red-600">
            {(despachoError as any)?.response?.data?.mensaje ?? 'Error al despachar.'}
          </p>
        )}
      </section>

      {/* Alertas de plazo */}
      <section className="rounded border border-gray-200 bg-white p-6 space-y-4">
        <h2 className="text-sm font-semibold text-gray-700">Alertas de Plazo</h2>

        {isLoading ? (
          <Spinner />
        ) : !alertas?.length ? (
          <p className="text-sm text-gray-500">No hay alertas de plazo pendientes.</p>
        ) : (
          <div className="space-y-2">
            {alertas.map((a) => (
              <div
                key={a.documentoId}
                className={[
                  'flex items-center justify-between rounded border px-4 py-3 text-sm',
                  a.diasRestantes <= 0
                    ? 'border-red-200 bg-red-50 text-red-800'
                    : a.diasRestantes <= 3
                      ? 'border-yellow-200 bg-yellow-50 text-yellow-800'
                      : 'border-gray-200 bg-gray-50 text-gray-700',
                ].join(' ')}
              >
                <span>
                  <strong>{a.documentoFolio}</strong> — vence{' '}
                  {new Date(a.vencimiento).toLocaleDateString('es-CL')}
                </span>
                <span className="font-semibold">
                  {a.diasRestantes <= 0
                    ? 'VENCIDO'
                    : `${a.diasRestantes} día${a.diasRestantes !== 1 ? 's' : ''}`}
                </span>
              </div>
            ))}
          </div>
        )}
      </section>
    </div>
  );
}
