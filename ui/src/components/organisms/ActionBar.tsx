import Button from '../atoms/Button';
import type { AccionBandeja } from '../../types/bandeja';

interface ActionConfig {
  accion: AccionBandeja;
  label: string;
  variant: 'primary' | 'secondary' | 'ghost' | 'danger';
  permission?: string;
  adminOnly?: boolean;
}

const ACTIONS: ActionConfig[] = [
  {
    accion: 'recibir',
    label: 'Recibir',
    variant: 'primary',
    permission: 'bandeja.recibir',
  },
  {
    accion: 'derivar',
    label: 'Derivar',
    variant: 'secondary',
    permission: 'bandeja.derivar',
  },
  {
    accion: 'reenviar',
    label: 'Reenviar',
    variant: 'secondary',
    permission: 'bandeja.reenviar',
  },
  {
    accion: 'devolver',
    label: 'Devolver',
    variant: 'secondary',
    permission: 'bandeja.devolver',
  },
  {
    accion: 'destacar',
    label: 'Destacar',
    variant: 'ghost',
    rolesAllowed: ['Administrador', 'Usuario', 'Operador'],
  },
  {
    accion: 'archivar',
    label: 'Archivar',
    variant: 'ghost',
    permission: 'bandeja.archivar',
  },
  {
    accion: 'anular',
    label: 'Anular',
    variant: 'danger',
    permission: 'bandeja.anular',
    adminOnly: true,
  },
];

interface ActionBarProps {
  selectedIds: string[];
  onAction: (accion: AccionBandeja, ids: string[]) => void;
  permissions?: readonly string[] | null;
  userRole?: string | null;
}

export default function ActionBar({ selectedIds, onAction, permissions, userRole }: ActionBarProps) {
  const hasSelection = selectedIds.length > 0;

  const visible = ACTIONS.filter((a) => {
    const hasPermission = !a.permission || permissions?.includes(a.permission);
    const hasRole = !a.adminOnly || userRole === 'Administrador';
    return hasPermission && hasRole;
  });

  return (
    <div className="flex flex-wrap items-center gap-2 py-2">
      {hasSelection && (
        <span className="mr-1 text-xs text-text-base/55">
          {selectedIds.length} seleccionado{selectedIds.length > 1 ? 's' : ''}
        </span>
      )}
      {visible.map((action) => (
        <Button
          key={action.accion}
          variant={action.variant}
          size="sm"
          disabled={!hasSelection}
          onClick={() => onAction(action.accion, selectedIds)}
        >
          {action.label}
        </Button>
      ))}
    </div>
  );
}
