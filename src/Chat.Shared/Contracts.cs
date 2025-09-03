namespace Chat.Shared;

public record StockRequest(string StockCode, string RequestId, string RequestedByUserId, DateTimeOffset RequestedAtUtc);
public record ChatPost(string AuthorDisplay, string Text, DateTimeOffset TimestampUtc);

public static class ChatQueuesConstants
{
    public const string StockRequests = "stock.requests";
    public const string ChatMessages  = "chat.messages";
}
