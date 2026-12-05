using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Actions
{
    /// <summary>
    /// Represent a Board on an Action
    /// </summary>
    public class TrelloActionDataBoard
    {
        /// <summary>
        /// Id of the Board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// The short-link of the Board
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.ShortLink)]
        [JsonInclude]
        public string ShortLink { get; internal set; }
    }
}




