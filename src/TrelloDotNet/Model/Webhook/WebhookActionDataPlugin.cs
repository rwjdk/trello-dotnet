using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Plugin Data
    /// </summary>
    public class WebhookActionDataPlugin
    {
        /// <summary>
        /// Id of the Plugin 
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }
    }
}





