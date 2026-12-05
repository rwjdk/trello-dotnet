using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using TrelloDotNet.Model.Options.GetBoardOptions;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Board of the Webhook Action Data
    /// </summary>
    public class WebhookActionDataBoard
    {
        /// <summary>
        /// Id of the Board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// Short Version of Id for the Board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.ShortLink)]
        [JsonInclude]
        public string ShortLink { get; internal set; }

        /// <summary>
        /// Get the Full Board Object
        ///  </summary>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>The Board</returns>
        public async Task<Board> GetAsync(CancellationToken cancellationToken = default)
        {
            return await Parent.Parent.TrelloClient.GetBoardAsync(Id, cancellationToken);
        }

        /// <summary>
        /// Get the Full Board Object
        ///  </summary>
        /// <param name="options">Options</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>The Board</returns>
        public async Task<Board> GetAsync(GetBoardOptions options, CancellationToken cancellationToken = default)
        {
            if (options == null)
            {
                return await GetAsync(cancellationToken);
            }

            return await Parent.Parent.TrelloClient.GetBoardAsync(Id, options, cancellationToken);
        }

        /// <summary>
        /// Parent
        /// </summary>
        public WebhookActionData Parent { get; internal set; }

        internal static WebhookActionDataBoard CreateDummy(Board boardToSimulate)
        {
            if (boardToSimulate != null)
            {
                return new WebhookActionDataBoard()
                {
                    Id = boardToSimulate.Id,
                    Name = boardToSimulate.Name,
                    ShortLink = boardToSimulate.ShortUrl
                };
            }

            return new WebhookActionDataBoard()
            {
                Id = "63d128787441d05619f44dbe",
                Name = "MyBoard",
                ShortLink = "https://myUrl.com"
            };
        }
    }
}






