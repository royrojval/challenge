using System.Text;
using System.Text.Json;
using Chat.Shared;
using Microsoft.AspNetCore.SignalR;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Chat.Web.Hubs;
using Chat.Core.Application.Ports;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.RabbitMq.Adapter.Consumer;

public class RabbitMqConsumer : BackgroundService
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly IServiceProvider _sp;
    private readonly IHubContext<ChatHub> _hub;

    public RabbitMqConsumer(IConfiguration cfg, IServiceProvider sp, IHubContext<ChatHub> hub)
    {
        _sp = sp;
        _hub = hub;
        var factory = new ConnectionFactory { Uri = new Uri(cfg["RabbitMQ:Uri"]!), DispatchConsumersAsync = true };
        _connection = factory.CreateConnection(); 
        _channel = _connection.CreateModel();
        _channel.QueueDeclare(ChatQueuesConstants.ChatMessages, durable: true, exclusive: false, autoDelete: false);
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var consumer = new AsyncEventingBasicConsumer(_channel);
        consumer.Received += async (_, ea) =>
        {
            var json = Encoding.UTF8.GetString(ea.Body.ToArray());
            var post = JsonSerializer.Deserialize<ChatPost>(json)!;
            using var scope = _sp.CreateScope();
            var msgSvc = scope.ServiceProvider.GetRequiredService<IMessageService>();
            await msgSvc.AddAsync(post.AuthorDisplay, post.Text, post.TimestampUtc);
            await _hub.Clients.All.SendAsync("ReceiveMessage", post.AuthorDisplay, post.Text, post.TimestampUtc);
            _channel.BasicAck(ea.DeliveryTag, multiple: false);
        };
        _channel.BasicConsume(ChatQueuesConstants.ChatMessages, autoAck: false, consumer);
        return Task.CompletedTask;
    }

    public override void Dispose() { _channel?.Dispose(); _connection?.Dispose(); base.Dispose(); }
}
