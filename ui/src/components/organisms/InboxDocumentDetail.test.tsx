import React from 'react';
import { describe, expect, it, vi, afterEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { AuthProvider } from '../../contexts/AuthContext';
import InboxDocumentDetail from './InboxDocumentDetail';
import type { BandejaItem } from '../../types/bandeja';
import { setupAuthInStorage, clearAuthFromStorage, mockUser } from '@/test/utils';

vi.mock('../../lib/api/bandeja', () => ({
  getDocumentoDetalle: vi.fn(),
}));

import { getDocumentoDetalle as mockGetDocumentoDetalle } from '../../lib/api/bandeja';

const row: BandejaItem = {
  id: 'doc-1',
  correlativo: 123,
  numero: 'REC-2026-0001',
  fecha: '2026-05-16',
  formato: 'REC',
  remitente: 'Ministerio de Salud',
  destinatario: 'Oficina de Partes',
  estado: 'Pendiente',
  prioridad: 'Alta',
  materia: 'Oficio de prueba para bandeja',
  destacado: true,
  indicadores: {
    tieneTareas: true,
    tieneImagen: false,
    tieneAdjuntos: true,
    tieneReferencias: false,
    tieneObservaciones: false,
    tieneFirma: true,
  },
};

const detalle = {
  id: 'doc-1',
  correlativo: 123,
  numero: 'REC-2026-0001',
  fechaDocumento: '2026-05-16T10:00:00Z',
  formato: 'REC' as const,
  remitente: 'Ministerio de Salud',
  materia: 'Oficio de prueba para bandeja',
  prioridad: 'Alta',
  estado: 'Pendiente' as const,
  destacado: true,
  esExterno: true,
  creadoEn: '2026-05-16T10:00:00Z',
  actualizadoEn: '2026-05-16T10:15:00Z',
  nombreCreador: 'Ana Pérez',
  nombreDestinatario: 'Oficina de Partes',
  nombreDepartamentoDestino: 'Mesa de Entradas',
  tieneDocumentoOnline: false,
  adjuntos: [{ id: 'adj-1', nombreArchivo: 'archivo.pdf', tamano: 1024, creadoEn: '2026-05-16T10:02:00Z', url: '#' }],
  tareas: [{
    id: 't-1',
    descripcion: 'Revisar',
    asignadoAId: mockUser.id,
    asignadoANombre: mockUser.nombre,
    mandanteId: mockUser.id,
    mandanteNombre: mockUser.nombre,
    observacion: 'OK',
    respuesta: null,
    fechaRespuesta: null,
    fechaCumplimiento: null,
    completada: false,
    creadoEn: '2026-05-16T10:05:00Z',
    respuestas: [],
  }],
  historial: [{ id: 'm-1', fechaMovimiento: '2026-05-16T10:10:00Z', accion: 'Recibido', nombreUsuario: 'Ana Pérez' }],
  observaciones: [],
  referencias: [],
};

function renderDetail() {
  const queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } });
  setupAuthInStorage(mockUser);
  return render(
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <InboxDocumentDetail row={row} userRole="Usuario" onAction={vi.fn()} />
      </AuthProvider>
    </QueryClientProvider>,
  );
}

afterEach(() => clearAuthFromStorage());

describe('InboxDocumentDetail', () => {
  it('shows the document header, actions and tabs', async () => {
    vi.mocked(mockGetDocumentoDetalle).mockResolvedValueOnce(detalle as never);

    renderDetail();

    expect(await screen.findByText('Correlativo 123')).toBeInTheDocument();
    expect(screen.getByRole('heading', { name: 'Oficio de prueba para bandeja' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Recibir' })).toBeInTheDocument();
    expect(screen.getByRole('tab', { name: 'Info' })).toBeInTheDocument();
    expect(screen.getByRole('tab', { name: /Adjuntos/ })).toBeInTheDocument();
    expect(screen.getByText('Ministerio de Salud')).toBeInTheDocument();
    expect(screen.getAllByText('Mesa de Entradas').length).toBeGreaterThan(0);
  });
});
