import { useMemo } from 'react';
import type { ButtonHTMLAttributes } from 'react';
import Icon from './Icon';
import type { IconName, IconStrokeWidth, IconVariant } from './Icon';
import Button from './Button';
import Tooltip from './Tooltip';

interface IconButtonProps extends Omit<ButtonHTMLAttributes<HTMLButtonElement>, 'children'> {
  name: IconName;
  tooltip: string;
  variant?: 'ghost' | 'danger' | 'secondary';
  iconStrokeWidth?: IconStrokeWidth;
  iconSize?: number;
  loading?: boolean;
  disabledTooltip?: string;
}

/**
 * Maps IconButton variant to the Icon variant for contextual coloring.
 * Example: danger button → red icon that fades on hover.
 */
const iconVariantMap: Record<string, IconVariant> = {
  ghost: 'ghost',
  danger: 'danger',
  secondary: 'default',
};

/**
 * Some icons benefit from a subtle rotation on hover (e.g. refresh-cw).
 */
const rotatingIcons = new Set<IconName>(['refresh-cw', 'loader']);

export default function IconButton({
  name,
  tooltip,
  variant = 'ghost',
  iconStrokeWidth = 'thin',
  iconSize = 18,
  loading = false,
  disabled = false,
  disabledTooltip,
  className = '',
  ...props
}: IconButtonProps) {
  const iconVariant = iconVariantMap[variant] ?? 'ghost';
  const shouldRotate = useMemo(() => rotatingIcons.has(name), [name]);

  const button = (
      <Button
        variant={variant}
        size="sm"
        disabled={disabled}
        loading={loading}
        aria-label={tooltip}
        className={`group h-10 w-10 shrink-0 rounded-xl border shadow-sm p-0 transition-all duration-150 hover:-translate-y-0.5 hover:shadow-md ${variant === 'danger' ? 'border-rose-200 bg-rose-50/80 text-rose-700 hover:bg-rose-100' : variant === 'secondary' ? 'border-slate-200 bg-slate-50/90 text-slate-700 hover:bg-white' : 'border-slate-200 bg-white/90 text-slate-700 hover:bg-slate-50 hover:border-slate-300'} ${className}`}
        {...props}
      >
      <Icon
        name={name}
        size={iconSize}
        strokeWidth={iconStrokeWidth}
        variant={iconVariant}
        className={`transition-all duration-200
          group-hover:scale-110
          ${shouldRotate ? 'group-hover:rotate-45' : ''}
          ${loading ? 'animate-spin' : ''}
        `}
      />
    </Button>
  );

  // When disabled with a disabledTooltip, wrap in Tooltip so the reason is visible
  if (disabled && disabledTooltip) {
    return <Tooltip content={disabledTooltip}>{button}</Tooltip>;
  }

  // When not disabled, show normal tooltip
  if (!disabled) {
    return <Tooltip content={tooltip}>{button}</Tooltip>;
  }

  // Disabled without disabledTooltip → no tooltip
  return button;
}
