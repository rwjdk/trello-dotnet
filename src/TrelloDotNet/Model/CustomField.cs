using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model
{
    /// <summary>
    /// Represent the metadata of a CustomField
    /// </summary>
    [DebuggerDisplay("{Name} - '{Type}' (Id: {Id})")]
    public class CustomField
    {
        /// <summary>
        /// Id of the CustomField
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CustomFieldFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the CustomField
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CustomFieldFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// The position of the Custom Field
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.Pos)]
        [JsonInclude]
        public decimal Position { get; internal set; }

        /// <summary>
        /// The Type of the Custom Field (Checkbox, Date, List, Number or Text)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Type)]
        [JsonInclude]
        [JsonConverter(typeof(EnumViaJsonPropertyConverter<CustomFieldType>))]
        public CustomFieldType Type { get; internal set; }

        /// <summary>
        /// When the Custom Field was created [stored in UTC]
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? Created => IdToCreatedHelper.GetCreatedFromId(Id);

        /// <summary>
        /// Id of the type the item is linked to (Card, Board or Member)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.TokenFields.IdModel)]
        [JsonInclude]
        public string ModelId { get; internal set; }

        /// <summary>
        /// The type the ModelId (Card, Board or Member)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CustomFieldFields.ModelType)]
        [JsonInclude]
        public string ModelType { get; internal set; }

        /// <summary>
        /// FieldGroup (From Trello Docs (https://developer.atlassian.com/cloud/trello/guides/rest-api/getting-started-with-custom-fields/): In order for us to accommodate grouping field values across boards, we needed a way to determine whether "different" custom fields should be considered the "same". We have proposed a "matching" logic relies on a generating a unique hash property on the CustomField entity named fieldGroup. The hash (SHA256) is composed of the following custom field entity properties name, and type. The hash is generated when a field is created and re-generated when the field is updated. By comparing the hashes of two fields, we can roughly determine whether the fields are similar enough that we would consider them the same.)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CustomFieldFields.FieldGroup)]
        [JsonInclude]
        public string FieldGroup { get; internal set; }

        /// <summary>
        /// The Display Options of the Custom Field
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Display)]
        [JsonInclude]
        public CustomFieldDisplay Display { get; internal set; }

        /// <summary>
        /// If the Field Is Suggested (Not documented in docs what this represents :-( )
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CustomFieldFields.IsSuggestedField)]
        [JsonInclude]
        public bool IsSuggestedField { get; internal set; }

        /// <summary>
        /// Options of the Custom field (Only present for Custom Fields of Type 'List')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.SearchFields.Options)]
        [JsonInclude]
        public List<CustomFieldOption> Options { get; internal set; }
    }
}





