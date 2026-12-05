using System;
using System.Text;
using System.Text.Json.Serialization;

namespace TrelloDotNet.Model.Webhook
{
    /// <summary>
    /// The Action of the Webhook
    /// </summary>
    public class WebhookAction
    {
        /// <summary>
        /// Id of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.WebhookFields.Id)]
        [JsonInclude]
        public string Id { get; internal set; }

        /// <summary>
        /// The Id of the Member (User) that did the action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.MemberFields.IdMemberCreator)]
        [JsonInclude]
        public string MemberCreatorId { get; internal set; }

        /// <summary>
        /// Type of the Action (example Update of a Card)
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Type)]
        [JsonInclude]
        public string Type { get; internal set; }

        /// <summary>
        /// Date of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Date)]
        [JsonInclude]
        public DateTimeOffset Date { get; internal set; }

        /// <summary>
        /// The Id of the Member (User) that did the action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.MemberCreator)]
        [JsonInclude]
        public Member MemberCreator { get; internal set; }

        /// <summary>
        /// Data about the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Data)]
        [JsonInclude]
        public WebhookActionData Data { get; internal set; }

        /// <summary>
        /// Display of the Action
        /// </summary>
        [JsonPropertyName(Constants.TrelloIds.ActionFields.Display)]
        [JsonInclude]
        public WebhookActionDisplay Display { get; internal set; }

        /// <summary>
        /// Trello Client
        /// </summary>
        public TrelloClient TrelloClient { get; internal set; }

        internal static WebhookAction CreateDummy(string type)
        {
            return new WebhookAction
            {
                Type = type,
            };
        }

        internal static WebhookAction CreateDummy(TrelloClient trelloClient, WebhookActionDummyCreationScenario scenario, Board boardToSimulate = null, List listToSimulate = null, Card cardToSimulate = null)
        {
            WebhookAction webhookAction = new WebhookAction()
            {
                TrelloClient = trelloClient,
                Data = WebhookActionData.CreateDummy(scenario, cardToSimulate, listToSimulate, boardToSimulate),
                Date = new DateTimeOffset(new DateTime(2000, 12, 1)),
                Display = WebhookActionDisplay.CreateDummy(scenario),
                Id = "63d128787441d05619f44dbe",
                MemberCreator = Member.CreateDummy(),
                MemberCreatorId = "63d1239e857afaa8b003c633",
                Type = GetTypeFromScenario(scenario),
            };
            webhookAction.Data.Parent = webhookAction;
            return webhookAction;
        }

        private static string GetTypeFromScenario(WebhookActionDummyCreationScenario scenario)
        {
            switch (scenario)
            {
                case WebhookActionDummyCreationScenario.CardCreated:
                    return WebhookActionTypes.CreateCard;
                case WebhookActionDummyCreationScenario.CardEmailed:
                    return WebhookActionTypes.EmailCard;
                case WebhookActionDummyCreationScenario.CheckItemStateUpdated:
                    return WebhookActionTypes.UpdateCheckItemStateOnCard;
                case WebhookActionDummyCreationScenario.CardMovedToBoard:
                    return WebhookActionTypes.MoveCardToBoard;
                case WebhookActionDummyCreationScenario.LabelAddedToCard:
                    return WebhookActionTypes.AddLabelToCard;
                case WebhookActionDummyCreationScenario.MemberAddedToCard:
                    return WebhookActionTypes.AddMemberToCard;
                case WebhookActionDummyCreationScenario.LabelRemovedFromCard:
                    return WebhookActionTypes.RemoveLabelFromCard;
                case WebhookActionDummyCreationScenario.MemberRemovedFromCard:
                    return WebhookActionTypes.RemoveMemberFromCard;
                case WebhookActionDummyCreationScenario.BoardUpdated:
                    return WebhookActionTypes.UpdateBoard;
                case WebhookActionDummyCreationScenario.ListUpdated:
                    return WebhookActionTypes.UpdateList;
            }

            return WebhookActionTypes.UpdateCard;
        }

        internal enum WebhookActionDummyCreationScenario
        {
            MoveCardToList,
            NoListAfter,
            NoListBefore,
            CardCreated,
            CardEmailed,
            CardMovedToBoard,
            CardUpdated,
            LabelAddedToCard,
            MemberAddedToCard,
            LabelRemovedFromCard,
            MemberRemovedFromCard,
            BoardUpdated,
            ListUpdated,
            MoveCardAwayFromList,
            CheckItemStateUpdated
        }

        internal string SummarizeEvent()
        {
            StringBuilder context = new StringBuilder();
            context.AppendLine();
            context.AppendLine("Event-Context:");
            context.AppendLine($"- Type: '{Type}'");
            context.AppendLine($"- TranslationKey: '{Display?.TranslationKey}'");
            if (Data?.Board != null)
            {
                context.AppendLine($"- Data > Board: '{Data.Board.Id} - {Data.Board.Name}'");
            }

            if (Data?.List != null)
            {
                context.AppendLine($"- Data > List: '{Data.List.Id} - {Data?.List.Name}'");
            }

            if (Data?.Card != null)
            {
                context.AppendLine($"- Data > Card: '{Data.Card.Id} - {Data.Card.Name}'");
            }

            return context.ToString();
        }
    }
}





