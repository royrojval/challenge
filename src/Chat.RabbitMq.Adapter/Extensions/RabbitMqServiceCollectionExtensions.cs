using Chat.Core.Application.Ports;
using Chat.RabbitMq.Adapter.Publisher;
using Microsoft.Extensions.DependencyInjection;

namespace Chat.RabbitMq.Adapter.Extensions;

public static class RabbitMqServiceCollectionExtensions
{
    public static IServiceCollection AddRabbitMqPublisher(this IServiceCollection services)
    {
        services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
        return services;
    }
}