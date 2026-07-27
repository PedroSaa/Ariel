import { createContext, useContext, useReducer, useEffect, type ReactNode } from 'react';

export type ThemeMode    = 'light' | 'dark';
export type ThemePalette = 'government-formal' | 'corporate-clean' | 'modern-saas' | 'material-design';

const DEFAULT_THEME_PALETTE: ThemePalette = 'government-formal';
const VALID_THEME_PALETTES: ThemePalette[] = ['government-formal', 'corporate-clean', 'modern-saas', 'material-design'];

function readStoredValue(key: string) {
  try {
    return window.localStorage.getItem(key);
  } catch {
    return null;
  }
}

function normalizePalette(value: string | null): ThemePalette {
  return VALID_THEME_PALETTES.includes(value as ThemePalette) ? (value as ThemePalette) : DEFAULT_THEME_PALETTE;
}

export interface ThemeState {
  mode:    ThemeMode;
  palette: ThemePalette;
}

type ThemeAction =
  | { type: 'TOGGLE_MODE' }
  | { type: 'SET_MODE';    payload: ThemeMode }
  | { type: 'SET_PALETTE'; payload: ThemePalette };

const initialState: ThemeState = {
  mode:    readStoredValue('theme-mode') === 'dark' ? 'dark' : 'light',
  palette: normalizePalette(readStoredValue('theme-palette')),
};

function reducer(state: ThemeState, action: ThemeAction): ThemeState {
  switch (action.type) {
    case 'TOGGLE_MODE':  return { ...state, mode: state.mode === 'light' ? 'dark' : 'light' };
    case 'SET_MODE':     return { ...state, mode: action.payload };
    case 'SET_PALETTE':  return { ...state, palette: action.payload };
  }
}

interface ThemeContextValue {
  mode:       ThemeMode;
  palette:    ThemePalette;
  toggleMode: () => void;
  setMode:    (mode: ThemeMode) => void;
  setPalette: (palette: ThemePalette) => void;
}

const ThemeContext = createContext<ThemeContextValue | undefined>(undefined);

export function ThemeProvider({ children }: { children: ReactNode }) {
  const [state, dispatch] = useReducer(reducer, initialState);

  useEffect(() => {
    if (typeof document === 'undefined') return;

    const root = document.documentElement;
    root.classList.toggle('dark', state.mode === 'dark');
    root.setAttribute('data-palette', state.palette);
    try {
      window.localStorage.setItem('theme-mode', state.mode);
      window.localStorage.setItem('theme-palette', state.palette);
    } catch {
      // Ignore storage failures; theme still applies through the DOM.
    }
  }, [state.mode, state.palette]);

  return (
    <ThemeContext.Provider value={{
      mode:       state.mode,
      palette:    state.palette,
      toggleMode: () => dispatch({ type: 'TOGGLE_MODE' }),
      setMode:    (mode)    => dispatch({ type: 'SET_MODE',    payload: mode }),
      setPalette: (palette) => dispatch({ type: 'SET_PALETTE', payload: palette }),
    }}>
      {children}
    </ThemeContext.Provider>
  );
}

export function useTheme() {
  const ctx = useContext(ThemeContext);
  if (!ctx) throw new Error('useTheme must be used within ThemeProvider');
  return ctx;
}
