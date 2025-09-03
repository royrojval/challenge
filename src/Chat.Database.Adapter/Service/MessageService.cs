using Chat.Core.Application.Ports;
using Chat.Core.Domain;
using Chat.Database.Adapter.Data;
using Microsoft.EntityFrameworkCore;

namespace Chat.Database.Adapter.Service;

internal class MessageService: IMessageService
{
    private readonly AppDbContext _db;
    public MessageService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Message>> GetLast50Async() =>
        await _db.Messages
            .OrderByDescending(m => m.TimestampUtc)
            .Take(50)
            .OrderBy(m => m.TimestampUtc)
            .ToListAsync();

    public async Task AddAsync(string author, string text, DateTimeOffset ts)
    {
        _db.Messages.Add(new Message { AuthorDisplay = author, Text = text, TimestampUtc = ts });
        await _db.SaveChangesAsync();
    }
}
