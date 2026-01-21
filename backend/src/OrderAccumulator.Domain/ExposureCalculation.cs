namespace OrderAccumulator.Domain;

public static class ExposureCalculation
{
    public static decimal DeltaFrom(Order order)
    {
        var value = order.Price * order.Quantity;
        return order.Side == Side.Buy ? value : -value;
    }
}
