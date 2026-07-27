import { useEffect, useState } from 'react';
import { NavLink, useLocation } from 'react-router-dom';

interface SidebarItem {
  to: string;
  label: string;
}

interface SidebarGroup {
  label: string;
  items: SidebarItem[];
}

type SidebarEntry = SidebarItem | SidebarGroup;

interface SidebarProps {
  items: SidebarEntry[];
  userName?: string;
  userRol?: string;
  open?: boolean;
  onClose?: () => void;
}

export default function Sidebar({ items, userName, userRol, open = false, onClose }: SidebarProps) {
  const location = useLocation();
  const [mantenedoresOpen, setMantenedoresOpen] = useState(() => location.pathname.startsWith('/admin/mantenedores'));

  useEffect(() => {
    setMantenedoresOpen(location.pathname.startsWith('/admin/mantenedores'));
  }, [location.pathname]);

  return (
    <>
      {onClose && open && (
        <button
          type="button"
          aria-label="Cerrar menú"
          className="fixed inset-0 z-40 cursor-default bg-black/40 lg:hidden"
          onClick={onClose}
        />
      )}
      <aside className={[
        'fixed inset-y-0 left-0 z-50 flex w-60 flex-col border-r border-black/10 bg-sidebar text-white shadow-[1px_0_0_rgba(0,0,0,0.12)] transition-transform duration-200 ease-out',
        open ? 'translate-x-0' : '-translate-x-full lg:translate-x-0',
      ].join(' ')}>
        <div className="border-b border-white/10 px-4 py-4">
          <p className="text-xs font-semibold uppercase tracking-[0.24em] text-white/80">DocFlow Infinity</p>
          <p className="mt-1 text-sm text-white/60">Gestión documental institucional</p>
        </div>

        <nav className="flex-1 overflow-y-auto py-2">
          {items.map((item) => {
            if ('items' in item) {
              return (
                <div key={item.label} className="mb-2 px-2">
                  <button
                    type="button"
                    onClick={() => setMantenedoresOpen((openGroup) => !openGroup)}
                    className="flex w-full items-center justify-between rounded-lg px-3 py-2 text-[11px] font-semibold uppercase tracking-[0.2em] text-white/45 transition-colors hover:bg-white/10 hover:text-white/70"
                    aria-expanded={mantenedoresOpen}
                  >
                    <span>{item.label}</span>
                    <span aria-hidden className={`transition-transform ${mantenedoresOpen ? 'rotate-180' : ''}`}>▾</span>
                  </button>
                  {mantenedoresOpen && (
                    <div className="mt-1 space-y-1 pl-2">
                      {item.items.map((child) => (
                        <NavLink
                          key={child.to}
                          to={child.to}
                          className={({ isActive }) =>
                            [
                              'block rounded-lg px-3 py-2 text-sm transition-colors',
                              isActive
                                ? 'bg-white/10 font-medium text-white shadow-sm ring-1 ring-white/10'
                                : 'text-white/75 hover:bg-white/10 hover:text-white',
                            ].join(' ')
                          }
                        >
                          {child.label}
                        </NavLink>
                      ))}
                    </div>
                  )}
                </div>
              );
            }

            return (
              <NavLink
                key={item.to}
                to={item.to}
                className={({ isActive }) =>
                  [
                    'mx-2 mb-1 block rounded-lg px-3 py-2 text-sm transition-colors',
                    isActive
                      ? 'bg-white/10 font-medium text-white shadow-sm ring-1 ring-white/10'
                      : 'text-white/75 hover:bg-white/10 hover:text-white',
                  ].join(' ')
                }
              >
                {item.label}
              </NavLink>
            );
          })}
        </nav>

        <div className="border-t border-white/10 px-4 py-3 text-xs text-white/70">
          <p className="truncate font-medium text-white">{userName ?? 'Usuario'}</p>
          <p className="truncate uppercase tracking-wide text-white/55">{userRol ?? ''}</p>
        </div>
      </aside>
    </>
  );
}
