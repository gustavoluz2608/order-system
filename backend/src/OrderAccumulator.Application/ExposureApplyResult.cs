namespace OrderAccumulator.Application;

public sealed record ExposureApplyResult(
    bool Success,
    decimal ExposureAfter,
    string? ErrorMessage
);
