using System.Collections.Generic;
using System;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Threading;
using TrelloDotNet.Model.Options.GetCardOptions;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Card of the Webhook Action Data
    /// </summary>
    public class WebhookActionDataCard
    {
        /// <summary>
        /// List Id
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// List Name
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// pos
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.Pos)]
        [JsonInclude]
        public decimal? Position { get; internal set; }

        /// <summary>
        /// If the Card is completed
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.DueComplete)]
        [JsonInclude]
        public bool? DueComplete { get; internal set; }

        /// <summary>
        /// due
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Due)]
        [JsonInclude]
        public DateTimeOffset? Due { get; internal set; }

        /// <summary>
        /// start
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Start)]
        [JsonInclude]
        public DateTimeOffset? Start { get; internal set; }

        /// <summary>
        /// idLabels
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.IdLabels)]
        [JsonInclude]
        public List<string> Labels { get; internal set; }

        /// <summary>
        /// locationName
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.LocationName)]
        [JsonInclude]
        public string LocationName { get; internal set; }

        /// <summary>
        /// address
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Address)]
        [JsonInclude]
        public string Address { get; internal set; }

        /// <summary>
        /// desc
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Desc)]
        [JsonInclude]
        public string Description { get; internal set; }

        /// <summary>
        /// idList
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.IdList)]
        [JsonInclude]
        public string ListId { get; internal set; }

        /// <summary>
        /// dueReminder
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.DueReminder)]
        [JsonInclude]
        public int? DueReminder { get; internal set; }

        /// <summary>
        /// coordinates
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Coordinates)]
        [JsonInclude]
        public Coordinates Coordinates { get; internal set; }

        /// <summary>
        /// cover
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Cover)]
        [JsonInclude]
        public CardCover Cover { get; internal set; }

        /// <summary>
        /// Get the Full Card Object
        /// </summary>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>The Card</returns>
        public async Task<Card> GetAsync(CancellationToken cancellationToken = default)
        {
            return await Parent.Parent.TrelloClient.GetCardAsync(Id, cancellationToken);
        }

        /// <summary>
        /// Get the Full Card Object
        /// </summary>
        /// <param name="options">Options</param>
        /// <param name="cancellationToken">Cancellation Token</param>
        /// <returns>The Card</returns>
        public async Task<Card> GetAsync(GetCardOptions options, CancellationToken cancellationToken = default)
        {
            if (options == null)
            {
                return await GetAsync(cancellationToken);
            }

            return await Parent.Parent.TrelloClient.GetCardAsync(Id, options, cancellationToken);
        }

        /// <summary>
        /// Parent
        /// </summary>
        public WebhookActionData Parent { get; internal set; }

        internal static WebhookActionDataCard CreateDummy(Card cardToSimulate)
        {
            if (cardToSimulate != null)
            {
                return new WebhookActionDataCard()
                {
                    Id = cardToSimulate.Id,
                    DueComplete = cardToSimulate.DueComplete,
                    Name = cardToSimulate.Name,
                    Position = cardToSimulate.Position
                };
            }

            return new WebhookActionDataCard()
            {
                Id = "63d128787441d05619f44dbe",
                DueComplete = true,
                Name = "MyCard",
                Position = 1
            };
        }
    }
}






