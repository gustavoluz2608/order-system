using System.Text.Json.Serialization;

namespace OrderAccumulator.Api.Models;

public sealed class OrderRequest
{
    /// <summary>Ativo negociado: PETR4, VALE3 ou VIIA4.</summary>
    [JsonPropertyName("ativo")]
    public string Ativo { get; set; } = string.Empty;

    /// <summary>Lado: C (compra) ou V (venda).</summary>
    [JsonPropertyName("lado")]
    public string Lado { get; set; } = string.Empty;

    /// <summary>Quantidade: inteiro positivo e < 100000.</summary>
    [JsonPropertyName("quantidade")]
    public int Quantidade { get; set; }

    /// <summary>Preço: decimal positivo, múltiplo de 0.01 e < 1000.</summary>
    [JsonPropertyName("preco")]
    public decimal Preco { get; set; }
}
