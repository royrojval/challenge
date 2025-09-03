using MediatR;

namespace Chat.Core.Application.Commands;

public record SendChatMessageCommand(string Author, string Text) : IRequest;
