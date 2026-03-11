import { useCallback, useState } from 'react';
import type {
  CreateAnticipationRequest,
  SimulationResponse,
} from '../types/anticipation';
import { simulate, ApiError } from '../services/api';
import { formatCurrency } from '../utils/format';
import './CreateForm.css';

interface CreateFormProps {
  creatorId: string;
  onCreate: (request: CreateAnticipationRequest) => Promise<boolean>;
}

export function CreateForm({ creatorId, onCreate }: CreateFormProps) {
  const [valorSolicitado, setValorSolicitado] = useState('');
  const [dataSolicitacao, setDataSolicitacao] = useState(
    new Date().toISOString().split('T')[0]!,
  );
  const [simulation, setSimulation] = useState<SimulationResponse | null>(null);
  const [submitting, setSubmitting] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const handleSimulate = useCallback(async (value: string) => {
    const num = parseFloat(value);
    if (isNaN(num) || num <= 100) {
      setSimulation(null);
      return;
    }

    try {
      const result = await simulate(num);
      setSimulation(result);
    } catch {
      setSimulation(null);
    }
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setFormError(null);
    setSuccessMsg(null);

    const valor = parseFloat(valorSolicitado);
    if (isNaN(valor) || valor <= 100) {
      setFormError('Valor solicitado deve ser maior que R$ 100,00.');
      return;
    }

    if (!creatorId) {
      setFormError('Informe o Creator ID acima.');
      return;
    }

    setSubmitting(true);

    try {
      const success = await onCreate({
        creator_id: creatorId,
        valor_solicitado: valor,
        data_solicitacao: new Date(dataSolicitacao + 'T00:00:00Z').toISOString(),
      });

      if (success) {
        setValorSolicitado('');
        setSimulation(null);
        setSuccessMsg('Solicitacao criada com sucesso!');
        setTimeout(() => setSuccessMsg(null), 3000);
      }
    } catch (err) {
      if (err instanceof ApiError) {
        setFormError(err.detail);
      }
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div className="create-form">
      <h2>Nova Solicitacao</h2>

      <form onSubmit={handleSubmit}>
        <div className="form-field">
          <label htmlFor="valor">Valor Solicitado (R$)</label>
          <input
            id="valor"
            type="number"
            min="100.01"
            step="0.01"
            placeholder="Ex: 1000.00"
            value={valorSolicitado}
            onChange={(e) => setValorSolicitado(e.target.value)}
            onBlur={(e) => handleSimulate(e.target.value)}
            required
            disabled={submitting}
          />
        </div>

        <div className="form-field">
          <label htmlFor="data">Data da Solicitacao</label>
          <input
            id="data"
            type="date"
            value={dataSolicitacao}
            onChange={(e) => setDataSolicitacao(e.target.value)}
            required
            disabled={submitting}
          />
        </div>

        {simulation && (
          <div className="simulation-preview">
            <h3>Simulacao</h3>
            <div className="simulation-preview__row">
              <span>Taxa (5%):</span>
              <span>{formatCurrency(simulation.taxa)}</span>
            </div>
            <div className="simulation-preview__row">
              <span>Valor Liquido:</span>
              <strong>{formatCurrency(simulation.valor_liquido)}</strong>
            </div>
          </div>
        )}

        {formError && (
          <div className="form-error" role="alert">
            {formError}
          </div>
        )}

        {successMsg && (
          <div className="form-success" role="status">
            {successMsg}
          </div>
        )}

        <button type="submit" className="btn btn--primary" disabled={submitting}>
          {submitting ? 'Criando...' : 'Criar Solicitacao'}
        </button>
      </form>
    </div>
  );
}
