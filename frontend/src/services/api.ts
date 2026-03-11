import type {
  Anticipation,
  CreateAnticipationRequest,
  PagedResult,
  ProblemDetails,
  SimulationResponse,
} from '../types/anticipation';

const BASE_URL = import.meta.env.VITE_API_BASE_URL || '';
const API = `${BASE_URL}/api/v1/anticipations`;

export class ApiError extends Error {
  constructor(
    public status: number,
    public detail: string,
    public correlationId?: string,
  ) {
    super(detail);
    this.name = 'ApiError';
  }
}

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    let detail = 'Erro inesperado';
    let correlationId: string | undefined;

    try {
      const problem: ProblemDetails = await response.json();
      detail = problem.detail || problem.title || detail;
      correlationId = problem.correlationId;
    } catch {
      // Response body is not JSON
    }

    throw new ApiError(response.status, detail, correlationId);
  }

  return response.json() as Promise<T>;
}

export async function createAnticipation(
  request: CreateAnticipationRequest,
): Promise<Anticipation> {
  const response = await fetch(API, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(request),
  });
  return handleResponse<Anticipation>(response);
}

export async function getAnticipations(
  creatorId: string,
  page = 1,
  pageSize = 10,
): Promise<PagedResult<Anticipation>> {
  const params = new URLSearchParams({
    creator_id: creatorId,
    page: String(page),
    page_size: String(pageSize),
  });
  const response = await fetch(`${API}?${params}`);
  return handleResponse<PagedResult<Anticipation>>(response);
}

export async function approveAnticipation(id: string): Promise<Anticipation> {
  const response = await fetch(`${API}/${id}/approve`, { method: 'PATCH' });
  return handleResponse<Anticipation>(response);
}

export async function rejectAnticipation(id: string): Promise<Anticipation> {
  const response = await fetch(`${API}/${id}/reject`, { method: 'PATCH' });
  return handleResponse<Anticipation>(response);
}

export async function simulate(
  valorSolicitado: number,
): Promise<SimulationResponse> {
  const params = new URLSearchParams({
    valor_solicitado: String(valorSolicitado),
  });
  const response = await fetch(`${API}/simulate?${params}`);
  return handleResponse<SimulationResponse>(response);
}
