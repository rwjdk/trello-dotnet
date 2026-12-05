using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Actions
{
    /// <summary>
    /// Collection of Old values of the Action Data
    /// </summary>
    public class TrelloActionDataOld
    {
        /// <summary>
        /// due
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Due)]
        [JsonInclude]
        public DateTimeOffset? Due { get; internal set; }

        /// <summary>
        /// dueComplete
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.DueComplete)]
        [JsonInclude]
        public bool? DueComplete { get; internal set; }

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
        [JsonPropertyName(Constants.TrelloIds.ActionFields.LocationName)]
        [JsonInclude]
        public string LocationName { get; internal set; }

        /// <summary>
        /// address
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Address)]
        [JsonInclude]
        public string Address { get; internal set; }

        /// <summary>
        /// name
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// desc
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Desc)]
        [JsonInclude]
        public string Description { get; internal set; }

        /// <summary>
        /// idList
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.IdList)]
        [JsonInclude]
        public string ListId { get; internal set; }

        /// <summary>
        /// pos
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.Pos)]
        [JsonInclude]
        public decimal? Position { get; internal set; }

        /// <summary>
        /// dueReminder
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.DueReminder)]
        [JsonInclude]
        public int? DueReminder { get; internal set; }

        /// <summary>
        /// coordinates
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Coordinates)]
        [JsonInclude]
        public Coordinates Coordinates { get; internal set; }

        /// <summary>
        /// cover
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Cover)]
        [JsonInclude]
        public CardCover Cover { get; internal set; }

        /// <summary>
        /// Id of the image attachment of this card to use as its cover
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.IdAttachmentCover)]
        [JsonInclude]
        public string AttachmentCover { get; internal set; }

        /// <summary>
        /// Display Name of the Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.DisplayName)]
        [JsonInclude]
        public string DisplayName { get; internal set; }

        /// <summary>
        /// Website of the Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Website)]
        [JsonInclude]
        public string Website { get; internal set; }

        /// <summary>
        /// Text of Comment
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Text)]
        [JsonInclude]
        public string Text { get; internal set; }
    }
}




