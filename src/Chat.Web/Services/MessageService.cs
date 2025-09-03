using Chat.Adapters.Context;
using Chat.Core.Domain;
using Microsoft.EntityFrameworkCore;

namespace Chat.Adapters.Services;

public class MessageService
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
