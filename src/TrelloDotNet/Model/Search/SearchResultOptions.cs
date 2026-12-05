using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Search
{
    /// <summary>
    /// The Options used to conduct a search
    /// </summary>
    public class SearchResultOptions
    {
        /// <summary>
        /// The Search-terms used in the search
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.SearchFields.Terms)]
        [JsonInclude]
        public List<SearchResultOptionsTerms> Terms { get; internal set; }

        /// <summary>
        /// The different types of things that was searched (Boards, Cards, and/or Organizations)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.SearchFields.ModelTypes)]
        [JsonInclude]
        public List<string> ModelTypes { get; internal set; }

        /// <summary>
        /// If the search was partial search term matching
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.SearchFields.Partial)]
        [JsonInclude]
        public bool Partial { get; internal set; }
    }
}



