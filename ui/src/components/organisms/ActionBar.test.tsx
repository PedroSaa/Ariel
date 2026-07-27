import { describe, expect, it, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import ActionBar from './ActionBar';

describe('ActionBar', () => {
  it('shows only actions allowed by permissions', () => {
    render(
      <ActionBar
        selectedIds={['a', 'b']}
        onAction={vi.fn()}
        permissions={['bandeja.ver', 'bandeja.recibir', 'bandeja.derivar']}
      />,
    );

    expect(screen.getByText('2 seleccionados')).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Recibir' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Derivar' })).toBeInTheDocument();
    expect(screen.getByRole('button', { name: 'Destacar' })).toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Reenviar' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Devolver' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Archivar' })).not.toBeInTheDocument();
    expect(screen.queryByRole('button', { name: 'Anular' })).not.toBeInTheDocument();
  });

  it('keeps Anular hidden for non-admin users', () => {
    render(
      <ActionBar
        selectedIds={['a']}
        onAction={vi.fn()}
        permissions={['bandeja.ver', 'bandeja.anular']}
        userRole="Usuario"
      />,
    );

    expect(screen.queryByRole('button', { name: 'Anular' })).not.toBeInTheDocument();
  });
});
