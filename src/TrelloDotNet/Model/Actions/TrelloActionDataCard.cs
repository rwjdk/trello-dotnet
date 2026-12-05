using System.Collections.Generic;
using System;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Actions
{
    /// <summary>
    /// Represent a Card on an Action
    /// </summary>
    public class TrelloActionDataCard
    {
        /// <summary>
        /// Id of the card
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the card
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// Id of the card in short form (only unique to the specific board)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.IdShort)]
        [JsonInclude]
        public int IdShort { get; internal set; }

        /// <summary>
        /// The short-link of the card
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.ShortLink)]
        [JsonInclude]
        public string ShortLink { get; internal set; }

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
    }
}




