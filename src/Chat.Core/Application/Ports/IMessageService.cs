using Chat.Core.Domain;

namespace Chat.Core.Application.Ports;

public interface IMessageService
{
    Task<IReadOnlyList<Message>> GetLast50Async();
    Task AddAsync(string author, string text, DateTimeOffset ts);
}
