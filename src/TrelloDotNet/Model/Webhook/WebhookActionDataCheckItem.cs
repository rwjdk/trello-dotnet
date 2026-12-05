using System.Text.Json.Serialization;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Action Data about CheckItems
    /// </summary>
    public class WebhookActionDataCheckItem
    {
        /// <summary>
        /// Id of the Item 
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Item
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// State of the item (incomplete or complete)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.State)]
        [JsonInclude]
        [JsonConverter(typeof(EnumViaJsonPropertyConverter<ChecklistItemState>))]
        public ChecklistItemState State { get; internal set; }

        internal static WebhookActionDataCheckItem CreateDummy()
        {
            return new WebhookActionDataCheckItem()
            {
                Id = "63d1239e857afaa8b003c633",
                Name = "MyItem",
                State = ChecklistItemState.Incomplete
            };
        }
    }
}





