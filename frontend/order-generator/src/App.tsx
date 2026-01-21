import React, { useMemo, useState } from 'react';
import { sendOrder, type OrderRequest, type OrderResponse } from './lib/api';

const ASSETS: OrderRequest['ativo'][] = ['PETR4', 'VALE3', 'VIIA4'];

function isInt(n: number) {
  return Number.isInteger(n);
}

function isMultipleOfCent(value: number): boolean {
  return Math.abs(value - Math.round(value * 100) / 100) < 1e-9;
}

export function App() {
  const [ativo, setAtivo] = useState<OrderRequest['ativo']>('PETR4');
  const [lado, setLado] = useState<OrderRequest['lado']>('C');
  const [quantidade, setQuantidade] = useState<string>('');
  const [preco, setPreco] = useState<string>('');

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [response, setResponse] = useState<OrderResponse | null>(null);

  const validation = useMemo(() => {
    const q = Number(quantidade);
    const p = Number(preco);

    const errors: string[] = [];

    if (!isFinite(q) || !isInt(q) || q <= 0 || q >= 100000) {
      errors.push('Quantidade deve ser um inteiro positivo menor que 100000.');
    }

    if (!isFinite(p) || p <= 0 || p >= 1000 || !isMultipleOfCent(p)) {
      errors.push('Preço deve ser positivo, menor que 1000 e múltiplo de 0.01.');
    }

    return {
      isValid: errors.length === 0,
      errors
    };
  }, [quantidade, preco]);

  async function onSubmit(e: React.FormEvent) {
    e.preventDefault();
    setError(null);
    setResponse(null);

    if (!validation.isValid) {
      setError(validation.errors.join(' '));
      return;
    }

    const order: OrderRequest = {
      ativo,
      lado,
      quantidade: Number(quantidade),
      preco: Number(preco)
    };

    try {
      setLoading(true);
      const resp = await sendOrder(order);
      setResponse(resp);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Erro inesperado.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <div className="page">
      <main className="card">
        <h1>OrderGenerator</h1>
        <p className="muted">
          Envie ordens e veja a resposta do OrderAccumulator.
        </p>

        <form onSubmit={onSubmit} className="form">
          <label>
            <span>Ativo</span>
            <select value={ativo} onChange={(e) => setAtivo(e.target.value as OrderRequest['ativo'])}>
              {ASSETS.map((a) => (
                <option key={a} value={a}>
                  {a}
                </option>
              ))}
            </select>
          </label>

          <label>
            <span>Lado</span>
            <select value={lado} onChange={(e) => setLado(e.target.value as OrderRequest['lado'])}>
              <option value="C">Compra</option>
              <option value="V">Venda</option>
            </select>
          </label>

          <label>
            <span>Quantidade</span>
            <input
              inputMode="numeric"
              placeholder="Ex: 100"
              value={quantidade}
              onChange={(e) => setQuantidade(e.target.value)}
            />
          </label>

          <label>
            <span>Preço</span>
            <input
              inputMode="decimal"
              placeholder="Ex: 10.50"
              value={preco}
              onChange={(e) => setPreco(e.target.value)}
            />
          </label>

          <button type="submit" disabled={loading}>
            {loading ? 'Enviando...' : 'Enviar ordem'}
          </button>
        </form>

        {error && <div className="alert error">{error}</div>}

        {response && (
          <section className="result">
            <h2>Resposta</h2>
            <pre>{JSON.stringify(response, null, 2)}</pre>
            {!response.sucesso && response.msg_erro && (
              <p className="alert warn">{response.msg_erro}</p>
            )}
          </section>
        )}

        <footer className="footer">
          <small className="muted">
            Cálculos de ativos financeiros e exposição.
          </small>
        </footer>
      </main>
    </div>
  );
}
