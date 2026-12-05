using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model
{
    /// <summary>
    /// Represent an Organization (also known as a Workspace)
    /// </summary>
    [DebuggerDisplay("{DisplayName} ({Id})")]
    public class Organization
    {
        /// <summary>
        /// Id of the Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Organization (Please Note: This name need lowercase and need to be Unique among all Trello users worldwide. If provided is not unique during add, API will make it unique). If non is provided one will be generated (in update, it needs to be unique)
        /// </summary>
        /// <remarks>
        /// At least 3 lowercase letters, underscores, and numbers
        /// </remarks>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Name)]
        [QueryParameter]
        public string Name { get; set; }

        /// <summary>
        /// Display Name of the Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.DisplayName)]
        [QueryParameter]
        public string DisplayName { get; set; }

        /// <summary>
        /// Description of the Organization (Optional)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Desc)]
        [QueryParameter]
        public string Description { get; set; }

        /// <summary>
        /// URL of the Organization
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Url)]
        [JsonInclude]
        public string Url { get; internal set; }

        /// <summary>
        /// Website of the Organization (optional)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Website)]
        [QueryParameter]
        public string Website { get; set; }

        /// <summary>
        /// Memberships of the Workspace
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.Memberships)]
        [JsonInclude]
        public List<Membership> Memberships { get; internal set; }

        /// <summary>
        /// Id of Boards Linked to the Workspace
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.IdBoards)]
        [JsonInclude]
        public List<string> BoardIds { get; internal set; }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="displayName">Display Name</param>
        public Organization(string displayName)
        {
            DisplayName = displayName;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public Organization()
        {
            //Serialization
        }
    }
}





