import { useCallback, useEffect, useState } from 'react';
import type {
  Anticipation,
  CreateAnticipationRequest,
  PagedResult,
} from '../types/anticipation';
import {
  approveAnticipation,
  createAnticipation,
  getAnticipations,
  rejectAnticipation,
  ApiError,
} from '../services/api';

interface UseAnticipationsReturn {
  data: PagedResult<Anticipation> | null;
  loading: boolean;
  error: string | null;
  correlationId: string | null;
  page: number;
  setPage: (page: number) => void;
  refresh: () => void;
  create: (request: CreateAnticipationRequest) => Promise<boolean>;
  approve: (id: string) => Promise<boolean>;
  reject: (id: string) => Promise<boolean>;
}

export function useAnticipations(creatorId: string): UseAnticipationsReturn {
  const [data, setData] = useState<PagedResult<Anticipation> | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [correlationId, setCorrelationId] = useState<string | null>(null);
  const [page, setPage] = useState(1);

  const fetchPage = useCallback(
    async (targetPage?: number) => {
      if (!creatorId) return;

      setLoading(true);
      setError(null);
      setCorrelationId(null);

      try {
        const result = await getAnticipations(creatorId, targetPage ?? page);
        setData(result);
      } catch (err) {
        if (err instanceof ApiError) {
          setError(err.detail);
          setCorrelationId(err.correlationId ?? null);
        } else {
          setError('Erro de conexao com o servidor.');
        }
      } finally {
        setLoading(false);
      }
    },
    [creatorId, page],
  );

  useEffect(() => {
    fetchPage();
  }, [fetchPage]);

  const handleMutation = useCallback(
    async (fn: () => Promise<unknown>): Promise<boolean> => {
      setError(null);
      setCorrelationId(null);

      try {
        await fn();
        await fetchPage();
        return true;
      } catch (err) {
        if (err instanceof ApiError) {
          setError(err.detail);
          setCorrelationId(err.correlationId ?? null);
        } else {
          setError('Erro de conexao com o servidor.');
        }
        return false;
      }
    },
    [fetchPage],
  );

  const create = useCallback(
    (request: CreateAnticipationRequest) =>
      handleMutation(() => createAnticipation(request)),
    [handleMutation],
  );

  const approve = useCallback(
    (id: string) => handleMutation(() => approveAnticipation(id)),
    [handleMutation],
  );

  const reject = useCallback(
    (id: string) => handleMutation(() => rejectAnticipation(id)),
    [handleMutation],
  );

  return {
    data,
    loading,
    error,
    correlationId,
    page,
    setPage,
    refresh: () => fetchPage(),
    create,
    approve,
    reject,
  };
}
