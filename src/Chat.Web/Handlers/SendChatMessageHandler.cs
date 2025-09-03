using Chat.Core.Application.Commands;
using Chat.Core.Application.Ports;
using Chat.Web.Hubs;
using MediatR;
using Microsoft.AspNetCore.SignalR;

namespace Chat.Web.Handlers;

public class SendChatMessageHandler : IRequestHandler<SendChatMessageCommand>
{
    private readonly IMessageService _messages;
    private readonly IHubContext<ChatHub> _hub;

    public SendChatMessageHandler(IMessageService messages, IHubContext<ChatHub> hub)
    {
        _messages = messages; _hub = hub;
    }

    public async Task<Unit> Handle(SendChatMessageCommand request, CancellationToken cancellationToken)
    {
        var ts = DateTimeOffset.UtcNow;
        await _messages.AddAsync(request.Author, request.Text, ts);
        await _hub.Clients.All.SendAsync("ReceiveMessage", request.Author, request.Text, ts, cancellationToken);
        return Unit.Value;
    }
}
