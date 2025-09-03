namespace Chat.Bot.Services;

public class StockCsvParser
{
    // Stooq CSV header: Symbol,Date,Time,Open,High,Low,Close,Volume
    public static decimal? ParseClose(string csv)
    {
        using var reader = new StringReader(csv);
        var header = reader.ReadLine();
        var line = reader.ReadLine();
        if (string.IsNullOrWhiteSpace(line)) return null;
        var parts = line.Split(',');
        if (parts.Length < 7) return null;
        if (decimal.TryParse(parts[6], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var close))
            return close;
        return null;
    }
}
