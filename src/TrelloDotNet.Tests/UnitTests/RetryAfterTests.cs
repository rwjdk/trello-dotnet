using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using TrelloDotNet.Model;

namespace TrelloDotNet.Tests.UnitTests;

public class RetryAfterTests
{
    [Fact]
    public async Task GetCardAsync_HonorsRetryAfterDeltaOn429()
    {
        RateLimitOnceHandler handler = new(TimeSpan.FromMilliseconds(200));
        using HttpClient httpClient = new(handler);
        TrelloClient client = new("key", "token", new TrelloClientOptions
        {
            MaxRetryCountForTokenLimitExceeded = 2,
            DelayInSecondsToWaitInTokenLimitExceededRetry = 10
        }, httpClient);

        Stopwatch sw = Stopwatch.StartNew();
        Card card = await client.GetCardAsync("card1", TestContext.Current.CancellationToken);
        sw.Stop();

        Assert.Equal(2, handler.Attempts);
        Assert.Equal("card1", card.Id);
        Assert.True(sw.ElapsedMilliseconds >= 150, $"Expected delay >= 150 ms, got {sw.ElapsedMilliseconds} ms");
        Assert.True(sw.ElapsedMilliseconds < 3000, $"Expected Retry-After (200 ms) instead of 10s default, got {sw.ElapsedMilliseconds} ms");
    }

    private sealed class RateLimitOnceHandler(TimeSpan retryAfterDelta) : HttpMessageHandler
    {
        public int Attempts { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Attempts++;
            if (Attempts == 1)
            {
                HttpResponseMessage tooMany = new((HttpStatusCode)429)
                {
                    Content = new StringContent("API_TOKEN_LIMIT_EXCEEDED", Encoding.UTF8, "text/plain")
                };
                tooMany.Headers.RetryAfter = new RetryConditionHeaderValue(retryAfterDelta);
                return Task.FromResult(tooMany);
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":"card1","name":"Retried"}""", Encoding.UTF8, "application/json")
            });
        }
    }
}
