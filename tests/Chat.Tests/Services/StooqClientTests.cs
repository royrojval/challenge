using Chat.Bot.Services;
using Moq;
using Moq.Protected;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Chat.Tests.Services;
public class StooqClientTests
{
    [Fact]
    public async Task GetCsvAsync_ReturnsContent_WhenSuccess()
    {
        // Arrange
        var expectedContent = "symbol,date,open,high,low,close,volume\nAAPL.US,2025-01-01,100,110,90,105,123456";
        var handlerMock = new Mock<HttpMessageHandler>();

        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.OK,
                Content = new StringContent(expectedContent),
            });

        var httpClient = new HttpClient(handlerMock.Object);
        var client = new StooqClient(httpClient);

        // Act
        var result = await client.GetCsvAsync("aapl.us", CancellationToken.None);

        // Assert
        Assert.Equal(expectedContent, result);
    }

    [Fact]
    public async Task GetCsvAsync_ThrowsException_WhenNotSuccessful()
    {
        // Arrange
        var handlerMock = new Mock<HttpMessageHandler>();

        handlerMock
            .Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage
            {
                StatusCode = HttpStatusCode.NotFound
            });

        var httpClient = new HttpClient(handlerMock.Object);
        var client = new StooqClient(httpClient);

        // Act & Assert
        await Assert.ThrowsAsync<HttpRequestException>(() => client.GetCsvAsync("fake.us", CancellationToken.None));
    }
}