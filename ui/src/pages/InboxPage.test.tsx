import React from 'react';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { fireEvent, render, screen, waitFor } from '@testing-library/react';
import { MemoryRouter, useLocation } from 'react-router-dom';
import InboxPage from './InboxPage';

vi.mock('../contexts/AuthContext', () => ({
  useAuth: vi.fn(),
}));

vi.mock('../hooks/useBandeja', () => ({
  useBandeja: vi.fn(),
}));

vi.mock('../components/templates/InboxTemplate', () => ({
  default: (props: any) => (
    <div>
      <div data-testid="inbox-state">{[
        props.subBandeja,
        props.filtros.pagina,
        props.filtros.tamanoPagina,
        props.filtros.busqueda ?? '',
        props.filtros.formato ?? '',
        props.filtros.numero ?? '',
        props.filtros.correlativo ?? '',
        props.filtros.materia ?? '',
        props.filtros.destinoInterno ?? '',
        props.filtros.fechaDesde ?? '',
        props.filtros.fechaHasta ?? '',
      ].join('|')}</div>
      <button type="button" onClick={() => props.onSubBandejaChange('principal')}>tab-principal</button>
      <button type="button" onClick={() => props.onFiltrosChange({ busqueda: 'nuevo oficio' })}>filter-busqueda</button>
      <button type="button" onClick={() => props.onPaginaChange(4)}>page-4</button>
      <button type="button" onClick={() => props.onTamanoPaginaChange(50)}>size-50</button>
      <button type="button" onClick={() => props.onFiltrosReset()}>reset-filtros</button>
    </div>
  ),
}));

import { useAuth } from '../contexts/AuthContext';
import { useBandeja } from '../hooks/useBandeja';

function LocationProbe() {
  const { search } = useLocation();
  return React.createElement('div', { 'data-testid': 'location' }, search);
}

beforeEach(() => {
  vi.clearAllMocks();
  vi.mocked(useAuth).mockReturnValue({ state: { user: { rol: 'Usuario' } } } as never);
  vi.mocked(useBandeja).mockReturnValue({
    data: undefined,
    isLoading: false,
    isError: false,
    error: null,
    selectedIds: [],
    isMutating: false,
    handleSelectRow: vi.fn(),
    handleSelectAll: vi.fn(),
    ejecutar: vi.fn(),
  } as never);
});

describe('InboxPage', () => {
  it('hydrates inbox state from the URL', () => {
    render(
      <MemoryRouter
        initialEntries={[
          '/inbox?subBandeja=email&pagina=3&tamanoPagina=50&busqueda=oficio&formato=REC&numero=DOC-123&correlativo=7&materia=Gesti%C3%B3n%20Documental&destinoInterno=mesa%20de%20entradas&fechaDesde=2026-04-15&fechaHasta=2026-05-15',
        ]}
      >
        <InboxPage />
        <LocationProbe />
      </MemoryRouter>,
    );

    expect(screen.getByTestId('inbox-state')).toHaveTextContent(
      'email|3|50|oficio|REC|DOC-123|7|Gestión Documental|mesa de entradas|2026-04-15|2026-05-15',
    );
  });

  it('falls back safely for malformed query params', async () => {
    render(
      <MemoryRouter
        initialEntries={[
          '/inbox?subBandeja=unknown&pagina=0&tamanoPagina=-10&formato=BAD&correlativo=abc&fechaDesde=2026-04-15&fechaHasta=2026-05-15',
        ]}
      >
        <InboxPage />
        <LocationProbe />
      </MemoryRouter>,
    );

    expect(screen.getByTestId('inbox-state')).toHaveTextContent('principal|1|25');
    expect(screen.getByTestId('inbox-state')).toHaveTextContent('2026-04-15|2026-05-15');

    await waitFor(() => {
      const params = new URLSearchParams(screen.getByTestId('location').textContent ?? '');
      expect(params.get('subBandeja')).toBe('principal');
      expect(params.get('pagina')).toBe('1');
      expect(params.get('tamanoPagina')).toBe('25');
      expect(params.get('fechaDesde')).toBe('2026-04-15');
      expect(params.get('fechaHasta')).toBe('2026-05-15');
      expect(params.get('formato')).toBeNull();
      expect(params.get('correlativo')).toBeNull();
    });
  });

  it('preserves existing params when changing tab and filters', async () => {
    render(
      <MemoryRouter
        initialEntries={[
          '/inbox?subBandeja=email&pagina=3&tamanoPagina=50&busqueda=oficio&formato=REC&numero=DOC-123&correlativo=7&materia=Gesti%C3%B3n%20Documental&destinoInterno=mesa%20de%20entradas&fechaDesde=2026-04-15&fechaHasta=2026-05-15',
        ]}
      >
        <InboxPage />
        <LocationProbe />
      </MemoryRouter>,
    );

    fireEvent.click(screen.getByRole('button', { name: 'tab-principal' }));

    await waitFor(() => {
      const params = new URLSearchParams(screen.getByTestId('location').textContent ?? '');
      expect(params.get('subBandeja')).toBe('principal');
      expect(params.get('pagina')).toBe('3');
      expect(params.get('tamanoPagina')).toBe('50');
      expect(params.get('busqueda')).toBe('oficio');
      expect(params.get('formato')).toBe('REC');
      expect(params.get('numero')).toBe('DOC-123');
      expect(params.get('correlativo')).toBe('7');
      expect(params.get('materia')).toBe('Gestión Documental');
      expect(params.get('destinoInterno')).toBe('mesa de entradas');
    });

    fireEvent.click(screen.getByRole('button', { name: 'filter-busqueda' }));

    await waitFor(() => {
      const params = new URLSearchParams(screen.getByTestId('location').textContent ?? '');
      expect(params.get('subBandeja')).toBe('principal');
      expect(params.get('busqueda')).toBe('nuevo oficio');
      expect(params.get('pagina')).toBe('1');
      expect(params.get('tamanoPagina')).toBe('50');
      expect(params.get('formato')).toBe('REC');
      expect(params.get('numero')).toBe('DOC-123');
      expect(params.get('correlativo')).toBe('7');
      expect(params.get('materia')).toBe('Gestión Documental');
      expect(params.get('destinoInterno')).toBe('mesa de entradas');
    });
  });
});
