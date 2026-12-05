using System.Net;
using System.Text;
using TrelloDotNet.Model;
using TrelloDotNet.Model.Options;
using TrelloDotNet.Model.Options.GetBoardOptions;
using TrelloDotNet.Model.Options.GetCardOptions;

namespace TrelloDotNet.Tests.UnitTests;

public class OnlyRequestMappedFieldsTests
{
    [Fact]
    public void OnlyRequestMappedFields_DefaultsToTrue()
    {
        TrelloClientOptions options = new TrelloClientOptions();

        Assert.True(options.OnlyRequestMappedFields);
    }

    [Fact]
    public async Task GetCardAndBoardMethods_SendMappedFieldsByDefault()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", httpClient: httpClient);
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        await client.GetCardAsync("cardId", cancellationToken);
        await client.GetCardsOnBoardAsync("boardId", cancellationToken);
        await client.GetCardsInListAsync("listId", cancellationToken);
        await client.GetCardsForMemberAsync("memberId", cancellationToken);
        await client.GetBoardAsync("boardId", cancellationToken);
        await client.GetBoardsForMemberAsync("memberId", cancellationToken);
        await client.GetBoardsInOrganizationAsync("orgId", cancellationToken);

        Assert.Equal(7, handler.RequestedUris.Count);
        Assert.All(handler.RequestedUris, uri => Assert.Contains("fields=", uri.Query, StringComparison.Ordinal));
    }

    [Fact]
    public async Task ExplicitFieldsAndAdditionalParameters_TakePrecedenceOverOnlyRequestMappedFields()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", httpClient: httpClient);
        CancellationToken cancellationToken = TestContext.Current.CancellationToken;

        await client.GetCardAsync("cardId", new GetCardOptions
        {
            CardFields = new CardFields(CardFieldsType.Name)
        }, cancellationToken);

        await client.GetCardAsync("cardId", new GetCardOptions
        {
            AdditionalParameters = [new QueryParameter("fields", "name,url")]
        }, cancellationToken);

        await client.GetBoardAsync("boardId", new GetBoardOptions
        {
            BoardFields = new BoardFields(BoardFieldsType.Name)
        }, cancellationToken);

        await client.GetBoardAsync("boardId", new GetBoardOptions
        {
            AdditionalParameters = [new QueryParameter("fields", "name")]
        }, cancellationToken);

        Assert.Equal(4, handler.RequestedUris.Count);
        Assert.Contains("fields=name", handler.RequestedUris[0].Query, StringComparison.Ordinal);
        Assert.DoesNotContain("dateLastActivity", handler.RequestedUris[0].Query, StringComparison.Ordinal);

        Assert.Equal(1, CountOccurrences(handler.RequestedUris[1].Query, "fields="));
        Assert.Contains("fields=name%2curl", handler.RequestedUris[1].Query, StringComparison.OrdinalIgnoreCase);

        Assert.Contains("fields=name", handler.RequestedUris[2].Query, StringComparison.Ordinal);
        Assert.DoesNotContain("idOrganization", handler.RequestedUris[2].Query, StringComparison.Ordinal);

        Assert.Equal(1, CountOccurrences(handler.RequestedUris[3].Query, "fields="));
        Assert.Contains("fields=name", handler.RequestedUris[3].Query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetBoardsCurrentTokenCanAccessAsync_UsesSingleMembersMeBoardsRequest()
    {
        RecordingHandler handler = new RecordingHandler();
        using HttpClient httpClient = new HttpClient(handler);
        TrelloClient client = new TrelloClient("key", "token", httpClient: httpClient);

        await client.GetBoardsCurrentTokenCanAccessAsync(TestContext.Current.CancellationToken);

        Uri requestUri = Assert.Single(handler.RequestedUris);
        Assert.Equal("/1/members/me/boards/", requestUri.AbsolutePath);
        Assert.Contains("fields=", requestUri.Query, StringComparison.Ordinal);
    }

    private static int CountOccurrences(string source, string value)
    {
        int count = 0;
        int index = 0;
        while ((index = source.IndexOf(value, index, StringComparison.OrdinalIgnoreCase)) >= 0)
        {
            count++;
            index += value.Length;
        }

        return count;
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<Uri> RequestedUris { get; } = new();

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.RequestUri != null)
            {
                RequestedUris.Add(request.RequestUri);
            }

            string path = request.RequestUri?.AbsolutePath ?? string.Empty;
            string json = path.EndsWith("/cards", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/cards/", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/boards", StringComparison.OrdinalIgnoreCase)
                || path.EndsWith("/boards/", StringComparison.OrdinalIgnoreCase)
                ? "[]"
                : "{}";

            HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            return Task.FromResult(response);
        }
    }
}
