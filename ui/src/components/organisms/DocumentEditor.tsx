import React, { useMemo, type ComponentType, lazy, Suspense, useState } from 'react';
import Spinner from '../atoms/Spinner';
import type { DocumentoOnlineConfig } from '../../types/documento-online';

// ─── Props ───────────────────────────────────────────────────────────────────

interface DocumentEditorProps {
  config: DocumentoOnlineConfig | undefined;
  onSave?: () => void;
}

// ─── OnlyOffice Placeholder ──────────────────────────────────────────────────
// Fallback rendered when @onlyoffice/document-editor-react is not installed.
// The real component is a lazy import that will throw if the package is missing.

function OnlyOfficePlaceholder({ config }: { config?: DocumentoOnlineConfig }) {
  const title = config?.document?.title ?? 'Documento Online';
  return (
    <div className="rounded-lg border border-dashed border-primary-200 bg-primary-50 p-8 text-center">
      <div className="text-4xl mb-4">📄</div>
      <h3 className="mb-2 text-lg font-semibold text-primary-700">
        OnlyOffice Document Server Required
      </h3>
      <p className="mx-auto mb-4 max-w-lg text-sm text-primary-700">
        El editor de documentos no está disponible porque el paquete{' '}
        <code className="rounded bg-surface-secondary px-1.5 py-0.5 text-xs font-mono text-text-base">
          @onlyoffice/document-editor-react
        </code>{' '}
        no se encuentra instalado.
      </p>
      <div className="mx-auto mb-4 max-w-lg rounded border border-border-base bg-surface p-4 text-left text-sm text-text-base/70">
        <p className="font-medium mb-2">Pasos para habilitar:</p>
        <ol className="list-decimal list-inside space-y-1 text-xs">
          <li>
            Instalar el paquete:{' '}
            <code className="rounded bg-surface-secondary px-1 text-xs text-text-base">
              npm install @onlyoffice/document-editor-react
            </code>
          </li>
          <li>
            Configurar <code className="rounded bg-surface-secondary px-1 text-xs text-text-base">DocumentServerUrl</code>{' '}
            en <code className="rounded bg-surface-secondary px-1 text-xs text-text-base">appsettings.json</code>
          </li>
          <li>Asegurar que el Document Server Docker esté corriendo</li>
        </ol>
      </div>
      {config && (
        <div className="text-xs text-primary-700">
          Documento: <span className="font-medium">{title}</span>
          {' · '}
          Modo: <span className="font-medium">{config.editorConfig.mode}</span>
        </div>
      )}
    </div>
  );
}

// ─── Lazy DocumentEditor ─────────────────────────────────────────────────────
// Attempt to load the real OnlyOffice component. If the package is not installed,
// the dynamic import will throw, and the error boundary/placeholder handles it.

function loadOnlyOffice(): Promise<{
  default: ComponentType<{
    id: string;
    documentServerUrl: string;
    config: Record<string, unknown>;
    onDocumentStateChange?: () => void;
  }>;
}> {
  return import('@onlyoffice/document-editor-react');
}

const OnlyOfficeDocumentEditor = lazy(loadOnlyOffice);

// ─── Editor Wrapper ──────────────────────────────────────────────────────────

export default function DocumentEditor({ config, onSave }: DocumentEditorProps) {
  const [loadError, setLoadError] = useState(false);

  const editorConfig = useMemo(() => {
    if (!config) return null;
    // Convert type to a plain object for the OnlyOffice component
    return {
      ...config,
    } as Record<string, unknown>;
  }, [config]);

  // Loading state — config not yet fetched
  if (config === undefined) {
    return (
      <div className="flex justify-center py-12">
        <Spinner size="lg" />
        <span className="ml-3 text-sm text-text-base/55">Cargando configuración del editor...</span>
      </div>
    );
  }

  // Error state — config failed to load
  if (config === null) {
    return (
      <div className="rounded border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base">
        No se pudo cargar la configuración del editor de documentos.
      </div>
    );
  }

  // Fallback state — OnlyOffice package not available or failed to load
  if (loadError) {
    return <OnlyOfficePlaceholder config={config} />;
  }

  return (
    <div className="w-full" style={{ height: 'calc(100vh - 280px)', minHeight: '500px' }}>
      <ErrorCatcher onError={() => setLoadError(true)}>
        <Suspense
          fallback={
            <div className="flex justify-center py-12">
              <Spinner size="lg" />
              <span className="ml-3 text-sm text-text-base/55">Inicializando editor...</span>
            </div>
          }
        >
          <OnlyOfficeDocumentEditor
            id="onlyoffice-editor"
            documentServerUrl={config.document?.url ? new URL(config.document.url).origin : ''}
            config={editorConfig!}
            onDocumentStateChange={onSave}
          />
        </Suspense>
      </ErrorCatcher>
    </div>
  );
}

// ─── Error Catcher ───────────────────────────────────────────────────────────
// Catches errors thrown during lazy load / render — primarily the "module not found"
// error when @onlyoffice/document-editor-react is not installed.

class ErrorCatcher extends React.Component<{
  children: React.ReactNode;
  onError: () => void;
}> {
  state = { hasError: false };

  static getDerivedStateFromError() {
    return { hasError: true };
  }

  componentDidCatch() {
    this.props.onError();
  }

  render() {
    if (this.state.hasError) {
      return null;
    }
    return this.props.children;
  }
}

