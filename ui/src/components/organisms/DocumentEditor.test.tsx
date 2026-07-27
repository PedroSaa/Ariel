import { describe, it, expect, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import DocumentEditor from './DocumentEditor';
import type { DocumentoOnlineConfig } from '../../types/documento-online';

function createTestQueryClient() {
  return new QueryClient({
    defaultOptions: {
      queries: { retry: false },
      mutations: { retry: false },
    },
  });
}

function renderWithProviders(ui: React.ReactElement) {
  const queryClient = createTestQueryClient();
  return render(
    <QueryClientProvider client={queryClient}>{ui}</QueryClientProvider>,
  );
}

const mockConfig: DocumentoOnlineConfig = {
  document: {
    key: 'doc-online-1_3',
    title: 'OFI-2024-0001.docx',
    url: 'https://onlyoffice.example.com/cache/files/doc-1/output.docx',
    fileType: 'docx',
  },
  editorConfig: {
    callbackUrl: 'https://api.example.com/api/documentos/doc-1/online/callback',
    lang: 'es-CL',
    mode: 'edit',
    user: {
      id: 'user-1',
      name: 'Juan Pérez',
    },
  },
  documentType: 'word',
  type: 'desktop',
};

describe('DocumentEditor', () => {
  it('renders loading state when config is undefined', () => {
    renderWithProviders(<DocumentEditor config={undefined} />);
    expect(screen.getByText(/Cargando configuración del editor/i)).toBeInTheDocument();
  });

  it('renders error state when config is null', () => {
    // TypeScript workaround: cast null to undefined to test error path
    renderWithProviders(<DocumentEditor config={null as unknown as undefined} />);
    expect(screen.getByText(/No se pudo cargar la configuración/i)).toBeInTheDocument();
  });

  it('renders fallback/placeholder for OnlyOffice Document Server', async () => {
    // Since @onlyoffice/document-editor-react is not installed, the lazy load will throw
    // and the ErrorCatcher will show the placeholder
    renderWithProviders(<DocumentEditor config={mockConfig} />);

    // Wait for the lazy load to fail and fallback to render
    await waitFor(
      () => {
        expect(
          screen.getByText(/OnlyOffice Document Server Required/i),
        ).toBeInTheDocument();
      },
      { timeout: 3000 },
    );
  });

  it('shows installation instructions in fallback', async () => {
    renderWithProviders(<DocumentEditor config={mockConfig} />);

    await waitFor(
      () => {
        expect(
          screen.getByText(/Pasos para habilitar/i),
        ).toBeInTheDocument();
      },
      { timeout: 3000 },
    );

    expect(
      screen.getByText(/npm install @onlyoffice\/document-editor-react/i),
    ).toBeInTheDocument();
  });

  it('displays document title and mode in fallback config info', async () => {
    renderWithProviders(<DocumentEditor config={mockConfig} />);

    await waitFor(
      () => {
        expect(screen.getByText(/OFI-2024-0001\.docx/)).toBeInTheDocument();
      },
      { timeout: 3000 },
    );

    expect(screen.getByText('edit')).toBeInTheDocument();
  });
});
