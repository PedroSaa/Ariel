import type { ReactNode } from 'react';

interface DocDetailTemplateProps {
  header: ReactNode;
  actionBar?: ReactNode;
  tabs: ReactNode;
}

export default function DocDetailTemplate({ header, actionBar, tabs }: DocDetailTemplateProps) {
  return (
    <div className="flex flex-col gap-3">
      {/* Document header */}
      <div className="rounded-lg border border-border-base bg-surface p-4 shadow-sm">
        {header}
      </div>

      {/* Action bar */}
      {actionBar && (
        <div className="rounded-lg border border-border-base bg-surface p-3 shadow-sm">
          {actionBar}
        </div>
      )}

      {/* Tab content */}
      <div className="overflow-hidden rounded-lg border border-border-base bg-surface shadow-sm">
        {tabs}
      </div>
    </div>
  );
}
