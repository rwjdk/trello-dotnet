using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TrelloDotNet.Control;
using TrelloDotNet.Extensions;
using TrelloDotNet.Model;

namespace TrelloDotNet
{
    /// <summary>
    /// The Client to communicate with the Trello API
    /// </summary>
    public partial class TrelloClient
    {
        private static readonly HttpClient DefaultHttpClient = CreateDefaultHttpClient();

        /// <summary>
        /// Options for the client
        /// </summary>
        public TrelloClientOptions Options { get; }

        private readonly ApiRequestController _apiRequestController;
        private readonly QueryParametersBuilder _queryParametersBuilder;

        private static HttpClient CreateDefaultHttpClient()
        {
#if NET8_0_OR_GREATER
            SocketsHttpHandler handler = new SocketsHttpHandler
            {
                AutomaticDecompression = DecompressionMethods.All,
                PooledConnectionLifetime = TimeSpan.FromMinutes(10)
            };
#else
            HttpClientHandler handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
#endif
            return new HttpClient(handler);
        }

        /// <summary>
        /// Initializes a new instance of the TrelloClient for communicating with the Trello API using the provided API Key and Token.
        /// </summary>
        /// <param name="apiKey">The Trello API Key you get on https://trello.com/power-ups/admin/</param>
        /// <param name="token">Your Authorization Token you get on https://trello.com/power-ups/admin/</param>
        /// <param name="options">Optional client options; if null, default options will be used</param>
        /// <param name="httpClient">Optional HTTP Client to use for requests; if not provided, an internal static HttpClient will be used</param>
        public TrelloClient(string apiKey, string token, TrelloClientOptions options = null, HttpClient httpClient = null)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new ArgumentException("You need to specify an API Key. Get it on page: https://trello.com/power-ups/admin/");
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("You need to specify a Token. Generate it on page: https://trello.com/power-ups/admin/");
            }

