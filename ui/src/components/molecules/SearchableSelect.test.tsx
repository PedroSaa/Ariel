import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import SearchableSelect from './SearchableSelect';

interface TestOption {
  id: string;
  name: string;
}

const defaultOptions: TestOption[] = [
  { id: '1', name: 'Administrador' },
  { id: '2', name: 'Operador' },
  { id: '3', name: 'Supervisor' },
  { id: '4', name: 'Jefatura' },
  { id: '5', name: 'Firmante' },
  { id: '6', name: 'Receptor' },
  { id: '7', name: 'MinistroDeFe' },
  { id: '8', name: 'RRHH' },
  { id: '9', name: 'Usuario' },
  { id: '10', name: 'Finanzas' },
];

function renderSelect(props?: Partial<{
  value: string;
  onChange: (value: string) => void;
  options: TestOption[];
  placeholder: string;
  disabled: boolean;
  noOptionsText: string;
  allLabel: string;
}>) {
  const onChange = props?.onChange ?? vi.fn();
  return {
    onChange,
    ...render(
      <SearchableSelect
        options={props?.options ?? defaultOptions}
        value={props?.value ?? ''}
        onChange={onChange}
        getOptionLabel={(o: TestOption) => o.name}
        getOptionValue={(o: TestOption) => o.id}
        placeholder={props?.placeholder}
        disabled={props?.disabled}
        noOptionsText={props?.noOptionsText}
        allLabel={props?.allLabel}
      />,
    ),
  };
}

