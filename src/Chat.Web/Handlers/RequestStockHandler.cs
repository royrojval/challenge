using MediatR;
using Chat.Shared;
using Chat.Core.Application.Ports;
using Chat.Core.Application.Commands;

namespace Chat.Web.Handlers;

public class RequestStockHandler : IRequestHandler<RequestStockCommand>
{
    private readonly IRabbitMqPublisher _publisher;

    public RequestStockHandler(IRabbitMqPublisher publisher) => _publisher = publisher;

    public Task<Unit> Handle(RequestStockCommand request, CancellationToken cancellationToken)
    {
        var req = new StockRequest(request.StockCode, Guid.NewGuid().ToString("N"), request.RequestedBy, DateTimeOffset.UtcNow);
        _publisher.PublishStockRequest(req);
        return Task.FromResult(Unit.Value);
    }
}
