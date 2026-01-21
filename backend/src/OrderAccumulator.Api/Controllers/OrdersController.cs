using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.Api.Models;
using OrderAccumulator.Application;
using OrderAccumulator.Domain;

namespace OrderAccumulator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly IExposureService _exposureService;

    public OrdersController(IExposureService exposureService)
    {
        _exposureService = exposureService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderResponse> Post([FromBody] OrderRequest request)
    {
        if (!TryParseAsset(request.Ativo, out var asset))
        {
            return BadRequest(new OrderResponse
            {
                Sucesso = false,
                ExposicaoAtual = 0m,
                MsgErro = "Ativo inválido. Use PETR4, VALE3 ou VIIA4."
            });
        }

        if (!TryParseSide(request.Lado, out var side))
        {
            return BadRequest(new OrderResponse
            {
                Sucesso = false,
                ExposicaoAtual = _exposureService.GetExposure(asset).Exposure,
                MsgErro = "Lado inválido. Use 'C' (compra) ou 'V' (venda)."
            });
        }

        var order = new Order(
            Asset: asset,
            Side: side,
            Quantity: request.Quantidade,
            Price: request.Preco,
            Timestamp: DateTimeOffset.UtcNow
        );

        var apply = _exposureService.TryApplyOrder(order);

        return Ok(new OrderResponse
        {
            Sucesso = apply.Success,
            ExposicaoAtual = apply.ExposureAfter,
            MsgErro = apply.Success ? string.Empty : apply.ErrorMessage
        });
    }

    [HttpGet("/api/exposure/{ativo}")]
    public ActionResult<ExposureResult> GetExposure([FromRoute] string ativo)
    {
        if (!TryParseAsset(ativo, out var asset))
        {
            return BadRequest(new { error = "Ativo inválido. Use PETR4, VALE3 ou VIIA4." });
        }

        return Ok(_exposureService.GetExposure(asset));
    }

    private static bool TryParseAsset(string value, out Asset asset)
        => Enum.TryParse(value?.Trim(), ignoreCase: true, out asset);

    private static bool TryParseSide(string value, out Side side)
    {
        side = Side.Buy;
        var v = value?.Trim().ToUpperInvariant();
        if (v == "C")
        {
            side = Side.Buy;
            return true;
        }
        if (v == "V")
        {
            side = Side.Sell;
            return true;
        }
        return false;
    }
}
