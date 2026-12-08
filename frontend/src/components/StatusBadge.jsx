import { ESTADO_LABELS } from '../data/mockData';

export function StatusBadge({ estado }) {
  const key = estado || 'Pendiente';
  return <span className={`badge badge-${key}`}>{ESTADO_LABELS[key] || key}</span>;
}
