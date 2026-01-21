export type OrderRequest = {
  ativo: 'PETR4' | 'VALE3' | 'VIIA4';
  lado: 'C' | 'V';
  quantidade: number;
  preco: number;
};

export type OrderResponse = {
  sucesso: boolean;
  exposicao_atual: number;
  msg_erro: string;
};

const apiBase = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5000';

export async function sendOrder(order: OrderRequest): Promise<OrderResponse> {
  const resp = await fetch(`${apiBase}/api/orders`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(order)
  });

  const data = (await resp.json()) as OrderResponse;
  return data;
}
