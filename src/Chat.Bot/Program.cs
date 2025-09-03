using Chat.Bot.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHttpClient<StooqClient>(c =>
{
    c.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddSingleton<StockCsvParser>();
builder.Services.AddHostedService<RabbitMqSubscriber>();

var app = builder.Build();
await app.RunAsync();
