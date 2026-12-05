using System.Net;
using System.Text;
using TrelloDotNet.Model;
using TrelloDotNet.Model.Options;
using TrelloDotNet.Model.Options.GetMemberOptions;

namespace TrelloDotNet.Tests.UnitTests;

public class CredentialsModeTests
{
    [Fact]
    public async Task GetAsync_SendsCredentialsInAuthorizationHeader_ByDefault()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", httpClient: httpClient);

        _ = await client.GetAsync("members/me", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal(string.Empty, request.Query);
        Assert.Equal("OAuth", request.AuthorizationScheme);
        Assert.Contains("oauth_consumer_key=\"key\"", request.AuthorizationParameter, StringComparison.Ordinal);
        Assert.Contains("oauth_token=\"token\"", request.AuthorizationParameter, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetAsync_SendsCredentialsInQueryString_WhenQueryStringModeIsSelected()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.QueryString
        }, httpClient);

        _ = await client.GetAsync("members/me", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal("?key=key&token=token", request.Query);
        Assert.Null(request.AuthorizationScheme);
        Assert.Null(request.AuthorizationParameter);
    }

    [Fact]
    public async Task GetAsync_AppendsParametersAfterQueryStringCredentials()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.QueryString
        }, httpClient);

        _ = await client.GetAsync("members/me", TestContext.Current.CancellationToken, new QueryParameter("name", "Hello World"));

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal("?key=key&token=token&name=Hello+World", request.Query);
        Assert.Null(request.AuthorizationScheme);
        Assert.Null(request.AuthorizationParameter);
    }

    [Fact]
    public async Task GetAsync_AppendsCredentialsWithAmpersand_WhenSuffixAlreadyHasQueryString()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.QueryString
        }, httpClient);

        _ = await client.GetAsync("members/me?fields=username", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal("?fields=username&key=key&token=token", request.Query);
        Assert.Null(request.AuthorizationScheme);
        Assert.Null(request.AuthorizationParameter);
    }

    [Fact]
    public async Task GetAsync_SendsCredentialsInAuthorizationHeader_WhenHeaderModeIsSelected()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.Header
        }, httpClient);

        _ = await client.GetAsync("members/me", cancellationToken: TestContext.Current.CancellationToken);

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal(string.Empty, request.Query);
        Assert.Equal("OAuth", request.AuthorizationScheme);
        Assert.Contains("oauth_consumer_key=\"key\"", request.AuthorizationParameter, StringComparison.Ordinal);
        Assert.Contains("oauth_token=\"token\"", request.AuthorizationParameter, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetAsync_SendsOnlyAdditionalParametersInQueryString_WhenHeaderModeIsSelected()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.Header
        }, httpClient);

        _ = await client.GetAsync("members/me", TestContext.Current.CancellationToken, new QueryParameter("name", "Hello World"));

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal("?name=Hello+World", request.Query);
        Assert.Equal("OAuth", request.AuthorizationScheme);
        Assert.Contains("oauth_consumer_key=\"key\"", request.AuthorizationParameter, StringComparison.Ordinal);
        Assert.Contains("oauth_token=\"token\"", request.AuthorizationParameter, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(false, "")]
    [InlineData(true, "?fields=fullName")]
    public async Task GetTokenMemberAsync_UsesMembersMeInHeaderMode(bool includeOptions, string expectedQuery)
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", new TrelloClientOptions
        {
            SendCredentialsMode = SendCredentialsMode.Header
        }, httpClient);

        CancellationToken cancellationToken = TestContext.Current.CancellationToken;
        if (includeOptions)
        {
            await client.GetTokenMemberAsync(new GetMemberOptions
            {
                MemberFields = new MemberFields(MemberFieldsType.FullName)
            }, cancellationToken);
        }
        else
        {
            await client.GetTokenMemberAsync(cancellationToken);
        }

        RecordedRequest request = Assert.Single(handler.Requests);
        Assert.Equal("/1/members/me", request.Path);
        Assert.Equal(expectedQuery, request.Query);
        Assert.Equal("OAuth", request.AuthorizationScheme);
        Assert.Contains("oauth_consumer_key=\"key\"", request.AuthorizationParameter, StringComparison.Ordinal);
        Assert.Contains("oauth_token=\"token\"", request.AuthorizationParameter, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetCardAsync_MasksCredentialsEchoedInNotFoundResponse()
    {
        const string apiKey = "test-api-key";
        const string token = "test-api-token";
        using HttpClient httpClient = new HttpClient(new RecordingHandler(
            HttpStatusCode.NotFound, $"Card not found. Request credentials: key={apiKey}&token={token}"));
        TrelloClient client = new TrelloClient(apiKey, token, httpClient: httpClient);

        TrelloApiException exception = await Assert.ThrowsAsync<TrelloApiException>(() =>
            client.GetCardAsync("https://trello.com/c/abc12345/example", TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.NotFound, exception.ErrorCode);
        Assert.Equal("Card not found. Request credentials: key=XXXXX&token=XXXXX [404: NotFound]", exception.Message);
        Assert.DoesNotContain(apiKey, exception.DataSentToTrello, StringComparison.Ordinal);
        Assert.DoesNotContain(token, exception.DataSentToTrello, StringComparison.Ordinal);
    }

    private sealed class RecordingHandler(HttpStatusCode statusCode = HttpStatusCode.OK, string responseContent = "{}") : HttpMessageHandler
    {
        public List<RecordedRequest> Requests { get; } = new();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(new RecordedRequest(
                request.RequestUri?.AbsolutePath ?? string.Empty,
                request.RequestUri?.Query ?? string.Empty,
                request.Headers.Authorization?.Scheme,
                request.Headers.Authorization?.Parameter));

            HttpResponseMessage response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseContent, Encoding.UTF8, "application/json")
            };

            return Task.FromResult(response);
        }
    }

    private sealed record RecordedRequest(string Path, string Query, string? AuthorizationScheme, string? AuthorizationParameter);
}
