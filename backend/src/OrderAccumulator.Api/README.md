# OrderAccumulator (Backend) – .NET 8

## Endpoints

- `POST /api/orders` – recebe ordem e tenta aplicar à exposição do ativo.
- `GET /api/exposure/{ativo}` – consulta exposição atual (endpoint auxiliar).

## Regras principais

- Exposição por ativo = Σ(compras: preco*quantidade) − Σ(vendas: preco*quantidade)
- Limite absoluto por ativo: **R$ 1.000.000**. Se |novaExposição| > limite → rejeita e não registra.
- Resposta sempre no formato:

```json
{
  "sucesso": true,
  "exposicao_atual": 12345.67,
  "msg_erro": ""
}
```

## Executar

```bash
cd backend/src/OrderAccumulator.Api

dotnet restore

dotnet run
```

Swagger: `http://localhost:5000/swagger`

## Testes

```bash
cd backend

dotnet test
```