describe('SearchableSelect', () => {
  describe('Rendering', () => {
    it('renders the input with placeholder when no value is selected', () => {
      renderSelect({ placeholder: 'Seleccionar rol' });

      const input = screen.getByRole('combobox');
      expect(input).toBeInTheDocument();
      expect(input).toHaveAttribute('placeholder', 'Seleccionar rol');
    });

    it('displays selected value label when value matches an option', () => {
      renderSelect({ value: '3' });

      const input = screen.getByRole('combobox');
      expect(input).toHaveValue('Supervisor');
    });

    it('shows empty input when value does not match any option', () => {
      renderSelect({ value: 'nonexistent' });

      const input = screen.getByRole('combobox');
      expect(input).toHaveValue('');
    });
  });

  describe('Dropdown open/close', () => {
    it('opens dropdown on focus', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      expect(screen.getByRole('listbox')).toBeInTheDocument();
      expect(screen.getByRole('combobox')).toHaveAttribute('aria-expanded', 'true');
    });

    it('closes dropdown on Escape', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);
      expect(screen.getByRole('listbox')).toBeInTheDocument();

      await user.keyboard('{Escape}');
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
      expect(screen.getByRole('combobox')).toHaveAttribute('aria-expanded', 'false');
    });

    it('closes dropdown on click outside', async () => {
      const user = userEvent.setup();
      render(
        <div>
          <span data-testid="outside">Outside</span>
          <SearchableSelect
            options={defaultOptions}
            value=""
            onChange={vi.fn()}
            getOptionLabel={(o: TestOption) => o.name}
            getOptionValue={(o: TestOption) => o.id}
          />
        </div>,
      );

      const input = screen.getByRole('combobox');
      await user.click(input);
      expect(screen.getByRole('listbox')).toBeInTheDocument();

      await user.click(screen.getByTestId('outside'));
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    });

    it('renders all options when dropdown opens', async () => {
      const user = userEvent.setup();
      renderSelect();

      await user.click(screen.getByRole('combobox'));

      const options = screen.getAllByRole('option');
      expect(options).toHaveLength(10);
      expect(options[0]).toHaveTextContent('Administrador');
      expect(options[9]).toHaveTextContent('Finanzas');
    });
  });

  describe('Filtering', () => {
    it('filters options based on typed input', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);
      await user.type(input, 'ope');

      const options = screen.getAllByRole('option');
      expect(options).toHaveLength(1);
      expect(options[0]).toHaveTextContent('Operador');
    });

    it('shows no options text when filter has no matches', async () => {
      const user = userEvent.setup();
      renderSelect({ noOptionsText: 'Sin resultados' });

      const input = screen.getByRole('combobox');
      await user.click(input);
      await user.type(input, 'zzzzz');

      expect(screen.getByText('Sin resultados')).toBeInTheDocument();
      expect(screen.queryByRole('option')).not.toBeInTheDocument();
    });

    it('clearing input restores full option list', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);
      await user.type(input, 'ope');
      expect(screen.getAllByRole('option')).toHaveLength(1);

      await user.clear(input);
      const options = screen.getAllByRole('option');
      expect(options).toHaveLength(10);
    });
  });

  describe('Keyboard navigation', () => {
    it('highlights next option on ArrowDown', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      await user.keyboard('{ArrowDown}');
      const firstOption = screen.getAllByRole('option')[0];
      expect(firstOption).toHaveAttribute('aria-selected', 'true');

      await user.keyboard('{ArrowDown}');
      const secondOption = screen.getAllByRole('option')[1];
      expect(secondOption).toHaveAttribute('aria-selected', 'true');
    });

    it('highlights previous option on ArrowUp', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      // Move down twice then up once
      await user.keyboard('{ArrowDown}');
      await user.keyboard('{ArrowDown}');
      await user.keyboard('{ArrowDown}');
      const thirdOption = screen.getAllByRole('option')[2];
      expect(thirdOption).toHaveAttribute('aria-selected', 'true');

      await user.keyboard('{ArrowUp}');
      const secondOption = screen.getAllByRole('option')[1];
      expect(secondOption).toHaveAttribute('aria-selected', 'true');
    });

    it('wraps highlight from last to first on ArrowDown', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      // Go to last option (index 9)
      for (let i = 0; i < 10; i++) {
        await user.keyboard('{ArrowDown}');
      }
      const lastOption = screen.getAllByRole('option')[9];
      expect(lastOption).toHaveAttribute('aria-selected', 'true');

      // ArrowDown again should wrap to first
      await user.keyboard('{ArrowDown}');
      const firstOption = screen.getAllByRole('option')[0];
      expect(firstOption).toHaveAttribute('aria-selected', 'true');
    });

    it('wraps highlight from first to last on ArrowUp', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      // ArrowUp from start should go to last option
      await user.keyboard('{ArrowUp}');
      const lastOption = screen.getAllByRole('option')[9];
      expect(lastOption).toHaveAttribute('aria-selected', 'true');
    });

    it('selects highlighted option on Enter', async () => {
      const user = userEvent.setup();
      const { onChange } = renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      // Navigate to option at index 2 (Supervisor, id 3)
      await user.keyboard('{ArrowDown}');
      await user.keyboard('{ArrowDown}');
      await user.keyboard('{ArrowDown}');
      await user.keyboard('{Enter}');

      expect(onChange).toHaveBeenCalledWith('3');
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    });

    it('closes dropdown on Tab', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);
      expect(screen.getByRole('listbox')).toBeInTheDocument();

      await user.keyboard('{Tab}');
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    });
  });

  describe('Selection via click', () => {
    it('selects option on click and calls onChange', async () => {
      const user = userEvent.setup();
      const { onChange } = renderSelect();

      const input = screen.getByRole('combobox');
      await user.click(input);

      await user.click(screen.getByText('Jefatura'));
      expect(onChange).toHaveBeenCalledWith('4');
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    });
  });

  describe('Disabled state', () => {
    it('does not open dropdown when disabled', async () => {
      const user = userEvent.setup();
      renderSelect({ disabled: true });

      const input = screen.getByRole('combobox');
      expect(input).toBeDisabled();

      await user.click(input);
      expect(screen.queryByRole('listbox')).not.toBeInTheDocument();
    });
  });

  describe('AllLabel (filter selects)', () => {
    it('shows allLabel as the first option', async () => {
      const user = userEvent.setup();
      renderSelect({ allLabel: 'Todos los roles' });

      await user.click(screen.getByRole('combobox'));

      const options = screen.getAllByRole('option');
      expect(options[0]).toHaveTextContent('Todos los roles');
      expect(options).toHaveLength(11); // 10 options + allLabel
    });

    it('selecting allLabel calls onChange with empty string', async () => {
      const user = userEvent.setup();
      const { onChange } = renderSelect({ allLabel: 'Todos' });

      await user.click(screen.getByRole('combobox'));
      await user.click(screen.getByText('Todos'));

      expect(onChange).toHaveBeenCalledWith('');
    });
  });

  describe('ARIA attributes', () => {
    it('sets combobox role with correct attributes', async () => {
      const user = userEvent.setup();
      renderSelect();

      const input = screen.getByRole('combobox');
      expect(input).toHaveAttribute('aria-autocomplete', 'list');
      expect(input).toHaveAttribute('aria-expanded', 'false');

      await user.click(input);
      expect(input).toHaveAttribute('aria-expanded', 'true');
    });

    it('sets aria-activedescendant on highlighted option', async () => {
      const user = userEvent.setup();
      renderSelect();

      await user.click(screen.getByRole('combobox'));
      await user.keyboard('{ArrowDown}');

      const firstOption = screen.getAllByRole('option')[0];
      const combobox = screen.getByRole('combobox');
      expect(combobox).toHaveAttribute('aria-activedescendant', firstOption.id);
    });

    it('renders listbox with option roles', async () => {
      const user = userEvent.setup();
      renderSelect();

      await user.click(screen.getByRole('combobox'));

      expect(screen.getByRole('listbox')).toBeInTheDocument();
      const options = screen.getAllByRole('option');
      expect(options.length).toBeGreaterThan(0);
      options.forEach((opt) => {
        expect(opt).toHaveAttribute('role', 'option');
      });
    });
  });

  describe('Empty options', () => {
    it('shows noOptionsText when options array is empty', async () => {
      const user = userEvent.setup();
      render(
        <SearchableSelect
          options={[]}
          value=""
          onChange={vi.fn()}
          getOptionLabel={(o: TestOption) => o.name}
          getOptionValue={(o: TestOption) => o.id}
          noOptionsText="No hay opciones disponibles"
        />,
      );

      await user.click(screen.getByRole('combobox'));

      expect(screen.getByText('No hay opciones disponibles')).toBeInTheDocument();
      expect(screen.queryByRole('option')).not.toBeInTheDocument();
    });
  });
});
