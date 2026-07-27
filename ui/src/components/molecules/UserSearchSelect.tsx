import { useState, useRef, useEffect } from 'react';
import { useQuery } from '@tanstack/react-query';
import http from '../../lib/http';

interface UsuarioOption {
  id: string;
  nombreCompleto: string;
  email: string;
}

interface Props {
  value: string;
  onChange: (id: string, nombre: string) => void;
  placeholder?: string;
  disabled?: boolean;
}

async function fetchUsuarios(): Promise<UsuarioOption[]> {
  const { data } = await http.get<UsuarioOption[]>('/catalogos/usuarios');
  return data;
}

export default function UserSearchSelect({ value, onChange, placeholder = 'Buscar usuario...', disabled }: Props) {
  const [search, setSearch] = useState('');
  const [open, setOpen] = useState(false);
  const ref = useRef<HTMLDivElement>(null);

  const { data: usuarios = [], isLoading } = useQuery({
    queryKey: ['catalogos', 'usuarios'],
    queryFn: fetchUsuarios,
    staleTime: 5 * 60 * 1000,
  });

  const filtered = usuarios.filter(
    (u) =>
      u.nombreCompleto.toLowerCase().includes(search.toLowerCase()) ||
      u.email.toLowerCase().includes(search.toLowerCase()),
  );

  const selected = usuarios.find((u) => u.id === value);

  useEffect(() => {
    function handleClick(e: MouseEvent) {
      if (ref.current && !ref.current.contains(e.target as Node)) setOpen(false);
    }
    document.addEventListener('mousedown', handleClick);
    return () => document.removeEventListener('mousedown', handleClick);
  }, []);

  const handleSelect = (u: UsuarioOption) => {
    onChange(u.id, u.nombreCompleto);
    setSearch('');
    setOpen(false);
  };

  return (
    <div ref={ref} className="relative">
      <input
        type="text"
        disabled={disabled}
        placeholder={selected ? selected.nombreCompleto : placeholder}
        value={open ? search : (selected?.nombreCompleto ?? '')}
        onChange={(e) => { setSearch(e.target.value); setOpen(true); }}
        onFocus={() => setOpen(true)}
        className="block w-full rounded border border-border-base bg-surface px-3 py-2 text-sm text-text-base focus:outline-none focus:ring-2 focus:ring-primary-500 disabled:bg-surface-secondary disabled:text-text-base/45"
      />
      {open && (
        <ul className="absolute z-50 mt-1 max-h-48 w-full overflow-auto rounded border border-border-base bg-surface shadow-lg">
          {isLoading && (
            <li className="px-3 py-2 text-sm text-text-base/55">Cargando usuarios...</li>
          )}
          {!isLoading && filtered.length === 0 && (
            <li className="px-3 py-2 text-sm text-text-base/55">Sin resultados</li>
          )}
          {filtered.map((u) => (
            <li
              key={u.id}
              onMouseDown={() => handleSelect(u)}
              className="flex cursor-pointer flex-col px-3 py-2 text-sm hover:bg-surface-secondary"
            >
              <span className="font-medium">{u.nombreCompleto}</span>
              <span className="text-xs text-text-base/55">{u.email}</span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
