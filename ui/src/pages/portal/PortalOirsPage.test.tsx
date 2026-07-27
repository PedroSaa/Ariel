import { beforeEach, describe, expect, it, vi } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import PortalOirsPage from './PortalOirsPage';

vi.mock('../../hooks/usePortal', () => ({
  useCrearPortalOirs: vi.fn(),
}));

import { useCrearPortalOirs } from '../../hooks/usePortal';

const mutate = vi.fn();

function mockMutation(overrides: Record<string, unknown> = {}) {
  vi.mocked(useCrearPortalOirs).mockReturnValue({
    mutate,
    reset: vi.fn(),
    isPending: false,
    isSuccess: false,
    isError: false,
    data: undefined,
    error: null,
    ...overrides,
  } as never);
}

beforeEach(() => {
  vi.clearAllMocks();
  mockMutation();
});

describe('PortalOirsPage', () => {
  it('renders the public OIRS submission form', () => {
    render(<PortalOirsPage />);

    expect(screen.getByRole('heading', { name: 'Ingreso de solicitud ciudadana' })).toBeInTheDocument();
    expect(screen.getByLabelText(/Nombre/)).toBeInTheDocument();
    expect(screen.getByLabelText(/Materia/)).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Enviar solicitud' })).toBeInTheDocument();
  });

  it('blocks submission and shows validation errors when required fields are empty', async () => {
    const user = userEvent.setup();
    render(<PortalOirsPage />);

    await user.click(screen.getByRole('button', { name: 'Enviar solicitud' }));

    expect(await screen.findByText('El nombre es obligatorio.')).toBeInTheDocument();
    expect(screen.getByText('La materia es obligatoria.')).toBeInTheDocument();
    expect(mutate).not.toHaveBeenCalled();
  });

  it('submits the citizen request, dropping empty optional fields', async () => {
    const user = userEvent.setup();
    render(<PortalOirsPage />);

    await user.type(screen.getByLabelText(/Nombre/), 'Vecina Ejemplo');
    await user.type(screen.getByLabelText(/Materia/), 'Reclamo por luminaria');

    await user.click(screen.getByRole('button', { name: 'Enviar solicitud' }));

    await waitFor(() => expect(mutate).toHaveBeenCalledTimes(1));
    expect(mutate).toHaveBeenCalledWith({
      nombre: 'Vecina Ejemplo',
      materia: 'Reclamo por luminaria',
      email: undefined,
      telefono: undefined,
      descripcion: undefined,
    });
  });

  it('shows the tracking code on a successful submission', () => {
    mockMutation({
      isSuccess: true,
      data: { solicitudId: 'abc-123', codigoSeguimiento: '2026-0042' },
    });

    render(<PortalOirsPage />);

    expect(screen.getByText('2026-0042')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Ingresar otra solicitud' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Enviar solicitud' })).not.toBeInTheDocument();
  });
});
