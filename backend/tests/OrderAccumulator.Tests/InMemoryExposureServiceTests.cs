using FluentAssertions;
using OrderAccumulator.Application;
using OrderAccumulator.Domain;
using Xunit;

namespace OrderAccumulator.Tests;

public sealed class InMemoryExposureServiceTests
{
    [Fact]
    public void BuyOrder_IncreasesExposure()
    {
        var svc = new InMemoryExposureService();
        var order = new Order(Asset.PETR4, Side.Buy, Quantity: 10, Price: 12.34m, Timestamp: DateTimeOffset.UtcNow);

        var result = svc.TryApplyOrder(order);

        result.Success.Should().BeTrue();
        result.ExposureAfter.Should().Be(123.40m);
        svc.GetExposure(Asset.PETR4).Exposure.Should().Be(123.40m);
    }

    [Fact]
    public void SellOrder_DecreasesExposure()
    {
        var svc = new InMemoryExposureService();
        svc.TryApplyOrder(new Order(Asset.VALE3, Side.Buy, 100, 10m, DateTimeOffset.UtcNow));

        var result = svc.TryApplyOrder(new Order(Asset.VALE3, Side.Sell, 20, 10m, DateTimeOffset.UtcNow));

        result.Success.Should().BeTrue();
        result.ExposureAfter.Should().Be(800m);
    }

    [Fact]
    public void Order_That_Exceeds_Limit_IsRejected_AndDoesNotChangeExposure()
    {
        var svc = new InMemoryExposureService();

        var ok = svc.TryApplyOrder(new Order(Asset.VIIA4, Side.Buy, 99999, 10.00m, DateTimeOffset.UtcNow));
        ok.Success.Should().BeTrue();
        svc.GetExposure(Asset.VIIA4).Exposure.Should().Be(999_990.00m);

        var ok2 = svc.TryApplyOrder(new Order(Asset.VIIA4, Side.Buy, 1, 10.00m, DateTimeOffset.UtcNow));
        ok2.Success.Should().BeTrue();
        svc.GetExposure(Asset.VIIA4).Exposure.Should().Be(1_000_000.00m);

        var rejected = svc.TryApplyOrder(new Order(Asset.VIIA4, Side.Buy, 1, 0.01m, DateTimeOffset.UtcNow));
        rejected.Success.Should().BeFalse();
        rejected.ExposureAfter.Should().Be(1_000_000.00m);
        svc.GetExposure(Asset.VIIA4).Exposure.Should().Be(1_000_000.00m);
    }
}
