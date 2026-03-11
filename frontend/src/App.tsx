import { useState } from 'react';
import { useAnticipations } from './hooks/useAnticipations';
import { CreateForm } from './components/CreateForm';
import { AnticipationList } from './components/AnticipationList';
import { ErrorMessage } from './components/ErrorMessage';

export function App() {
  const [creatorId, setCreatorId] = useState('');
  const [activeCreatorId, setActiveCreatorId] = useState('');

  const {
    data,
    loading,
    error,
    correlationId,
    page,
    setPage,
    create,
    approve,
    reject,
  } = useAnticipations(activeCreatorId);

  const handleGenerateId = () => {
    const id = crypto.randomUUID();
    setCreatorId(id);
    setActiveCreatorId(id);
  };

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setActiveCreatorId(creatorId.trim());
  };

  return (
    <div className="app">
      <header className="app-header">
        <h1>LastLink - Antecipacao de Recebiveis</h1>
      </header>

      <section className="creator-section">
        <form onSubmit={handleSearch} className="creator-form">
          <label htmlFor="creator-id">Creator ID</label>
          <div className="creator-form__row">
            <input
              id="creator-id"
              type="text"
              placeholder="Digite ou gere um UUID"
              value={creatorId}
              onChange={(e) => setCreatorId(e.target.value)}
            />
            <button type="submit" className="btn btn--primary">
              Buscar
            </button>
            <button
              type="button"
              className="btn btn--secondary"
              onClick={handleGenerateId}
            >
              Gerar UUID
            </button>
          </div>
        </form>
      </section>

      {activeCreatorId && (
        <>
          <ErrorMessage
            message={error}
            correlationId={correlationId}
            onDismiss={() => {/* error is cleared on next action */}}
          />

          <div className="main-content">
            <aside className="main-content__form">
              <CreateForm creatorId={activeCreatorId} onCreate={create} />
            </aside>

            <main className="main-content__list">
              <h2>Solicitacoes</h2>
              <AnticipationList
                data={data}
                loading={loading}
                page={page}
                onPageChange={setPage}
                onApprove={approve}
                onReject={reject}
              />
            </main>
          </div>
        </>
      )}

      {!activeCreatorId && (
        <div className="empty-state">
          <p>Informe um Creator ID para comecar ou gere um novo UUID para testes.</p>
        </div>
      )}
    </div>
  );
}
