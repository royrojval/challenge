using Chat.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using MediatR;
using Chat.Web.CQRS;

namespace Chat.Web.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IMediator _mediator;

    public ChatHub(IMediator mediator) => _mediator = mediator;

    public async Task SendMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message)) return;

        var user = Context.User!.Identity!.Name!;

        if (message.StartsWith("/stock=", StringComparison.OrdinalIgnoreCase))
        {
            var code = message[7..].Trim();
            if (!string.IsNullOrWhiteSpace(code))
            {
                await _mediator.Send(new RequestStockCommand(code, user));
                await Clients.Caller.SendAsync("Ephemeral", $"Requesting quote for '{code}'…");
            }
            return;
        }

        await _mediator.Send(new SendChatMessageCommand(user, message));
    }
}
