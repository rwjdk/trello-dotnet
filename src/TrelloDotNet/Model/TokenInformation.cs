using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model
{
    /// <summary>
    /// Represent information about a Token
    /// </summary>
    [DebuggerDisplay("{Identifier} (Id: {Id})")]
    public class TokenInformation
    {
        /// <summary>
        /// Id of the Token use in the TrelloClient
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.TokenFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// The Identifier of the Trello Application the token belong to
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.TokenFields.Identifier)]
        [JsonInclude]
        public string Identifier { get; internal set; }

        /// <summary>
        /// The Date the Token was created
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.TokenFields.DateCreated)]
        [JsonInclude]
        public DateTimeOffset? Created { get; internal set; }

        /// <summary>
        /// The Date the Token will expire
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.TokenFields.DateExpires)]
        [JsonInclude]
        public DateTimeOffset? Expires { get; internal set; }

        /// <summary>
        /// The Id of the Member (User) the Token belong to
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.IdMember)]
        [JsonInclude]
        public string MemberId { get; internal set; }

        /// <summary>
        /// The Id of the Member (User) the Token belong to
        /// </summary>
        [JsonInclude]
        [JsonPropertyName(Constants.TrelloIds.TokenFields.Permissions)]
        public List<TokenInformationPermission> Permissions { get; internal set; }
    }
}





