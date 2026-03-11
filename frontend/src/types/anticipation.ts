export interface Anticipation {
  id: string;
  creator_id: string;
  valor_solicitado: number;
  taxa: number;
  valor_liquido: number;
  data_solicitacao: string;
  status: 'pendente' | 'aprovada' | 'recusada';
  created_at: string;
  updated_at: string | null;
}

export interface CreateAnticipationRequest {
  creator_id: string;
  valor_solicitado: number;
  data_solicitacao: string;
}

export interface SimulationResponse {
  valor_solicitado: number;
  taxa: number;
  valor_liquido: number;
}

export interface PagedResult<T> {
  items: T[];
  page: number;
  page_size: number;
  total_count: number;
  total_pages: number;
  has_next_page: boolean;
  has_previous_page: boolean;
}

export interface ProblemDetails {
  type: string;
  title: string;
  status: number;
  detail: string;
  instance: string;
  correlationId?: string;
}
