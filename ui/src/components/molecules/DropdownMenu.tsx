import { useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import { createPortal } from 'react-dom';

export interface DropdownMenuItem {
  icon?: ReactNode;
  label: string;
  onClick: () => void;
  danger?: boolean;
  disabled?: boolean;
}

interface DropdownMenuProps {
  trigger: React.ReactNode;
  items: DropdownMenuItem[];
  align?: 'left' | 'right';
}

export default function DropdownMenu({ trigger, items, align = 'right' }: DropdownMenuProps) {
  const [open, setOpen] = useState(false);
  const containerRef = useRef<HTMLDivElement>(null);
  const menuRef = useRef<HTMLDivElement>(null);
  const [menuStyle, setMenuStyle] = useState<{ top: number; left: number; minWidth: number }>({ top: 0, left: 0, minWidth: 0 });

  useEffect(() => {
    if (!open) return;
    const handler = (e: MouseEvent) => {
      if (!containerRef.current?.contains(e.target as Node)) setOpen(false);
    };
    document.addEventListener('mousedown', handler);
    return () => document.removeEventListener('mousedown', handler);
  }, [open]);

  useEffect(() => {
    if (!open || !containerRef.current) return;

    const updatePosition = () => {
      const rect = containerRef.current?.getBoundingClientRect();
      if (!rect) return;
      setMenuStyle({
        top: rect.bottom + 4,
        left: align === 'right' ? rect.right : rect.left,
        minWidth: Math.max(rect.width, 180),
      });
    };

    updatePosition();
    window.addEventListener('resize', updatePosition);
    const closeOnScroll = () => setOpen(false);
    window.addEventListener('scroll', closeOnScroll, true);
    return () => {
      window.removeEventListener('resize', updatePosition);
      window.removeEventListener('scroll', closeOnScroll, true);
    };
  }, [open, align]);

  const menu = useMemo(() => {
    if (!open) return null;

    return createPortal(
      <div
        ref={menuRef}
        className="fixed z-[9999] overflow-hidden rounded-xl border border-border-base bg-surface/95 py-1 shadow-2xl backdrop-blur"
        style={{ top: menuStyle.top, left: menuStyle.left, minWidth: menuStyle.minWidth, transform: align === 'right' ? 'translateX(-100%)' : 'none' }}
      >
        {items.map((item, i) => (
          <button
            key={i}
            disabled={item.disabled}
            onClick={() => { item.onClick(); setOpen(false); }}
            className={[
              'group flex w-full items-center gap-2 px-3 py-2 text-left text-xs transition-colors',
              item.disabled
                ? 'cursor-not-allowed text-text-base/25'
                : item.danger
                ? 'text-primary-700 hover:bg-primary-50 hover:text-primary-800'
                : 'text-text-base/70 hover:bg-surface-secondary hover:text-text-base',
            ].join(' ')}
          >
            <span
              className={[
                'flex h-5 w-5 shrink-0 items-center justify-center rounded-md transition-colors',
                item.disabled
                  ? 'bg-surface-secondary/50 text-text-base/25'
                  : item.danger
                  ? 'bg-primary-50 text-primary-700 group-hover:bg-primary-100 group-hover:text-primary-800'
                  : 'bg-surface-secondary text-text-base/55 group-hover:bg-primary-50 group-hover:text-primary-700',
              ].join(' ')}
            >
              {item.icon}
            </span>
            <span className="leading-none">{item.label}</span>
          </button>
        ))}
      </div>,
      document.body,
    );
  }, [open, items, align, menuStyle]);

  return (
    <div ref={containerRef} className="relative inline-block">
      <div onClick={() => setOpen((v) => !v)} className="cursor-pointer">
        {trigger}
      </div>
      {menu}
    </div>
  );
}
