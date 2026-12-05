using System;
using System.Linq;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Options
{
    /// <summary>
    /// Represent what Board-fields to include
    /// </summary>
    public class BoardFields
    {
        /// <summary>
        /// Fields to include
        /// </summary>
        internal string[] Fields { get; }

        internal static readonly BoardFields MappedFields = new BoardFields(
            Constants.TrelloIds.BoardFields.Name,
            Constants.TrelloIds.BoardFields.Desc,
            Constants.TrelloIds.BoardFields.Url,
            Constants.TrelloIds.BoardFields.ShortUrl,
            Constants.TrelloIds.BoardFields.Closed,
            Constants.TrelloIds.OrganizationFields.IdOrganization,
            Constants.TrelloIds.BoardFields.IdEnterprise,
            Constants.TrelloIds.BoardFields.Pinned,
            Constants.TrelloIds.BoardFields.Prefs,
            Constants.TrelloIds.BoardFields.Subscribed);

        /// <summary>
        /// Include all fields 
        /// </summary>
        public static BoardFields All => new BoardFields("all");

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fields">'all' or any of these: https://developer.atlassian.com/cloud/trello/guides/rest-api/object-definitions/#board-object</param>
        public BoardFields(params string[] fields)
        {
            Fields = fields;
            //Empty
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="fields"></param>
        /// <exception cref="ArgumentOutOfRangeException">If unknown type</exception>
        public BoardFields(params BoardFieldsType[] fields)
        {
            Fields = fields.Select(x => x.GetJsonPropertyName()).ToArray();
        }
    }
}