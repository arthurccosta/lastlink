# LastLink - API de Antecipacao de Valores

API REST + Frontend para gestao de solicitacoes de antecipacao de recebiveis de criadores da plataforma LastLink.

Desafio tecnico para a posicao de **Staff Software Engineer**.

## Stack

**Backend:**
- **.NET 10** / ASP.NET Core Web API
- **Entity Framework Core** com SQLite
- **FluentValidation** para validacao de entrada
- **Swagger/OpenAPI** com documentacao XML
- **xUnit** + FluentAssertions + Moq (testes)
- **Docker Compose** para ambiente containerizado

**Frontend:**
- **React 19** com TypeScript
- **Vite 6** como bundler
- **CSS puro** com custom properties (sem framework CSS)
- **Fetch API** nativa (sem axios)

## Arquitetura

Clean Architecture com 4 camadas:

```
src/
  LastLink.Anticipation.Domain          → Entidade, enums, interfaces (zero dependencias)
  LastLink.Anticipation.Application     → Service, DTOs, Validator, Result pattern
  LastLink.Anticipation.Infrastructure  → EF Core, Repository, SQLite
  LastLink.Anticipation.API             → Controllers, middleware
tests/
  LastLink.Anticipation.UnitTests       → Dominio, service, validador
  LastLink.Anticipation.IntegrationTests → Endpoints HTTP com SQLite in-memory
frontend/
  src/
    types/          → Interfaces TypeScript espelhando DTOs da API
    services/       → Camada HTTP (fetch wrapper + ApiError)
    hooks/          → useAnticipations (state + CRUD + paginação)
    components/     → CreateForm, AnticipationList, StatusBadge, Pagination, ErrorMessage
    utils/          → Formatacao de moeda (BRL) e datas (pt-BR)
```

## Como Rodar

### Opcao 1: Docker Compose (recomendado)

