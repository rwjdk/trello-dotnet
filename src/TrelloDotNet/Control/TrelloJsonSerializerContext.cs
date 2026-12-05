using System.Collections.Generic;
using System.Text.Json.Serialization;
using TrelloDotNet.Model;
using TrelloDotNet.Model.Actions;
using TrelloDotNet.Model.Batch;
using TrelloDotNet.Model.Search;
using TrelloDotNet.Model.Webhook;

namespace TrelloDotNet.Control
{
    internal sealed class CommentTextPayload
    {
        [JsonPropertyName("text")]
        public string Text { get; set; }
    }

    [JsonSerializable(typeof(string))]
    [JsonSerializable(typeof(Dictionary<string, string>))]
    [JsonSerializable(typeof(CommentTextPayload))]
    [JsonSerializable(typeof(Attachment))]
    [JsonSerializable(typeof(List<Attachment>))]
    [JsonSerializable(typeof(Board))]
    [JsonSerializable(typeof(List<Board>))]
    [JsonSerializable(typeof(Card))]
    [JsonSerializable(typeof(List<Card>))]
    [JsonSerializable(typeof(CardCover))]
    [JsonSerializable(typeof(Checklist))]
    [JsonSerializable(typeof(List<Checklist>))]
    [JsonSerializable(typeof(ChecklistItem))]
    [JsonSerializable(typeof(CommentReaction))]
    [JsonSerializable(typeof(List<CommentReaction>))]
    [JsonSerializable(typeof(CustomField))]
    [JsonSerializable(typeof(List<CustomField>))]
    [JsonSerializable(typeof(CustomFieldItem))]
    [JsonSerializable(typeof(List<CustomFieldItem>))]
    [JsonSerializable(typeof(EmojiResponse))]
    [JsonSerializable(typeof(Label))]
    [JsonSerializable(typeof(List<Label>))]
    [JsonSerializable(typeof(List))]
    [JsonSerializable(typeof(List<List>))]
    [JsonSerializable(typeof(List<List<List>>))]
    [JsonSerializable(typeof(Member))]
    [JsonSerializable(typeof(List<Member>))]
    [JsonSerializable(typeof(Membership))]
    [JsonSerializable(typeof(List<Membership>))]
    [JsonSerializable(typeof(Organization))]
    [JsonSerializable(typeof(List<Organization>))]
    [JsonSerializable(typeof(Plugin))]
    [JsonSerializable(typeof(List<Plugin>))]
    [JsonSerializable(typeof(PluginData))]
    [JsonSerializable(typeof(List<PluginData>))]
    [JsonSerializable(typeof(Reaction))]
    [JsonSerializable(typeof(SearchResult))]
    [JsonSerializable(typeof(Sticker))]
    [JsonSerializable(typeof(List<Sticker>))]
    [JsonSerializable(typeof(TokenInformation))]
    [JsonSerializable(typeof(TrelloAction))]
    [JsonSerializable(typeof(List<TrelloAction>))]
    [JsonSerializable(typeof(TrelloOAuth2TokenResponse))]
    [JsonSerializable(typeof(TrelloPlanInformation))]
    [JsonSerializable(typeof(TrelloDotNet.Model.Webhook.Webhook))]
    [JsonSerializable(typeof(List<TrelloDotNet.Model.Webhook.Webhook>))]
    [JsonSerializable(typeof(BatchResultForUrl))]
    [JsonSerializable(typeof(List<BatchResultForUrl>))]
    [JsonSerializable(typeof(WebhookNotification))]
    [JsonSerializable(typeof(WebhookNotificationBoard))]
    [JsonSerializable(typeof(WebhookNotificationCard))]
    [JsonSerializable(typeof(WebhookNotificationList))]
    [JsonSerializable(typeof(WebhookNotificationMember))]
    internal partial class TrelloJsonSerializerContext : JsonSerializerContext
    {
    }
}
