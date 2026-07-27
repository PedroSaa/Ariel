import type { ReactNode } from 'react';

interface FormTemplateProps {
  title: string;
  description?: string;
  header?: ReactNode;
  sidebar?: ReactNode;
  children: ReactNode;
  actions?: ReactNode;
}

export default function FormTemplate({ title, description, header, sidebar, children, actions }: FormTemplateProps) {
  return (
    <div className="mx-auto flex w-full max-w-5xl flex-col gap-4">
      <div className="rounded-lg border border-border-base bg-surface p-5 shadow-sm">
        <div className="flex flex-col gap-3 lg:flex-row lg:items-start lg:justify-between">
          <div className="space-y-1">
            <h2 className="text-lg font-semibold text-text-base">{title}</h2>
            {description && <p className="text-sm text-text-base/65">{description}</p>}
          </div>
          {header}
        </div>
      </div>

      {sidebar}

      <div className="rounded-lg border border-border-base bg-surface p-6 shadow-sm">
        {children}
      </div>

      {actions && <div className="rounded-lg border border-border-base bg-surface p-4 shadow-sm">{actions}</div>}
    </div>
  );
}