Sobe backend + frontend com um unico comando. Necessita apenas [Docker Desktop](https://www.docker.com/products/docker-desktop).

```bash
docker-compose up --build
```

| Servico | URL |
|---------|-----|
| Aplicacao completa | `http://localhost:3000` |
| Swagger (API docs) | `http://localhost:3000/swagger` |
| API direta | `http://localhost:5000/api/v1/anticipations` |

O Nginx serve o frontend e faz proxy reverso para a API — tudo em uma unica URL.

### Opcao 2: Local (backend + frontend separados)

Necessita [.NET 10 SDK](https://dotnet.microsoft.com/download) e [Node.js 20+](https://nodejs.org/).

**Terminal 1 — Backend:**
```bash
dotnet run --project src/LastLink.Anticipation.API
```
API em `http://localhost:5180` | Swagger em `http://localhost:5180/swagger`

**Terminal 2 — Frontend:**
```bash
cd frontend
npm install
npm run dev
```
Frontend em `http://localhost:5173`

## Endpoints

Todos versionados em `/api/v1/`. Respostas em **snake_case JSON**.

| Metodo | Rota | Descricao | Codigos |
|--------|------|-----------|---------|
| POST | `/api/v1/anticipations` | Criar solicitacao de antecipacao | 201, 400, 409 |
| GET | `/api/v1/anticipations?creator_id={id}&page={p}&page_size={s}` | Listar solicitacoes (paginado) | 200, 400 |
| PATCH | `/api/v1/anticipations/{id}/approve` | Aprovar solicitacao pendente | 200, 404, 422 |
| PATCH | `/api/v1/anticipations/{id}/reject` | Recusar solicitacao pendente | 200, 404, 422 |
| GET | `/api/v1/anticipations/simulate?valor_solicitado={v}` | Simular antecipacao (sem persistir) | 200, 400 |

### Paginacao

O endpoint GET aceita os parametros `page` (default: 1) e `page_size` (default: 10, max: 50).

Resposta paginada:
```json
{
  "items": [...],
  "page": 1,
  "page_size": 10,
  "total_count": 25,
  "total_pages": 3,
  "has_next_page": true,
  "has_previous_page": false
}
```

### Formato de Erro (ProblemDetails RFC 7807)

Todos os erros seguem o padrao [RFC 7807](https://tools.ietf.org/html/rfc7807):

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.8",
  "title": "Conflict",
  "status": 409,
  "detail": "Criador ja possui uma solicitacao pendente.",
  "instance": "/api/v1/anticipations",
  "correlationId": "a1b2c3d4e5f6"
}
```

### Exemplos

**Criar solicitacao:**
```bash
curl -X POST http://localhost:5180/api/v1/anticipations \
  -H "Content-Type: application/json" \
  -d '{
    "creator_id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "valor_solicitado": 1000,
    "data_solicitacao": "2026-03-07T00:00:00Z"
  }'
```

Resposta (201):
```json
{
  "id": "...",
  "creator_id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "valor_solicitado": 1000,
  "taxa": 50,
  "valor_liquido": 950,
  "data_solicitacao": "2026-03-07T00:00:00Z",
  "status": "pendente",
  "created_at": "...",
  "updated_at": null
}
```

**Listar com paginacao:**
```bash
curl "http://localhost:5180/api/v1/anticipations?creator_id=3fa85f64-5717-4562-b3fc-2c963f66afa6&page=1&page_size=5"
```

**Simular antecipacao:**
```bash
curl "http://localhost:5180/api/v1/anticipations/simulate?valor_solicitado=2000"
```

**Aprovar:**
```bash
curl -X PATCH http://localhost:5180/api/v1/anticipations/{id}/approve
```

**Recusar:**
```bash
curl -X PATCH http://localhost:5180/api/v1/anticipations/{id}/reject
```

## Regras de Negocio

- Valor solicitado deve ser **maior que R$ 100,00**
- Um criador **nao pode ter mais de uma solicitacao pendente** ao mesmo tempo
- Taxa de antecipacao fixa: **5%** sobre o valor bruto
- Toda solicitacao inicia com status **pendente**
- Somente solicitacoes pendentes podem ser aprovadas ou recusadas

## Testes

```bash
# Todos os testes
dotnet test

# Apenas unitarios
dotnet test tests/LastLink.Anticipation.UnitTests

# Apenas integracao
dotnet test tests/LastLink.Anticipation.IntegrationTests
```

**Cobertura:**
- **36 testes unitarios** — entidade de dominio, service (criacao, aprovacao, rejeicao, paginacao), validador
- **13 testes de integracao** — endpoints HTTP completos com SQLite in-memory, incluindo validacao de ProblemDetails e paginacao

**Total: 49 testes** | 0 warnings | 0 erros

## Frontend

Interface web para interagir com a API sem necessidade de curl/Postman.

**Funcionalidades:**
- Gerar UUID de Creator ID para testes ou inserir um existente
- Criar solicitacao com **simulacao em tempo real** (mostra taxa e valor liquido antes de enviar)
- Listar solicitacoes com **paginacao**
- **Aprovar** ou **recusar** solicitacoes pendentes diretamente na tabela
- Exibicao de erros com **Correlation ID** para rastreabilidade

**Stack do frontend:**
- React 19 + TypeScript (strict mode)
- Vite 6 como dev server e bundler
- Custom hook `useAnticipations` para gerenciar estado e chamadas a API
- CSS puro com custom properties — sem dependencias de UI
- `fetch` nativo — sem axios, sem bibliotecas HTTP
- `Intl.NumberFormat` e `Intl.DateTimeFormat` para formatacao de moeda (BRL) e datas (pt-BR)

## Decisoes de Design

| Decisao | Escolha | Motivo |
|---------|---------|--------|
| Arquitetura | Clean Architecture (4 camadas) | Separacao de responsabilidades, testabilidade, independencia de framework |
| Error handling | Result pattern + DomainException | Falhas esperadas via Result; invariantes de dominio via exception |
| Formato de erro | ProblemDetails (RFC 7807) | Padrao da industria para APIs REST |
| Observabilidade | Correlation ID middleware + ILogger | Rastreamento de requests nos logs |
| Paginacao | PagedResult\<T\> com Skip/Take | Design de API maduro, evita retornar todos os registros |
| API docs | Swagger com XML comments + ProducesResponseType | Documentacao interativa, contratos claros |
| Mapping | Extensoes manuais | 3 DTOs nao justificam AutoMapper |
| Validacao | FluentValidation + guards no dominio | Duas camadas: validacao de input e invariantes |
| Banco de dados | SQLite | Zero infraestrutura, portabilidade maxima, ideal para desafio tecnico |
| Testes integracao | WebApplicationFactory + SQLite in-memory | Testes rapidos, sem containers, sem dependencia externa |
| Frontend HTTP | fetch nativo | Zero dependencias extras, suficiente para 5 endpoints |
| Frontend state | useState + custom hook | Sem Redux/Zustand — complexidade proporcional ao escopo |
| Frontend CSS | CSS puro + custom properties | Demonstra proficiencia sem framework |
| Sem MediatR/CQRS | Service direto | Complexidade proporcional ao dominio |
| Sem autenticacao | Fora do escopo | O desafio nao solicita auth; mencionado como proximo passo |
