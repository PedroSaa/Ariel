import { useTheme, type ThemePalette } from '../../contexts/ThemeContext';

const PALETTES: { id: ThemePalette; label: string; swatch: string }[] = [
  { id: 'government-formal', label: 'Oficial', swatch: 'var(--palette-government-formal-preview)' },
  { id: 'corporate-clean',   label: 'Corporativo',   swatch: 'var(--palette-corporate-clean-preview)' },
  { id: 'modern-saas',       label: 'Moderno',       swatch: 'var(--palette-modern-saas-preview)' },
  { id: 'material-design',   label: 'Material',      swatch: 'var(--palette-material-design-preview)' },
];

export default function ThemeSwitcher() {
  const { mode, palette, toggleMode, setPalette } = useTheme();
  const isDark = mode === 'dark';

  return (
    <div className="flex items-center gap-3">
      {/* Swatches de paleta */}
      <div className="flex items-center gap-1.5">
        {PALETTES.map((p) => (
          <button
            key={p.id}
            onClick={() => setPalette(p.id)}
            title={p.label}
            className={[
              'h-5 w-5 rounded-full border-2 transition-transform hover:scale-110',
              palette === p.id
                ? 'border-primary-700 scale-110 ring-2 ring-offset-1 ring-primary-300'
                : 'border-transparent',
            ].join(' ')}
            style={{ backgroundColor: p.swatch }}
            aria-label={`Tema ${p.label}`}
            aria-pressed={palette === p.id}
          />
        ))}
      </div>

      {/* Divisor */}
      <div className="h-4 w-px bg-border-base" />

      {/* Toggle claro/oscuro */}
      <button
        onClick={toggleMode}
        title={isDark ? 'Cambiar a modo claro' : 'Cambiar a modo oscuro'}
        className="flex h-7 w-7 items-center justify-center rounded-full text-text-base/65 transition-colors hover:bg-surface-secondary hover:text-text-base"
        aria-label={isDark ? 'Modo claro' : 'Modo oscuro'}
      >
        {isDark ? (
          /* Sol */
          <svg xmlns="http://www.w3.org/2000/svg" className="h-4 w-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
            <circle cx="12" cy="12" r="5" />
            <line x1="12" y1="1" x2="12" y2="3" /><line x1="12" y1="21" x2="12" y2="23" />
            <line x1="4.22" y1="4.22" x2="5.64" y2="5.64" /><line x1="18.36" y1="18.36" x2="19.78" y2="19.78" />
            <line x1="1" y1="12" x2="3" y2="12" /><line x1="21" y1="12" x2="23" y2="12" />
            <line x1="4.22" y1="19.78" x2="5.64" y2="18.36" /><line x1="18.36" y1="5.64" x2="19.78" y2="4.22" />
          </svg>
        ) : (
          /* Luna */
          <svg xmlns="http://www.w3.org/2000/svg" className="h-4 w-4" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
            <path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z" />
          </svg>
        )}
      </button>
    </div>
  );
}
