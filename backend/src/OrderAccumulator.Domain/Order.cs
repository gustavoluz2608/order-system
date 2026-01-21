namespace OrderAccumulator.Domain;

public sealed record Order(
    Asset Asset,
    Side Side,
    int Quantity,
    decimal Price,
    DateTimeOffset Timestamp
);
