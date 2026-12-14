using TrelloDotNet.Model;
using TrelloDotNet.Model.Options;
using TrelloDotNet.Model.Options.GetCardOptions;

namespace TrelloDotNet.Tests.IntegrationTests;

[Collection(nameof(CardFilterCollection))]
public class CardsConditionDueDateTests(CardFilterFixture fixture) : TestBase(fixture.TrelloClient)
{
    private readonly Board _board = fixture.Board!;
#pragma warning disable xUnit2013 // Do not use equality check to check for collection size.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task DueFilter(bool includeCardsThatAreMarkedAsComplete)
    {
        var (card1, card2, card3) = fixture.Cards;

        // ReSharper disable once JoinDeclarationAndInitializer
        List<Card> cards;
        TestSnapshotHandler.BeginSnapshot();
        CardFields cardFields = new CardFields(CardFieldsType.Name, CardFieldsType.Due, CardFieldsType.DueComplete);
        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.AnyOfThese, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.AnyOfThese, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card2.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(2, cards.Count);
        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.Equal, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.Equal, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card2.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(0, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.NotEqual, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(2, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.NotEqual, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card2.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.Between, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card3.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(3, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.NotBetween, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card2.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.DoNotHaveAnyValue, includeCardsThatAreMarkedAsComplete)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(0, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.HasAnyValue, includeCardsThatAreMarkedAsComplete)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(3, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.GreaterThan, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(2, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.GreaterThanOrEqual, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(3, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.LessThan, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(0, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.LessThanOrEqual, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);

        //*********************************************************
        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.NoneOfThese, includeCardsThatAreMarkedAsComplete, card1.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(2, cards.Count);

        cards = await TrelloClient.GetCardsOnBoardAsync(_board.Id, new GetCardOptions
        {
            CardFields = cardFields,
            FilterConditions = [CardsFilterCondition.Due(CardsConditionDate.NoneOfThese, includeCardsThatAreMarkedAsComplete, card1.Due!.Value, card2.Due!.Value)]
        }, cancellationToken: TestCancellationToken);
        Assert.Equal(1, cards.Count);
    }
}
