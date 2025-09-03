using System.Text;
using System.Text.Json;
using Chat.Core.Application.Ports;
using Chat.Shared;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

namespace Chat.RabbitMq.Adapter.Publisher;

internal class RabbitMqPublisher : IRabbitMqPublisher
{
    private readonly IConnection _connection;
    private readonly IModel _channel;

    public RabbitMqPublisher(IConfiguration cfg)
    {
        var factory = new ConnectionFactory
        {
            Uri = new Uri(cfg["RabbitMQ:Uri"]!),
            DispatchConsumersAsync = true
        };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(ChatQueuesConstants.StockRequests, durable: true, exclusive: false, autoDelete: false);
    }

    public void PublishStockRequest(StockRequest req)
    {
        var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(req));
        var props = _channel.CreateBasicProperties();
        props.DeliveryMode = 2;
        _channel.BasicPublish(exchange: string.Empty, routingKey: ChatQueuesConstants.StockRequests, basicProperties: props, body: body);
    }

    public void Dispose() { _channel?.Dispose(); _connection?.Dispose(); }
}
