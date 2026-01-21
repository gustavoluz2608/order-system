using OrderAccumulator.Domain;

namespace OrderAccumulator.Application;

public interface IExposureService
{
    ExposureResult GetExposure(Asset asset);

    ExposureApplyResult TryApplyOrder(Order order);
}
