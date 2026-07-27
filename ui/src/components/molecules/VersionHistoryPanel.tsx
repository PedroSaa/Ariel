import { useState } from 'react';
import {
  useDocumentoOnlineVersions,
  useRestoreVersion,
} from '../../hooks/useDocumentoOnline';
import Spinner from '../atoms/Spinner';
import Button from '../atoms/Button';

// ─── Props ───────────────────────────────────────────────────────────────────

interface VersionHistoryPanelProps {
  documentoId: string;
}

// ─── Helpers ─────────────────────────────────────────────────────────────────

function formatBytes(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleString('es-CL', {
    dateStyle: 'short',
    timeStyle: 'short',
  });
}

// ─── Empty State ─────────────────────────────────────────────────────────────

function EmptyState() {
  return (
    <div className="text-center py-8">
      <p className="text-sm text-text-base/45">Sin versiones registradas.</p>
      <p className="text-xs text-text-base/45 mt-1">
        Las versiones se crean automáticamente al editar el documento.
      </p>
    </div>
  );
}

// ─── Error State ─────────────────────────────────────────────────────────────

function ErrorState({ message }: { message?: string }) {
  return (
    <div className="rounded border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base">
      {message ?? 'Error al cargar las versiones del documento.'}
    </div>
  );
}

// ─── Confirm Dialog ──────────────────────────────────────────────────────────

function ConfirmRestoreDialog({
  version,
  onConfirm,
  onCancel,
  isLoading,
}: {
  version: number;
  onConfirm: () => void;
  onCancel: () => void;
  isLoading: boolean;
}) {
  return (
    <div className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4">
      <div className="w-full max-w-sm max-h-[calc(100vh-2rem)] overflow-y-auto rounded-lg border border-border-base bg-surface p-6 shadow-xl">
        <h3 className="text-lg font-semibold text-text-base mb-2">
          Confirmar restauración
        </h3>
        <p className="text-sm text-text-base/65 mb-4">
          ¿Restaurar el documento a la versión <strong>v{version}</strong>?
          El documento volverá al estado <strong>Borrador</strong> y se creará una
          nueva versión con la restauración.
        </p>
        <div className="flex justify-end gap-2">
          <Button variant="secondary" size="sm" onClick={onCancel} disabled={isLoading}>
            Cancelar
          </Button>
          <Button variant="danger" size="sm" onClick={onConfirm} loading={isLoading}>
            Restaurar v{version}
          </Button>
        </div>
      </div>
    </div>
  );
}

// ─── Main Component ──────────────────────────────────────────────────────────

export default function VersionHistoryPanel({
  documentoId,
}: VersionHistoryPanelProps) {
  const [restoreTarget, setRestoreTarget] = useState<number | null>(null);

  const {
    data: versions,
    isLoading,
    isError,
    error,
  } = useDocumentoOnlineVersions(documentoId);

  const restoreMutation = useRestoreVersion();

  const handleRestoreConfirm = () => {
    if (restoreTarget === null) return;
    restoreMutation.mutate(
      { documentoId, version: restoreTarget },
      {
        onSuccess: () => setRestoreTarget(null),
        onError: () => setRestoreTarget(null),
      },
    );
  };

  // ─── Loading State ─────────────────────────────────────────────────────

  if (isLoading) {
    return (
      <div className="flex justify-center py-8">
        <Spinner size="md" />
        <span className="ml-2 text-sm text-text-base/55">Cargando versiones...</span>
      </div>
    );
  }

  // ─── Error State ───────────────────────────────────────────────────────

  if (isError) {
    const message =
      error && typeof error === 'object' && 'userMessage' in error
        ? (error as { userMessage?: string }).userMessage
        : undefined;
    return <ErrorState message={message} />;
  }

  // ─── Empty State ───────────────────────────────────────────────────────

  if (!versions || versions.length === 0) {
    return <EmptyState />;
  }

  // ─── Version List ──────────────────────────────────────────────────────

  return (
    <div className="space-y-1">
      <p className="text-xs text-text-base/55 mb-3">
        {versions.length} versi{versions.length === 1 ? 'ón' : 'ones'} · Versión actual:{' '}
        <strong>v{versions[0].versionNumero}</strong>
      </p>

      <div className="overflow-x-auto rounded-lg border border-border-base bg-surface">
        <table className="min-w-full text-sm">
          <thead className="bg-surface-secondary border-b border-border-base">
            <tr>
              <th className="px-4 py-2 text-left text-xs font-medium text-text-base/55">
                Versión
              </th>
              <th className="px-4 py-2 text-left text-xs font-medium text-text-base/55">
                Fecha
              </th>
              <th className="px-4 py-2 text-left text-xs font-medium text-text-base/55">
                Usuario
              </th>
              <th className="px-4 py-2 text-right text-xs font-medium text-text-base/55">
                Tamaño
              </th>
              <th className="px-4 py-2 text-right text-xs font-medium text-text-base/55">
                Acción
              </th>
            </tr>
          </thead>
          <tbody className="divide-y divide-border-base">
            {versions.map((v) => (
              <tr key={v.id} className="hover:bg-surface-secondary">
                <td className="px-4 py-2.5">
                  <span className="inline-flex items-center rounded-full bg-primary-50 px-2 py-0.5 text-xs font-medium text-primary-700">
                    v{v.versionNumero}
                  </span>
                </td>
                <td className="px-4 py-2.5 text-xs text-text-base/65">
                  {formatDate(v.fechaCreacion)}
                </td>
                <td className="px-4 py-2.5 text-xs text-text-base/65">
                  {v.nombreCreador ?? 'Sistema'}
                </td>
                <td className="px-4 py-2.5 text-xs text-text-base/55 text-right font-mono">
                  {formatBytes(v.tamanoBytes)}
                </td>
                <td className="px-4 py-2.5 text-right">
                  <Button
                    variant="ghost"
                    size="sm"
                    disabled={restoreMutation.isPending}
                    onClick={() => setRestoreTarget(v.versionNumero)}
                  >
                    Restaurar
                  </Button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* Success / error feedback */}
      {restoreMutation.isSuccess && (
        <div className="mt-3 rounded border border-primary-200 bg-primary-50 px-3 py-2 text-xs text-primary-700">
          Versión restaurada correctamente.
        </div>
      )}
      {restoreMutation.isError && (
        <div className="mt-3 rounded border border-border-base bg-surface-secondary px-3 py-2 text-xs text-text-base">
          {restoreMutation.error &&
          typeof restoreMutation.error === 'object' &&
          'userMessage' in restoreMutation.error
            ? (restoreMutation.error as { userMessage?: string }).userMessage
            : 'Error al restaurar la versión.'}
        </div>
      )}

      {/* Confirmation dialog */}
      {restoreTarget !== null && (
        <ConfirmRestoreDialog
          version={restoreTarget}
          onConfirm={handleRestoreConfirm}
          onCancel={() => setRestoreTarget(null)}
          isLoading={restoreMutation.isPending}
        />
      )}
    </div>
  );
}
