using System;
using System.Linq;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Options
{
    /// <summary>
    /// Represent Card-Fields to include
    /// </summary>
    public class CardFields
    {
        /// <summary>
        /// Fields to include
        /// </summary>
        internal string[] Fields { get; set; }

        /// <summary>
        /// The default Fields the API return if not specified
        /// </summary>
        internal static CardFields DefaultFields => new CardFields(
            CardFieldsType.DueComplete,
            CardFieldsType.Closed,
            CardFieldsType.Description,
            CardFieldsType.BoardId,
            CardFieldsType.ChecklistIds,
            CardFieldsType.ListId,
            CardFieldsType.MemberIds,
            CardFieldsType.LabelIds,
            CardFieldsType.Labels,
            CardFieldsType.IdShort,
            CardFieldsType.MembersVotedIds,
            CardFieldsType.AttachmentCover,
            CardFieldsType.Name,
            CardFieldsType.ShortUrl,
            CardFieldsType.Url,
            CardFieldsType.Start,
            CardFieldsType.Cover,
            CardFieldsType.Due,
            CardFieldsType.IsTemplate,
            CardFieldsType.Position,
            CardFieldsType.Subscribed,
            CardFieldsType.LastActivity);

        internal static readonly CardFields MappedFields = new CardFields(
            Constants.TrelloIds.CardFields.Closed,
            Constants.TrelloIds.CardFields.DateLastActivity,
            Constants.TrelloIds.CardFields.Desc,
            Constants.TrelloIds.CardFields.Due,
            Constants.TrelloIds.CardFields.DueComplete,
            Constants.TrelloIds.CardFields.IdAttachmentCover,
            Constants.TrelloIds.BoardFields.IdBoard,
            Constants.TrelloIds.CardFields.IdChecklists,
            Constants.TrelloIds.CardFields.IdLabels,
            Constants.TrelloIds.ListFields.IdList,
            Constants.TrelloIds.CardFields.IdMembers,
            Constants.TrelloIds.CardFields.IdMembersVoted,
            Constants.TrelloIds.CardFields.IdShort,
            Constants.TrelloIds.CardFields.IsTemplate,
            Constants.TrelloIds.LabelFields.Labels,
            Constants.TrelloIds.CardFields.Name,
            Constants.TrelloIds.ListFields.Pos,
            Constants.TrelloIds.CardFields.ShortUrl,
            Constants.TrelloIds.CardFields.Start,
            Constants.TrelloIds.CardFields.Subscribed,
            Constants.TrelloIds.CardFields.Url,
            Constants.TrelloIds.CardFields.Cover,
            Constants.TrelloIds.CardFields.CardRole,
            Constants.TrelloIds.CardFields.MirrorSourceId);

        /// <summary>
        /// All Fields
        /// </summary>
        public static CardFields All => new CardFields("all");

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fields">The card-fields to include ('all' or see list of fields here: https://developer.atlassian.com/cloud/trello/guides/rest-api/object-definitions/#card-object)</param>
        public CardFields(params string[] fields)
        {
            Fields = fields;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fields">Type of Field to include</param>
        public CardFields(params CardFieldsType[] fields)
        {
            Fields = fields.Select(x => x.GetJsonPropertyName()).ToArray();
        }

        internal void AddIfMissing(CardFieldsType field)
        {
            AddIfMissing(field.GetJsonPropertyName());
        }

        internal void AddIfMissing(string propertyName)
        {
            if (Array.IndexOf(Fields, propertyName) >= 0)
            {
                return;
            }

            string[] updated = new string[Fields.Length + 1];
            Array.Copy(Fields, updated, Fields.Length);
            updated[Fields.Length] = propertyName;
            Fields = updated;
        }
    }
}