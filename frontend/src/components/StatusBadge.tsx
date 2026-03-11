import type { Anticipation } from '../types/anticipation';

const statusConfig: Record<
  Anticipation['status'],
  { label: string; className: string }
> = {
  pendente: { label: 'Pendente', className: 'badge badge--pending' },
  aprovada: { label: 'Aprovada', className: 'badge badge--approved' },
  recusada: { label: 'Recusada', className: 'badge badge--rejected' },
};

interface StatusBadgeProps {
  status: Anticipation['status'];
}

export function StatusBadge({ status }: StatusBadgeProps) {
  const config = statusConfig[status];

  return <span className={config.className}>{config.label}</span>;
}
