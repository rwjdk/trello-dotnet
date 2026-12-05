using System.Diagnostics;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model
{
    /// <summary>
    /// Represent a Plugin
    /// </summary>
    [DebuggerDisplay("{Name} (Id: {Id})")]
    public class Plugin
    {
        /// <summary>
        /// Id of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// Name of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Name)]
        [JsonInclude]
        public string Name { get; internal set; }

        /// <summary>
        /// The ID of the Workspace that Own the Add-on
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.IdOrganizationOwner)]
        [JsonInclude]
        public string OrganizationOwnerId { get; internal set; }

        /// <summary>
        /// The Author of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Author)]
        [JsonInclude]
        public string Author { get; internal set; }

        /// <summary>
        /// The iFrameUrl of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.IframeConnectorUrl)]
        [JsonInclude]
        public string IframeConnectorUrl { get; internal set; }

        /// <summary>
        /// The Capabilities the Plugin have registered
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Capabilities)]
        [JsonInclude]
        public string[] Capabilities { get; internal set; }

        /// <summary>
        /// The Categories the Plugin is listed under
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Categories)]
        [JsonInclude]
        public string[] Categories { get; internal set; }

        /// <summary>
        /// The Privacy URL of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.PrivacyUrl)]
        [JsonInclude]
        public string PrivacyUrl { get; internal set; }

        /// <summary>
        /// Is the Plugin Public (In PowerUps Marketplace) or not
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Public)]
        [JsonInclude]
        public bool Public { get; internal set; }


        /// <summary>
        /// The Support Email of the Plugin
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.SupportEmail)]
        [JsonInclude]
        public string SupportEmail { get; internal set; }
    }
}





