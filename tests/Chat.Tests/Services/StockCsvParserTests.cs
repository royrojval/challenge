using Chat.Bot.Services;
using Xunit;

namespace Chat.Tests.Services;
public sealed class StockCsvParserTests
{
    [Fact]
    public void Parses_Close_Price()
    {
        // Arrange
        var csv = "Symbol,Date,Time,Open,High,Low,Close,Volume\nAAPL.US,2025-08-01,22:00:08,91.00,95.00,90.00,93.42,123456\n";
      
        // Act
        var result = StockCsvParser.ParseClose(csv);

        // Assert
        Assert.Equal(93.42m, result);
    }

    [Fact]
    public void Returns_Null_On_Bad_Data()
    {
        // Arrange
        var csv = "Symbol,Date,Time,Open,High,Low,Close,Volume\nAAPL.US,2025-08-01,22:00:08,91,95,90,N/A,0\n";

        // Act
        var result = StockCsvParser.ParseClose(csv);

        // Assert
        Assert.Null(result);
    }
}
