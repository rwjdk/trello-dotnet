using System.Text.Json.Serialization;
using TrelloDotNet.Control;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// Data of a Webhook Action
    /// </summary>
    public class WebhookActionData
    {
        /// <summary>
        /// List Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.List)]
        [JsonInclude]
        public WebhookActionDataList List { get; internal set; }

        /// <summary>
        /// Board Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.Board)]
        [JsonInclude]
        public WebhookActionDataBoard Board { get; internal set; }

        /// <summary>
        /// Card Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.CardFields.Card)]
        [JsonInclude]
        public WebhookActionDataCard Card { get; internal set; }

        /// <summary>
        /// Label Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.LabelFields.Label)]
        [JsonInclude]
        public WebhookActionDataLabel Label { get; internal set; }

        /// <summary>
        /// Checklist Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.Checklist)]
        [JsonInclude]
        public WebhookActionDataChecklist Checklist { get; internal set; }

        /// <summary>
        /// CheckItem Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ChecklistFields.CheckItem)]
        [JsonInclude]
        public WebhookActionDataCheckItem CheckItem { get; internal set; }

        /// <summary>
        /// Before List
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.ListBefore)]
        [JsonInclude]
        public WebhookActionDataList ListBefore { get; internal set; }

        /// <summary>
        /// After List
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ListFields.ListAfter)]
        [JsonInclude]
        public WebhookActionDataList ListAfter { get; internal set; }

        /// <summary>
        /// Old
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Old)]
        [JsonInclude]
        public WebhookActionDataOld Old { get; internal set; }

        /// <summary>
        /// Organization Data
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.OrganizationFields.Organization)]
        [JsonInclude]
        public WebhookActionDataOrganization Organization { get; internal set; }

        /// <summary>
        /// Member
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.Member)]
        [JsonInclude]
        public WebhookActionDataMember Member { get; set; }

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

        /// <summary>
        /// BoardTarget of the Action (Only there when event is 'moveCardFromBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.BoardTarget)]
        [JsonInclude]
        public WebhookActionDataBoard BoardTarget { get; internal set; }

        /// <summary>
        /// BoardSource of the Action (Only there when event is 'moveCardToBoard')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.BoardFields.BoardSource)]
        [JsonInclude]
        public WebhookActionDataBoard BoardSource { get; internal set; }

        /// <summary>
        /// Attachment Data Object
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.AttachmentFields.Attachment)]
        [JsonInclude]
        public WebhookActionDataAttachment Attachment { get; internal set; }

        /// <summary>
        /// Plugin of the Action (Only there when event is 'enablePlugin' or 'disablePlugin')
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.PluginFields.Plugin)]
        [JsonInclude]
        public WebhookActionDataPlugin Plugin { get; internal set; }
        
        /// <summary>
        /// Text of action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Text)]
        [JsonInclude]
        public string Text { get; internal set; }

        /// <summary>
        /// Parent
        /// </summary>
        public WebhookAction Parent { get; internal set; }

        internal static WebhookActionData CreateDummy(WebhookAction.WebhookActionDummyCreationScenario webhookActionDummyCreationScenario, Card cardToSimulate, List listToSimulate, Board boardToSimulate)
        {
            WebhookActionDataList listAfter = WebhookActionDataList.CreateDummy();
            WebhookActionDataList listBefore = WebhookActionDataList.CreateDummy();
            WebhookActionDataCard card = WebhookActionDataCard.CreateDummy(cardToSimulate);
            WebhookActionDataBoard board = WebhookActionDataBoard.CreateDummy(boardToSimulate);
            WebhookActionDataMember member = WebhookActionDataMember.CreateDummy();
            WebhookActionDataCheckItem checkItem = WebhookActionDataCheckItem.CreateDummy();
            WebhookActionDataChecklist checklist = WebhookActionDataChecklist.CreateDummy();
            WebhookActionDataLabel label = WebhookActionDataLabel.CreateDummy();
            WebhookActionDataList list = WebhookActionDataList.CreateDummy(listToSimulate);

            switch (webhookActionDummyCreationScenario)
            {
                case WebhookAction.WebhookActionDummyCreationScenario.CardCreated:
                case WebhookAction.WebhookActionDummyCreationScenario.CardUpdated:
                    list = null;
                    break;
                case WebhookAction.WebhookActionDummyCreationScenario.MoveCardToList:
                case WebhookAction.WebhookActionDummyCreationScenario.MoveCardAwayFromList:
                    member = null;
                    checkItem = null;
                    checklist = null;
                    label = null;
                    list = null;
                    break;
                case WebhookAction.WebhookActionDummyCreationScenario.NoListAfter:
                    listAfter = null;
                    break;
                case WebhookAction.WebhookActionDummyCreationScenario.NoListBefore:
                    listBefore = null;
                    break;
                case WebhookAction.WebhookActionDummyCreationScenario.BoardUpdated:
                    card = null;
                    list = null;
                    break;
            }

            WebhookActionData webhookActionData = new WebhookActionData()
            {
                Card = card,
                Board = board,
                Member = member,
                CheckItem = checkItem,
                Checklist = checklist,
                Label = label,
                List = list,
                ListAfter = listAfter,
                ListBefore = listBefore,
                Old = WebhookActionDataOld.CreateDummy(),
            };
            if (webhookActionData.Member != null)
            {
                webhookActionData.Member.Parent = webhookActionData;
            }

            if (webhookActionData.Card != null)
            {
                webhookActionData.Card.Parent = webhookActionData;
            }

            if (webhookActionData.Board != null)
            {
                webhookActionData.Board.Parent = webhookActionData;
            }

            if (webhookActionData.Checklist != null)
            {
                webhookActionData.Checklist.Parent = webhookActionData;
            }

            if (webhookActionData.ListBefore != null)
            {
                webhookActionData.ListBefore.Parent = webhookActionData;
            }

            if (webhookActionData.ListAfter != null)
            {
                webhookActionData.ListAfter.Parent = webhookActionData;
            }

            if (webhookActionData.List != null)
            {
                webhookActionData.List.Parent = webhookActionData;
            }

            return webhookActionData;
        }
    }
}



