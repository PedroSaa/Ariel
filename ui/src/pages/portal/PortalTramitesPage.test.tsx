import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen } from '@testing-library/react';
import PortalTramitesPage from './PortalTramitesPage';

vi.mock('../../hooks/usePortal', () => ({
  usePortalTramites: vi.fn(),
  usePortalTramite: vi.fn(),
}));

import { usePortalTramite, usePortalTramites } from '../../hooks/usePortal';

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(usePortalTramites).mockReturnValue({
    data: {
      items: [
        {
          id: 'consulta-estado-solicitud',
          titulo: 'Consulta de estado de solicitud',
          resumen: 'Revisa el estado público de una solicitud.',
          categoria: 'Seguimiento',
          descripcion: 'Consulta pública para trámites ingresados en el portal.',
          requisitos: ['Código de seguimiento'],
          publicado: true,
          enLinea: true,
          plazoDias: null,
          urlAtencion: '/portal/tramites/consulta-estado-solicitud',
        },
      ],
      totalCount: 1,
      page: 1,
      pageSize: 6,
      totalPages: 1,
    },
    isLoading: false,
    isError: false,
  } as never);

  vi.mocked(usePortalTramite).mockReturnValue({
    data: {
      id: 'consulta-estado-solicitud',
      titulo: 'Consulta de estado de solicitud',
      resumen: 'Revisa el estado público de una solicitud.',
      categoria: 'Seguimiento',
      descripcion: 'Consulta pública para trámites ingresados en el portal.',
      requisitos: ['Código de seguimiento'],
      publicado: true,
      enLinea: true,
      plazoDias: null,
      urlAtencion: '/portal/tramites/consulta-estado-solicitud',
    },
    isLoading: false,
    isError: false,
  } as never);
});

describe('PortalTramitesPage', () => {
  it('renders public tramites search without login', () => {
    render(<PortalTramitesPage />);

    expect(screen.getByRole('heading', { name: 'Consulta pública de trámites' })).toBeInTheDocument();
    expect(screen.getByPlaceholderText('Buscar por nombre, categoría o requisito')).toBeInTheDocument();
    expect(screen.getAllByText('Consulta de estado de solicitud')).toHaveLength(2);
  });

  it('submits a new anonymous search term', () => {
    render(<PortalTramitesPage />);

    fireEvent.change(screen.getByPlaceholderText('Buscar por nombre, categoría o requisito'), {
      target: { value: 'estado' },
    });
    fireEvent.submit(screen.getByRole('button', { name: 'Buscar' }).closest('form') as HTMLFormElement);

    expect(usePortalTramites).toHaveBeenCalled();
  });
});
