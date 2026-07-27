import type { ReactNode } from 'react';

interface AuthLayoutProps {
  title?: string;
  subtitle?: string;
  children: ReactNode;
}

export default function AuthLayout({ title = 'DocFlow Infinity', subtitle = 'Accedé a tu bandeja y módulos internos con una experiencia consistente.', children }: AuthLayoutProps) {
  return (
    <div className="min-h-screen bg-surface-secondary text-text-base">
      <div className="grid min-h-screen lg:grid-cols-[1.1fr_0.9fr]">
        <aside className="hidden flex-col justify-between border-r border-border-base bg-surface px-10 py-12 lg:flex">
          <div className="space-y-6">
            <div>
              <p className="text-xs font-semibold uppercase tracking-[0.24em] text-primary-700">DocFlow Infinity</p>
              <h1 className="mt-2 text-3xl font-bold text-text-base">{title}</h1>
              <p className="mt-3 max-w-md text-sm leading-6 text-text-base/65">{subtitle}</p>
            </div>

            <div className="grid gap-3">
              {[
                'Bandeja formal y consistente',
                'Tema government-formal por defecto',
                'Acceso rápido a trámites y documentos',
              ].map((item) => (
                <div key={item} className="rounded-lg border border-border-base bg-surface-secondary px-4 py-3 text-sm text-text-base/75">
                  {item}
                </div>
              ))}
            </div>
          </div>

          <p className="text-xs text-text-base/45">Portal interno preparado para flujos institucionales.</p>
        </aside>

        <main className="flex items-center justify-center px-4 py-8 sm:px-6 lg:px-10">
          <div className="w-full max-w-md">{children}</div>
        </main>
      </div>
    </div>
  );
}
