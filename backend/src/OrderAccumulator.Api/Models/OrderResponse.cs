using System.Text.Json.Serialization;

namespace OrderAccumulator.Api.Models;

public sealed class OrderResponse
{
    [JsonPropertyName("sucesso")]
    public bool Sucesso { get; set; }

    [JsonPropertyName("exposicao_atual")]
    public decimal ExposicaoAtual { get; set; }

    [JsonPropertyName("msg_erro")]
    public string? MsgErro { get; set; }
}
