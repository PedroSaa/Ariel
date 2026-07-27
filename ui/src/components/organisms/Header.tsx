import ThemeSwitcher from './ThemeSwitcher';

interface HeaderProps {
  title?: string;
  onLogout: () => void;
  onMenuClick?: () => void;
  userName?: string;
}

export default function Header({ title = 'Sistema de Gestión Documental Municipal', onLogout, onMenuClick, userName }: HeaderProps) {
  return (
    <header className="fixed left-0 right-0 top-0 z-30 flex h-16 shrink-0 items-center justify-between border-b border-border-base bg-surface/95 px-4 shadow-sm backdrop-blur lg:left-60 lg:px-6">
      <div className="flex min-w-0 items-center gap-3">
        {onMenuClick && (
          <button
            type="button"
            onClick={onMenuClick}
            className="inline-flex h-9 w-9 items-center justify-center rounded-md border border-border-base text-text-base/70 hover:bg-surface-secondary hover:text-text-base lg:hidden"
            aria-label="Abrir menú"
          >
            ☰
          </button>
        )}
        <div className="min-w-0">
          <p className="text-[11px] font-semibold uppercase tracking-[0.22em] text-primary-700">DocFlow Infinity</p>
          <h1 className="truncate text-sm font-semibold text-text-base">{title}</h1>
        </div>
      </div>
      <div className="flex min-w-0 items-center gap-2 sm:gap-3">
        <div className="hidden min-w-[240px] items-center gap-2 rounded-full border border-border-base bg-surface px-3 py-2 text-sm text-text-base/55 shadow-sm md:flex">
          <span aria-hidden>⌕</span>
          <span className="truncate">Buscador global</span>
        </div>
        <button type="button" className="inline-flex h-9 w-9 items-center justify-center rounded-full border border-border-base bg-surface text-text-base/65 hover:bg-surface-secondary" aria-label="Notificaciones">🔔</button>
        <ThemeSwitcher />
        <div className="hidden items-center gap-2 rounded-full border border-border-base bg-surface px-3 py-1.5 text-sm text-text-base md:flex">
          <span className="inline-flex h-7 w-7 items-center justify-center rounded-full bg-primary-100 font-semibold text-primary-700">{(userName?.[0] ?? 'U').toUpperCase()}</span>
          <span className="max-w-[180px] truncate font-medium">{userName ?? 'Usuario'}</span>
        </div>
        <button
          onClick={onLogout}
          className="rounded-full border border-border-base px-3 py-1.5 text-sm text-text-base/70 transition-colors hover:border-primary-300 hover:text-primary-700"
        >
          Cerrar sesión
        </button>
      </div>
    </header>
  );
}
