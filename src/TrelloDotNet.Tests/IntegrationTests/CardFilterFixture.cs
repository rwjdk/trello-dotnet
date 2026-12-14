using TrelloDotNet.Model;
using TrelloDotNet.Model.Options.AddCardOptions;

namespace TrelloDotNet.Tests.IntegrationTests;

/// <summary>
/// Shares one read-only Board across the Card filter tests.
/// </summary>
[CollectionDefinition(nameof(CardFilterCollection))]
public sealed class CardFilterCollection : ICollectionFixture<CardFilterFixture>;

/// <summary>
/// Creates three Cards with distinct values for each filter.
/// </summary>
public sealed class CardFilterFixture : TestFixtureWithNewBoard
{
    internal (Card First, Card Second, Card Third) Cards { get; private set; }
    internal (Card First, Card Second, Card Third) ByDescription => (Cards.Second, Cards.Third, Cards.First);
    internal (List First, List Second, List Third) Lists { get; private set; }
    internal (Label Red, Label Green, Label Sky) Labels { get; private set; }
    internal Member Member { get; private set; } = null!;

    /// <summary>
    /// Creates the Lists, Labels and Cards before the collection runs.
    /// </summary>
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();
        List[] lists = await Task.WhenAll(Enumerable.Range(1, 3).Select(i => AddDummyList(BoardId!, $"List {i}")));
        Lists = (lists[0], lists[1], lists[2]);
        Label[] labels = await Task.WhenAll(new[] { "red", "green", "sky" }.Select(color =>
            TrelloClient.AddLabelAsync(new Label(BoardId!, color, color), cancellationToken: TestCancellationToken)));
        Labels = (labels[0], labels[1], labels[2]);
        Member = await TrelloClient.GetTokenMemberAsync(cancellationToken: TestCancellationToken);

        // Rotate descriptions so filtering by Name instead of Description fails.
        DateTimeOffset today = DateTimeOffset.UtcNow;
        Card[] cards = await Task.WhenAll(
            AddAsync(Lists.First, "Card 1", "Card 3", -1, [Labels.Red.Id, Labels.Green.Id], [Member.Id]),
            AddAsync(Lists.Second, "Card 2", "Card 1", 0, [Labels.Sky.Id], []),
            AddAsync(Lists.Third, "Card 3", "Card 2", 1, [], [Member.Id]));
        Cards = (cards[0], cards[1], cards[2]);

        Task<Card> AddAsync(List list, string name, string description, int day, List<string> labelIds, List<string> memberIds)
        {
            return TrelloClient.AddCardAsync(new AddCardOptions(list.Id, name, description)
            {
                Start = today.AddDays(day - 3),
                Due = today.AddDays(day),
                LabelIds = labelIds,
                MemberIds = memberIds
            }, TestCancellationToken);
        }
    }
}
