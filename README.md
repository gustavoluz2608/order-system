# Flowa – OrderGenerator (React) + OrderAccumulator (C#)

Este repositório entrega uma solução completa (OrderGenerator + OrderAccumulator)

## Requisitos do desafio (resumo)

- **OrderGenerator (frontend)**: página web com formulário:
  - **Ativo**: `PETR4`, `VALE3` ou `VIIA4`
  - **Lado**: **Compra** ou **Venda**
  - **Quantidade**: inteiro positivo e **< 100.000**
  - **Preço**: decimal positivo, múltiplo de **0,01** e **< 1.000**
  - Ao enviar, deve exibir a resposta da requisição.

- **OrderAccumulator (backend)**: recebe ordens via REST/JSON:

  ```json
  {
    "ativo": "PETR4" | "VALE3" | "VIIA4",
    "lado": "C" | "V",
    "quantidade": 584,
    "preco": 54.87
  }
  ```

  Calcula a **Exposição Financeira** por ativo:

  - Exposição = Σ(preco * quantidade) de **compras** − Σ(preco * quantidade) de **vendas**

  Mantém um limite interno constante por ativo de **R$ 1.000.000** em valor absoluto.

  - Se a nova exposição ultrapassar o limite (|exposição| > 1.000.000), **rejeita** a ordem e não registra.
  - Se aceitar, registra e responde sucesso.

  Resposta obrigatória:

  ```json
  {
    "sucesso": true,
    "exposicao_atual": 12345.67,
    "msg_erro": ""
  }
  ```

## Decisões de tecnologia

- **Backend**: .NET 8 + ASP.NET Core Web API
  - Swagger (OpenAPI) para inspeção/uso fácil
  - FluentValidation para validação declarativa
  - Testes: xUnit + FluentAssertions
  - Integração: WebApplicationFactory (TestServer)

- **Frontend**: React 18 + TypeScript + Vite
  - Validação de formulário no cliente
  - Testes: Vitest + React Testing Library

## Estrutura do repositório

```
flowa-order-system/
  backend/
    src/
      OrderAccumulator.Domain/
      OrderAccumulator.Application/
      OrderAccumulator.Api/
    tests/
      OrderAccumulator.Tests/
  frontend/
    order-generator/
  docker-compose.yml
```

## Como executar

### Pré-requisitos

- **.NET SDK 8** (ou superior compatível)
- **Node.js 20+** (recomendado) e npm

### Rodando local (modo dev)

#### 1) Backend

```bash
cd backend/src/OrderAccumulator.Api

dotnet restore

dotnet run
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

#### 2) Frontend

```bash
cd frontend/order-generator

npm install
npm run dev
```

- App: `http://localhost:5173`

> O frontend usa `VITE_API_BASE_URL` para apontar para a API.

Crie um arquivo `frontend/order-generator/.env.local`:

```bash
VITE_API_BASE_URL=http://localhost:5000
```

### Rodando com Docker Compose

> Incluímos `docker-compose.yml` para subir API + frontend.

```bash
docker compose up --build
```

- Frontend: `http://localhost:8080`
- Backend: `http://localhost:5000`

## Como testar

### Backend

```bash
cd backend

dotnet test
```

### Frontend

```bash
cd frontend/order-generator

npm install

npm test
```

## API (contrato)

### POST `/api/orders`

Request:

```json
{
  "ativo": "PETR4",
  "lado": "C",
  "quantidade": 100,
  "preco": 10.50
}
```

Response (sempre neste formato):

```json
{
  "sucesso": true,
  "exposicao_atual": 1050.00,
  "msg_erro": ""
}
```

- Em caso de violação do limite, `sucesso=false` e `msg_erro` preenchido.

### GET `/api/exposure/{ativo}`

Retorna a exposição atual do ativo (endpoint auxiliar, útil para depuração).



