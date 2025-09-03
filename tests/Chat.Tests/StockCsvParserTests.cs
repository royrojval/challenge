using Chat.Bot.Services;
using Xunit;

public sealed class StockCsvParserTests
{
    [Fact]
    public void Parses_Close_Price()
    {
        var csv = "Symbol,Date,Time,Open,High,Low,Close,Volume\nAAPL.US,2025-08-01,22:00:08,91.00,95.00,90.00,93.42,123456\n";
        var p = new StockCsvParser();
        Assert.Equal(93.42m, p.ParseClose(csv));
    }

    [Fact]
    public void Returns_Null_On_Bad_Data()
    {
        var csv = "Symbol,Date,Time,Open,High,Low,Close,Volume\nAAPL.US,2025-08-01,22:00:08,91,95,90,N/A,0\n";
        var p = new StockCsvParser();
        Assert.Null(p.ParseClose(csv));
    }
}
