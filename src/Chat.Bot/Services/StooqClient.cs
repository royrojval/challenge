namespace Chat.Bot.Services;

public class StooqClient(HttpClient http)
{
    public async Task<string> GetCsvAsync(string stockCode, CancellationToken ct)
    {
        var url = $"https://stooq.com/q/l/?s={stockCode}&f=sd2t2ohlcv&h&e=csv";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        using var res = await http.SendAsync(req, ct);
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadAsStringAsync(ct);
    }
}
