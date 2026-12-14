using TrelloDotNet.Model;
using TrelloDotNet.Model.Options;
using TrelloDotNet.Model.Options.GetCardOptions;

namespace TrelloDotNet.Tests.IntegrationTests;

/// <summary>
/// Shares Cards with distinct creation times across filtering and ordering tests.
/// </summary>
[CollectionDefinition(nameof(OrderedCardsCollection))]
public sealed class OrderedCardsCollection : ICollectionFixture<OrderCardsFixture>;

[Collection(nameof(OrderedCardsCollection))]
public class CardsConditionCreatedTests(OrderCardsFixture fixture) : TestBase(fixture.TrelloClient)
{
    [Theory]
    [InlineData(CardsConditionDate.AnyOfThese, 1, 0)]
    [InlineData(CardsConditionDate.AnyOfThese, 2, 0, 1)]
    [InlineData(CardsConditionDate.Equal, 1, 0)]
    [InlineData(CardsConditionDate.Equal, 0, 0, 1)]
    [InlineData(CardsConditionDate.NotEqual, 2, 0)]
    [InlineData(CardsConditionDate.NotEqual, 3, 0, 1)]
    [InlineData(CardsConditionDate.Between, 3, 0, 2)]
    [InlineData(CardsConditionDate.NotBetween, 1, 0, 1)]
    [InlineData(CardsConditionDate.GreaterThan, 2, 0)]
    [InlineData(CardsConditionDate.GreaterThanOrEqual, 3, 0)]
    [InlineData(CardsConditionDate.LessThan, 0, 0)]
    [InlineData(CardsConditionDate.LessThanOrEqual, 1, 0)]
    [InlineData(CardsConditionDate.NoneOfThese, 2, 0)]
    [InlineData(CardsConditionDate.NoneOfThese, 1, 0, 1)]
    public async Task FiltersCardsByCreatedDate(CardsConditionDate condition, int expectedCount, params int[] cardIndexes)
    {
        DateTimeOffset[] timestamps = cardIndexes.Select(index => fixture.Cards[index].Created!.Value).ToArray();

        List<Card> cards = await GetCardsAsync(CardsFilterCondition.Created(condition, timestamps));

        Assert.Equal(expectedCount, cards.Count);
    }

    [Theory]
    [InlineData(CardsConditionDate.DoNotHaveAnyValue)]
    [InlineData(CardsConditionDate.HasAnyValue)]
    public async Task RejectsCreatedDateConditionsWithoutValues(CardsConditionDate condition)
    {
        await Assert.ThrowsAsync<TrelloApiException>(() => GetCardsAsync(CardsFilterCondition.Created(condition)));
    }

    private async Task<List<Card>> GetCardsAsync(CardsFilterCondition condition)
    {
        return await TrelloClient.GetCardsOnBoardAsync(fixture.BoardId!, new GetCardOptions
        {
            CardFields = new CardFields(CardFieldsType.Name),
            FilterConditions = [condition]
        }, cancellationToken: TestCancellationToken);
    }
}
