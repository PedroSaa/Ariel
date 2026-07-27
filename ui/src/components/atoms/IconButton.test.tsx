import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import IconButton from './IconButton';

describe('IconButton', () => {
  describe('Rendering', () => {
    it('renders a button with the correct aria-label', () => {
      render(<IconButton name="edit" tooltip="Editar usuario" onClick={vi.fn()} />);

      const button = screen.getByRole('button', { name: /editar usuario/i });
      expect(button).toBeInTheDocument();
    });

    it('renders an SVG icon inside the button', () => {
      render(<IconButton name="edit" tooltip="Editar" onClick={vi.fn()} />);

      const button = screen.getByRole('button');
      const svg = button.querySelector('svg');
      expect(svg).toBeInTheDocument();
      expect(svg).toHaveAttribute('aria-hidden', 'true');
    });

    it('applies square sizing classes', () => {
      render(<IconButton name="edit" tooltip="Editar" onClick={vi.fn()} />);

      const button = screen.getByRole('button');
      expect(button.className).toContain('h-9');
      expect(button.className).toContain('w-9');
      expect(button.className).toContain('p-0');
    });

    it('renders with danger variant', () => {
      render(<IconButton name="trash" tooltip="Eliminar" variant="danger" onClick={vi.fn()} />);

      const button = screen.getByRole('button');
      expect(button).toHaveClass('bg-red-600');
    });

    it('renders with secondary variant', () => {
      render(<IconButton name="x" tooltip="Desactivar" variant="secondary" onClick={vi.fn()} />);

      const button = screen.getByRole('button');
      expect(button).toHaveClass('bg-white');
    });
  });

  describe('Click handling', () => {
    it('fires onClick when clicked', async () => {
      const user = userEvent.setup();
      const onClick = vi.fn();
      render(<IconButton name="edit" tooltip="Editar" onClick={onClick} />);

      await user.click(screen.getByRole('button'));
      expect(onClick).toHaveBeenCalledTimes(1);
    });

    it('does not fire onClick when disabled', async () => {
      const user = userEvent.setup();
      const onClick = vi.fn();
      render(<IconButton name="edit" tooltip="Editar" onClick={onClick} disabled />);

      const button = screen.getByRole('button');
      expect(button).toBeDisabled();

      await user.click(button);
      expect(onClick).not.toHaveBeenCalled();
    });
  });

  describe('Disabled state', () => {
    it('renders the button as disabled', () => {
      render(<IconButton name="trash" tooltip="Eliminar" onClick={vi.fn()} disabled />);

      const button = screen.getByRole('button');
      expect(button).toBeDisabled();
      expect(button.className).toContain('cursor-not-allowed');
    });

    it('shows tooltip when disabledTooltip is provided', async () => {
      const user = userEvent.setup();
      render(
        <IconButton
          name="trash"
          tooltip="Eliminar"
          disabledTooltip="No se puede eliminar un rol del sistema"
          onClick={vi.fn()}
          disabled
        />,
      );

      const button = screen.getByRole('button');
      expect(button).toBeDisabled();

      // Hover over the button wrapper to trigger tooltip
      const wrapper = button.parentElement;
      expect(wrapper).toBeInTheDocument();

      await user.hover(wrapper!);
      expect(await screen.findByRole('tooltip')).toHaveTextContent(
        'No se puede eliminar un rol del sistema',
      );
    });

    it('does NOT show tooltip when disabled without disabledTooltip', async () => {
      const user = userEvent.setup();
      render(<IconButton name="edit" tooltip="Editar" onClick={vi.fn()} disabled />);

      const button = screen.getByRole('button');

      await user.hover(button);
      // Tooltip should not appear within a short wait
      await expect(screen.queryByRole('tooltip')).not.toBeInTheDocument();
    });
  });

  describe('Custom icon size', () => {
    it('renders icon with default size 18', () => {
      render(<IconButton name="edit" tooltip="Editar" onClick={vi.fn()} />);

      const svg = screen.getByRole('button').querySelector('svg');
      expect(svg).toHaveAttribute('width', '18');
      expect(svg).toHaveAttribute('height', '18');
    });

    it('renders icon with custom size', () => {
      render(<IconButton name="eye" tooltip="Ver detalle" onClick={vi.fn()} iconSize={24} />);

      const svg = screen.getByRole('button').querySelector('svg');
      expect(svg).toHaveAttribute('width', '24');
      expect(svg).toHaveAttribute('height', '24');
    });
  });
});
