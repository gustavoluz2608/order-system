using System.Collections.Concurrent;
using OrderAccumulator.Domain;

namespace OrderAccumulator.Application;

/// <summary>
/// Mantém exposição por ativo em memória. Atualizações são atômicas por ativo.
/// </summary>
public sealed class InMemoryExposureService : IExposureService
{
    private readonly ConcurrentDictionary<Asset, decimal> _exposures = new();
    private readonly ConcurrentDictionary<Asset, object> _locks = new();

    public ExposureResult GetExposure(Asset asset)
    {
        var current = _exposures.GetOrAdd(asset, 0m);
        return new ExposureResult(Round2(current));
    }

    public ExposureApplyResult TryApplyOrder(Order order)
    {
        var lockObj = _locks.GetOrAdd(order.Asset, _ => new object());

        lock (lockObj)
        {
            var current = _exposures.GetOrAdd(order.Asset, 0m);
            var delta = ExposureCalculation.DeltaFrom(order);
            var next = current + delta;

            if (Math.Abs(next) > ExposureLimit.Limit)
            {
                return new ExposureApplyResult(
                    Success: false,
                    ExposureAfter: Round2(current),
                    ErrorMessage: $"Limite de exposição excedido para {order.Asset}. Tentativa: {Round2(next):0.00}, Limite: {ExposureLimit.Limit:0.00}."
                );
            }

            _exposures[order.Asset] = next;
            return new ExposureApplyResult(
                Success: true,
                ExposureAfter: Round2(next),
                ErrorMessage: null
            );
        }
    }

    private static decimal Round2(decimal value) => decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
