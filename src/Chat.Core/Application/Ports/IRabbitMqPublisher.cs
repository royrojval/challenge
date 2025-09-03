using Chat.Shared;

namespace Chat.Core.Application.Ports;

public interface IRabbitMqPublisher : IDisposable
{
    void PublishStockRequest(StockRequest req);
}