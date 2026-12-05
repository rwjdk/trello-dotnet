using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Label of the Webhook Action Data
    /// </summary>
    public class WebhookActionDataLabel
    {
        /// <summary>
        /// Label Id
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Label Name
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// Color of Label
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ColorFields.Color)]
        [JsonInclude]
        public string Color { get; internal set; }

        internal static WebhookActionDataLabel CreateDummy()
        {
            return new WebhookActionDataLabel()
            {
                Id = "63d1239e857afaa8b003c633",
                Name = "MyLabel",
                Color = "red",
            };
        }
    }
}






