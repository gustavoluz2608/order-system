# OrderAccumulator (Backend)

API REST em **ASP.NET Core (.NET 8)** responsável por:

- Receber ordens via JSON
- Manter a **Exposição Financeira** por ativo
- Rejeitar ordens que ultrapassem **|exposição| > 1.000.000** por ativo
- Responder sempre no formato:

```json
{
  "sucesso": true,
  "exposicao_atual": 12345.67,
  "msg_erro": ""
}
```

## Endpoints

- `POST /api/orders` – envia uma ordem
- `GET /api/exposure/{ativo}` – consulta exposição atual (auxiliar)

## Regras de validação

- Ativo: `PETR4` `VALE3` `VIIA4`
- Lado: `C` (compra) ou `V` (venda)
- Quantidade: inteiro `> 0` e `< 100000`
- Preço: decimal `> 0` e `< 1000` com **até 2 casas decimais** (múltiplo de 0.01)

## Concorrência

A exposição é mantida em memória, com atualização atômica **por ativo** (lock por chave). Isso evita condições de corrida quando múltiplas ordens chegam simultaneamente.

## Executar

```bash
cd src/OrderAccumulator.Api

dotnet restore

dotnet run
```

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

## Testes

```bash
cd ..
dotnet test
```
