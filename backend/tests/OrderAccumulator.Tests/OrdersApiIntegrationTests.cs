using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using OrderAccumulator.Api.Models;
using Xunit;

namespace OrderAccumulator.Tests;

public sealed class OrdersApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrdersApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_Valid_Order_ReturnsSuccessAndExposure()
    {
        var req = new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "C",
            Quantidade = 10,
            Preco = 1.23m
        };

        var resp = await _client.PostAsJsonAsync("/api/orders", req);
        resp.StatusCode.Should().Be(HttpStatusCode.OK);

        var body = await resp.Content.ReadFromJsonAsync<OrderResponse>();
        body.Should().NotBeNull();
        body!.Sucesso.Should().BeTrue();
        body.ExposicaoAtual.Should().Be(12.30m);
        body.MsgErro.Should().BeEmpty();
    }

    [Fact]
    public async Task Post_Invalid_Order_ReturnsBadRequestWithStandardBody()
    {
        var req = new OrderRequest
        {
            Ativo = "PETR4",
            Lado = "X",
            Quantidade = -1,
            Preco = 0m
        };

        var resp = await _client.PostAsJsonAsync("/api/orders", req);
        resp.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var body = await resp.Content.ReadFromJsonAsync<OrderResponse>();
        body.Should().NotBeNull();
        body!.Sucesso.Should().BeFalse();
        body.MsgErro.Should().NotBeNullOrWhiteSpace();
    }
}
