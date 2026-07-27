import { MemoryRouter } from 'react-router-dom';
import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import PortalAccesoPage from './PortalAccesoPage';

describe('PortalAccesoPage', () => {
  it('preserves the requested returnUrl in the ClaveÚnica entrypoint', () => {
    render(
      <MemoryRouter initialEntries={['/portal/acceso?returnUrl=/portal/tramites']}>
        <PortalAccesoPage />
      </MemoryRouter>,
    );

    expect(screen.getByRole('heading', { name: 'Entrada pública con ClaveÚnica' })).toBeInTheDocument();
    expect(screen.getByRole('link', { name: 'Ingresar con ClaveÚnica' }))
      .toHaveAttribute('href', '/api/auth/claveunica?returnUrl=%2Fportal%2Ftramites');
    expect(screen.getByText('/portal/tramites')).toBeInTheDocument();
  });
});
