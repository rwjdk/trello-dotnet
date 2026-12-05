using System.Text.Json.Serialization;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Actions
{
    /// <summary>
    /// Represent comment Action Data
    /// </summary>
    public class TrelloActionData
    {
        /// <summary>
        /// Text of the comment
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Text)]
        [QueryParameter]
        public string Text { get; set; }

        /// <summary>
        /// Simplified Card of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Card)]
        [JsonInclude]
        public TrelloActionDataCard Card { get; internal set; }

        /// <summary>
        /// Simplified Board of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.Board)]
        [JsonInclude]
        public TrelloActionDataBoard Board { get; internal set; }

        /// <summary>
        /// BoardTarget of the Action (Only there when event is 'moveCardFromBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.BoardTarget)]
        [JsonInclude]
        public TrelloActionDataBoard BoardTarget { get; internal set; }

        /// <summary>
        /// BoardSource of the Action (Only there when event is 'moveCardToBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.BoardSource)]
        [JsonInclude]
        public TrelloActionDataBoard BoardSource { get; internal set; }

        /// <summary>
        /// Plugin of the Action (Only there when event is 'enablePlugin' or 'disablePlugin')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Plugin)]
        [JsonInclude]
        public TrelloActionDataPlugin Plugin { get; internal set; }

        /// <summary>
        /// Simplified List of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.List)]
        [JsonInclude]
        public TrelloActionDataList List { get; internal set; }

        /// <summary>
        /// Simplified ListBefore of the Action (present on card moved to new List)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.ListBefore)]
        [JsonInclude]
        public TrelloActionDataList ListBefore { get; internal set; }

        /// <summary>
        /// Simplified ListAfter of the Action (present on card moved to new List)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.ListAfter)]
        [JsonInclude]
        public TrelloActionDataList ListAfter { get; internal set; }

        /// <summary>
        /// Checklist Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.Checklist)]
        [JsonInclude]
        public TrelloActionDataChecklist Checklist { get; internal set; }

        /// <summary>
        /// CheckItem Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.CheckItem)]
        [JsonInclude]
        public TrelloActionDataCheckItem CheckItem { get; internal set; }

        /// <summary>
        /// Member Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.Member)]
        [JsonInclude]
        public TrelloActionDataMember Member { get; internal set; }

        /// <summary>
        /// Attachment Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.AttachmentFields.Attachment)]
        [JsonInclude]
        public TrelloActionDataAttachment Attachment { get; internal set; }

        /// <summary>
        /// Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Organization)]
        [JsonInclude]
        public TrelloActionDataOrganization Organization { get; internal set; }

        /// <summary>
        /// Old Data
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Old)]
        [JsonInclude]
        public TrelloActionDataOld Old { get; internal set; }

        /// <summary>
        /// The Type of added member (Only there when event is 'addMemberToBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.MemberType)]
        [JsonInclude]
        [JsonConverter(typeof(EnumViaJsonPropertyConverter<MembershipType>))]
        public MembershipType MemberType { get; internal set; }

        /// <summary>
        /// The Id of an Added Member (Only there when event is 'addMemberToBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.IdMemberAdded)]
        [JsonInclude]
        public string MemberIdAdded { get; internal set; }
    }
}



