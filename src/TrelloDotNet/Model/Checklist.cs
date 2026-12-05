using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

// ReSharper disable UnusedMember.Global

namespace TrelloDotNet.Model
{
    /// <summary>
    /// Represent a Card Checklist
    /// </summary>
    [DebuggerDisplay("{Name} (Id: {Id})")]
    public class Checklist
    {
        /// <summary>
        /// Id of the checklist
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Checklist
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.Name)]
        [QueryParameter]
        public string Name { get; set; }

        /// <summary>
        /// Id of the Card the checklist is on
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.IdCard)]
        [JsonInclude]
        public string CardId { get; internal set; }

        /// <summary>
        /// The position of the Checklist on the card
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.Pos)]
        [QueryParameter]
        public decimal Position { get; set; }

        /// <summary>
        /// The items of the Checklist
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.CheckItems)]
        public List<ChecklistItem> Items { get; set; }

        /// <summary>
        /// The named position of the Checklist: Top or Bottom
        /// </summary>
        [JsonIgnore]
        public NamedPosition? NamedPosition { internal get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the Checklist</param>
        /// <param name="items">The items you wish on a new checklist</param>
        public Checklist(string name, List<ChecklistItem> items = null)
        {
            Name = name;
            Items = items;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public Checklist()
        {
            //Serialization
        }
    }
}