            Options = options ?? new TrelloClientOptions();
            _apiRequestController = new ApiRequestController(httpClient ?? DefaultHttpClient, apiKey, token, this);
            _queryParametersBuilder = new QueryParametersBuilder();
        }

        internal TrelloClient(ITrelloOAuth2TokenProvider tokenProvider, TrelloClientOptions options = null, HttpClient httpClient = null)
        {
            if (tokenProvider == null)
            {
                throw new ArgumentNullException(nameof(tokenProvider));
            }

            Options = options ?? new TrelloClientOptions();
            _apiRequestController = new ApiRequestController(httpClient ?? DefaultHttpClient, tokenProvider, this);
            _queryParametersBuilder = new QueryParametersBuilder();
        }

        /// <summary>
        /// Creates a TrelloClient that uses a fixed OAuth 2.0 access token.
        /// </summary>
        /// <param name="accessToken">OAuth 2.0 access token</param>
        /// <param name="options">Optional client options; if null, default options will be used</param>
        /// <param name="httpClient">Optional HTTP Client to use for requests; if not provided, an internal static HttpClient will be used</param>
        /// <returns>A TrelloClient configured to use OAuth 2.0 bearer authentication</returns>
        public static TrelloClient FromOAuth2AccessToken(string accessToken, TrelloClientOptions options = null, HttpClient httpClient = null)
        {
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                throw new ArgumentException("You need to specify an OAuth 2.0 access token.", nameof(accessToken));
            }

            return new TrelloClient(new FixedTrelloOAuth2TokenProvider(accessToken), options, httpClient);
        }

        /// <summary>
        /// Creates a TrelloClient that automatically obtains and refreshes OAuth 2.0 access tokens for a confidential client.
        /// </summary>
        /// <param name="clientId">OAuth 2.0 client ID</param>
        /// <param name="clientSecret">OAuth 2.0 client secret</param>
        /// <param name="refreshToken">Current OAuth 2.0 refresh token</param>
        /// <param name="refreshTokenSaver">Callback that securely persists each replacement refresh token</param>
        /// <param name="options">Optional client options; if null, default options will be used</param>
        /// <param name="httpClient">Optional HTTP Client to use for token and API requests</param>
        /// <returns>A TrelloClient configured to automatically refresh OAuth 2.0 access tokens</returns>
        public static TrelloClient FromOAuth2RefreshToken(
            string clientId,
            string clientSecret,
            string refreshToken,
            TrelloOAuth2RefreshTokenSaver refreshTokenSaver,
            TrelloClientOptions options = null,
            HttpClient httpClient = null)
        {
            if (string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new ArgumentException("You need to specify an OAuth 2.0 client secret.", nameof(clientSecret));
            }

            RefreshingTrelloOAuth2TokenProvider tokenProvider = new RefreshingTrelloOAuth2TokenProvider(
                clientId,
                clientSecret,
                refreshToken,
                refreshTokenSaver,
                httpClient);
            return new TrelloClient(tokenProvider, options, httpClient);
        }

        /// <summary>
        /// Creates a TrelloClient that automatically obtains and refreshes OAuth 2.0 access tokens for a public client.
        /// </summary>
        /// <param name="clientId">OAuth 2.0 client ID</param>
        /// <param name="refreshToken">Current OAuth 2.0 refresh token</param>
        /// <param name="refreshTokenSaver">Callback that securely persists each replacement refresh token</param>
        /// <param name="options">Optional client options; if null, default options will be used</param>
        /// <param name="httpClient">Optional HTTP Client to use for token and API requests</param>
        /// <returns>A TrelloClient configured to automatically refresh OAuth 2.0 access tokens</returns>
        public static TrelloClient FromOAuth2RefreshToken(
            string clientId,
            string refreshToken,
            TrelloOAuth2RefreshTokenSaver refreshTokenSaver,
            TrelloClientOptions options = null,
            HttpClient httpClient = null)
        {
            RefreshingTrelloOAuth2TokenProvider tokenProvider = new RefreshingTrelloOAuth2TokenProvider(
                clientId,
                null,
                refreshToken,
                refreshTokenSaver,
                httpClient);
            return new TrelloClient(tokenProvider, options, httpClient);
        }

        /// <summary>
        /// Retrieves information about the token currently used by this TrelloClient instance.
        /// </summary>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>Information about the token</returns>
        public async Task<TokenInformation> GetTokenInformationAsync(CancellationToken cancellationToken = default)
        {
            if (_apiRequestController.UsesOAuth2)
            {
                throw new NotSupportedException("Trello does not expose token information through this endpoint for OAuth 2.0 access tokens.");
            }

            return await _apiRequestController.Get<TokenInformation>($"{UrlPaths.Tokens}/{_apiRequestController.Token}", cancellationToken);
        }

        /// <summary>
        /// Retrieves the inbox information (IDs) for the owner of the token used by this TrelloClient.
        /// </summary>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>The inbox information for the token owner</returns>
        [Obsolete("In June 2026 Trello Stopped working with the Inbox over API. It is unknown if this is a bug or intentional choice, but added this warning for people to be aware")]
        public async Task<TokenMemberInbox> GetTokenMemberInboxAsync(CancellationToken cancellationToken = default)
        {
            TokenMemberInformationInbox inbox = (await _apiRequestController.Get<TokenMemberInformationInbox>($"{UrlPaths.Members}/me?fields=inbox", cancellationToken));
            if (inbox.Inbox != null)
            {
                List<Label> labels = await GetLabelsOfBoardAsync(inbox.Inbox.BoardId, cancellationToken);
                inbox.Inbox.Labels = labels;
                return inbox.Inbox;
            }

            return null;
        }

        private static List<Card> OrderCards(List<Card> cards, CardsOrderBy? orderBy)
        {
            if (cards == null || cards.Count <= 1 || !orderBy.HasValue)
            {
                return cards;
            }

            switch (orderBy.Value)
            {
                case CardsOrderBy.CreateDateAsc:
                    cards.Sort((a, b) => CompareCardCreated(a, b));
                    return cards;
                case CardsOrderBy.CreateDateDesc:
                    cards.Sort((a, b) => CompareCardCreated(b, a));
                    return cards;
                case CardsOrderBy.StartDateAsc:
                    cards.Sort((a, b) => Nullable.Compare(a.Start, b.Start));
                    return cards;
                case CardsOrderBy.StartDateDesc:
                    cards.Sort((a, b) => Nullable.Compare(b.Start, a.Start));
                    return cards;
                case CardsOrderBy.DueDateAsc:
                    cards.Sort((a, b) => Nullable.Compare(a.Due, b.Due));
                    return cards;
                case CardsOrderBy.DueDateDesc:
                    cards.Sort((a, b) => Nullable.Compare(b.Due, a.Due));
                    return cards;
                case CardsOrderBy.NameAsc:
                    cards.Sort((a, b) => StringComparer.CurrentCulture.Compare(a.Name, b.Name));
                    return cards;
                case CardsOrderBy.NameDesc:
                    cards.Sort((a, b) => StringComparer.CurrentCulture.Compare(b.Name, a.Name));
                    return cards;
                default:
                    return cards;
            }
        }

        private static int CompareCardCreated(Card a, Card b)
        {
            string idA = a.Id;
            string idB = b.Id;
            if (string.IsNullOrWhiteSpace(idA))
            {
                return string.IsNullOrWhiteSpace(idB) ? 0 : -1;
            }

            if (string.IsNullOrWhiteSpace(idB))
            {
                return 1;
            }

            if (idA.Length >= 8 && idB.Length >= 8)
            {
                return string.Compare(idA, 0, idB, 0, 8, StringComparison.OrdinalIgnoreCase);
            }

            return Nullable.Compare(a.Created, b.Created);
        }

        private List<Card> FilterCards(List<Card> cards, List<CardsFilterCondition> filterConditions)
        {
            if (filterConditions == null || filterConditions.Count == 0)
            {
                return cards;
            }

            return cards.Filter(filterConditions.ToArray());
        }

        private static bool HasAdditionalParameter(List<QueryParameter> additionalParameters, string parameterName)
        {
            if (additionalParameters == null || additionalParameters.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < additionalParameters.Count; i++)
            {
                if (string.Equals(additionalParameters[i]?.Name, parameterName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
