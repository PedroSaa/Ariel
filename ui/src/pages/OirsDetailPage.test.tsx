import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, fireEvent } from '@testing-library/react';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import OirsDetailPage from './OirsDetailPage';

vi.mock('../hooks/useOirs', () => ({
  useOirsDetail: vi.fn(),
  useOirsTrazabilidad: vi.fn(),
  useDerivarOirsInterno: vi.fn(),
  useResponderOirs: vi.fn(),
  useCerrarOirs: vi.fn(),
}));

import { useCerrarOirs, useDerivarOirsInterno, useOirsDetail, useOirsTrazabilidad, useResponderOirs } from '../hooks/useOirs';

beforeEach(() => {
  vi.clearAllMocks();

  vi.mocked(useOirsDetail).mockReturnValue({
    data: {
      id: 'oirs-1',
      codigoSeguimiento: 'OIRS-2026-0001',
      estado: 'EnGestion',
      solicitanteNombre: 'Vecina Demo',
      materia: 'Solicitud de información',
      descripcion: 'Necesita copia del expediente',
      unidadDestino: 'Transparencia',
      observacionDerivacion: 'Derivación interna',
      respuestaOficial: null,
      referenciaDocumentoRespuesta: null,
      creadoPor: 'user-1',
      creadoEn: '2026-05-14T12:00:00Z',
      actualizadoEn: '2026-05-14T13:00:00Z',
      derivadoPor: 'user-2',
      derivadoEn: '2026-05-14T12:30:00Z',
      respondidoPor: null,
      respondidoEn: null,
      cerradoPor: null,
      cerradoEn: null,
      respuestas: [],
      historial: [],
    },
    isLoading: false,
    isError: false,
    error: null,
  } as never);

  vi.mocked(useOirsTrazabilidad).mockReturnValue({
    data: [
      { id: 'h1', accion: 'Crear', estadoAnterior: null, estadoNuevo: 'Recibido', usuarioId: 'user-1', ocurridoEn: '2026-05-14T12:00:00Z', detalle: 'Ingreso' },
    ],
    isLoading: false,
    isError: false,
    error: null,
  } as never);

  vi.mocked(useDerivarOirsInterno).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(useResponderOirs).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
  vi.mocked(useCerrarOirs).mockReturnValue({ mutateAsync: vi.fn().mockResolvedValue({}), isPending: false } as never);
});

describe('OirsDetailPage', () => {
  it('opens the responder modal', () => {
    render(
      <MemoryRouter initialEntries={['/oirs/oirs-1']}>
        <Routes>
          <Route path="/oirs/:id" element={<OirsDetailPage />} />
        </Routes>
      </MemoryRouter>,
    );

    fireEvent.click(screen.getByRole('button', { name: 'Responder' }));

    expect(screen.getByText('Registrar respuesta')).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Respuesta oficial')).toBeInTheDocument();
  });
});
