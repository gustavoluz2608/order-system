using FluentValidation;
using OrderAccumulator.Api.Models;

namespace OrderAccumulator.Api.Validation;

public sealed class OrderRequestValidator : AbstractValidator<OrderRequest>
{
    private static readonly HashSet<string> AllowedAssets = new(StringComparer.OrdinalIgnoreCase)
    {
        "PETR4", "VALE3", "VIIA4"
    };

    public OrderRequestValidator()
    {
        RuleFor(x => x.Ativo)
            .NotEmpty()
            .Must(v => AllowedAssets.Contains(v))
            .WithMessage("Ativo deve ser PETR4, VALE3 ou VIIA4.");

        RuleFor(x => x.Lado)
            .NotEmpty()
            .Must(v => v.Equals("C", StringComparison.OrdinalIgnoreCase) || v.Equals("V", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Lado deve ser 'C' (compra) ou 'V' (venda).");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0)
            .LessThan(100000)
            .WithMessage("Quantidade deve ser um inteiro positivo menor que 100000.");

        RuleFor(x => x.Preco)
            .GreaterThan(0m)
            .LessThan(1000m)
            .Must(BeMultipleOfCent)
            .WithMessage("Preço deve ser positivo, menor que 1000 e múltiplo de 0.01.");
    }

    private static bool BeMultipleOfCent(decimal price)
    {
        return price == decimal.Round(price, 2, MidpointRounding.AwayFromZero);
    }
}
