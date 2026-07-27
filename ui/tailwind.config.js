/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        primary: {
          50:  'var(--primary-50)',
          100: 'var(--primary-100)',
          200: 'var(--primary-200)',
          500: 'var(--primary-500)',
          600: 'var(--primary-600)',
          700: 'var(--primary-700)',
        },
        sidebar: 'var(--layout-sidebar)',
        tech: 'var(--layout-bg)',
        surface: {
          DEFAULT:   'var(--surface)',
          secondary: 'var(--surface-secondary)',
        },
        'text-base':   'var(--text-color)',
        'border-base': 'var(--border-color)',
        success: 'var(--color-success)',
        'success-soft': 'var(--color-success-soft)',
        warning: 'var(--color-warning)',
        error: 'var(--color-error)',
        hover: 'var(--color-hover)',
        accent: 'var(--color-accent-light)',
      },
    },
  },
  plugins: [],
};
