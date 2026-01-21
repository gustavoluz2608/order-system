# OrderGenerator (Frontend)

Aplicação React (TypeScript + Vite) com um formulário para enviar ordens ao backend.

## Variáveis de ambiente

A URL do backend é configurada por `VITE_API_BASE_URL`.

- **Dev local** (recomendado): `http://localhost:5000`
- **Docker compose**: o build usa `/api` e o Nginx faz proxy.

Crie `frontend/order-generator/.env.local`:

```bash
VITE_API_BASE_URL=http://localhost:5000
```

> A documentação oficial do Vite explica o padrão `VITE_*` para variáveis expostas ao bundle.

## Executar

```bash
npm install
npm run dev
```

App: `http://localhost:5173`

## Testes

```bash
npm test
```
