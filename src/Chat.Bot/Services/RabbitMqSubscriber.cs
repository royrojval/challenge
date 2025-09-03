using System.Text;
using System.Text.Json;
using Chat.Shared;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Chat.Bot.Services;

public class RabbitMqSubscriber : BackgroundService
{
    private readonly IConnection _conn;
    private readonly IModel _ch;

    public RabbitMqSubscriber(IConfiguration cfg, IServiceProvider sp)
    {
        var factory = new ConnectionFactory { Uri = new Uri("amqp://guest:guest@localhost:5672/"), DispatchConsumersAsync = true };
        _conn = factory.CreateConnection();
        _ch = _conn.CreateModel();
        _ch.QueueDeclare(ChatQueuesConstants.StockRequests, durable: true, exclusive: false, autoDelete: false);
        _ch.QueueDeclare(ChatQueuesConstants.ChatMessages, durable: true, exclusive: false, autoDelete: false);
        _sp = sp;
    }

    private readonly IServiceProvider _sp;

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(_ch);
        consumer.Received += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var req = JsonSerializer.Deserialize<StockRequest>(json)!;

            string text;
            try
            {
                using var scope = _sp.CreateScope();
                var client = scope.ServiceProvider.GetRequiredService<StooqClient>();
                var parser = scope.ServiceProvider.GetRequiredService<StockCsvParser>();
                var csv = await client.GetCsvAsync(req.StockCode, stoppingToken);
                var close = parser.ParseClose(csv);
                text = close.HasValue ?
                    $"{req.StockCode.ToUpperInvariant()} quote is ${close.Value:F2} per share" :
                    $"Could not retrieve quote for {req.StockCode}";
            }
            catch (Exception ex)
            {
                text = $"Error fetching quote for {req.StockCode}: {ex.Message}";
            }

            var post = new ChatPost("StockBot", text, DateTimeOffset.UtcNow);
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(post));
            var props = _ch.CreateBasicProperties(); props.DeliveryMode = 2;
            _ch.BasicPublish(string.Empty, ChatQueuesConstants.ChatMessages, props, body);
            _ch.BasicAck(ea.DeliveryTag, multiple: false);
        };
        _ch.BasicConsume(ChatQueuesConstants.StockRequests, autoAck: false, consumer);
        return Task.CompletedTask;
    }

    public override void Dispose() { _ch?.Dispose(); _conn?.Dispose(); base.Dispose(); }
}
