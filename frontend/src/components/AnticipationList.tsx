import { useState } from 'react';
import type { Anticipation, PagedResult } from '../types/anticipation';
import { StatusBadge } from './StatusBadge';
import { Pagination } from './Pagination';
import { formatCurrency, formatDate } from '../utils/format';
import './AnticipationList.css';

interface AnticipationListProps {
  data: PagedResult<Anticipation> | null;
  loading: boolean;
  page: number;
  onPageChange: (page: number) => void;
  onApprove: (id: string) => Promise<boolean>;
  onReject: (id: string) => Promise<boolean>;
}

export function AnticipationList({
  data,
  loading,
  page,
  onPageChange,
  onApprove,
  onReject,
}: AnticipationListProps) {
  const [actionLoading, setActionLoading] = useState<string | null>(null);

  const handleApprove = async (id: string) => {
    setActionLoading(id);
    await onApprove(id);
    setActionLoading(null);
  };

  const handleReject = async (id: string) => {
    const confirmed = window.confirm(
      'Tem certeza que deseja recusar esta solicitacao?',
    );
    if (!confirmed) return;

    setActionLoading(id);
    await onReject(id);
    setActionLoading(null);
  };

  if (loading && !data) {
    return <div className="list-message">Carregando...</div>;
  }

  if (!data || data.items.length === 0) {
    return (
      <div className="list-message">
        Nenhuma solicitacao encontrada para este criador.
      </div>
    );
  }

  return (
    <div className="anticipation-list">
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th scope="col">Valor Solicitado</th>
              <th scope="col">Taxa</th>
              <th scope="col">Valor Liquido</th>
              <th scope="col">Data</th>
              <th scope="col">Status</th>
              <th scope="col">Acoes</th>
            </tr>
          </thead>
          <tbody>
            {data.items.map((item) => (
              <tr key={item.id}>
                <td>{formatCurrency(item.valor_solicitado)}</td>
                <td>{formatCurrency(item.taxa)}</td>
                <td>{formatCurrency(item.valor_liquido)}</td>
                <td>{formatDate(item.data_solicitacao)}</td>
                <td>
                  <StatusBadge status={item.status} />
                </td>
                <td>
                  {item.status === 'pendente' && (
                    <div className="action-buttons">
                      <button
                        className="btn btn--approve"
                        onClick={() => handleApprove(item.id)}
                        disabled={actionLoading === item.id}
                        aria-label={`Aprovar solicitacao ${item.id}`}
                      >
                        {actionLoading === item.id ? '...' : 'Aprovar'}
                      </button>
                      <button
                        className="btn btn--reject"
                        onClick={() => handleReject(item.id)}
                        disabled={actionLoading === item.id}
                        aria-label={`Recusar solicitacao ${item.id}`}
                      >
                        {actionLoading === item.id ? '...' : 'Recusar'}
                      </button>
                    </div>
                  )}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      <Pagination
        page={page}
        totalPages={data.total_pages}
        hasNextPage={data.has_next_page}
        hasPreviousPage={data.has_previous_page}
        onPageChange={onPageChange}
      />

      <div className="list-summary">
        {data.total_count} solicitacao(oes) no total
      </div>
    </div>
  );
}
