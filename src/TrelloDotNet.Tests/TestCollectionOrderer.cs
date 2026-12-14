using TrelloDotNet.Tests.IntegrationTests;
using Xunit.Sdk;
using Xunit.v3;

[assembly: TestCollectionOrderer(typeof(TrelloDotNet.Tests.TestCollectionOrderer))]

namespace TrelloDotNet.Tests;

// Start the longest live test collections first so shorter ones can finish alongside them.
internal sealed class TestCollectionOrderer : ITestCollectionOrderer
{
    private static readonly Type[] LongRunning =
    [
        typeof(CardBoardTransferTests), typeof(CardLifecycleTests), typeof(BatchTests),
        typeof(MemberTests), typeof(ListTests), typeof(CardQueryTests), typeof(CardCreationTests),
        typeof(TokenTests), typeof(RawCallTests), typeof(AutomationEngineTests.ActionTests.CardDataActionTests),
        typeof(AutomationEngineTests.ActionTests.ConditionalChecklistActionTests),
        typeof(AutomationEngineTests.ConditionTests.CoverAndChecklistConditionTests),
        typeof(CardMirrorAndTemplateTests), typeof(ActionTests), typeof(BoardTests), typeof(CardChecklistTests),
        typeof(CardAttachmentTests)
    ];

    IReadOnlyCollection<T> ITestCollectionOrderer.OrderTestCollections<T>(IReadOnlyCollection<T> collections)
        => collections.OrderByDescending(c =>
            c.TestCollectionDisplayName is nameof(CardFilterCollection) or nameof(OrderedCardsCollection) ||
            LongRunning.Any(type => c.TestCollectionDisplayName.Contains(type.FullName!, StringComparison.Ordinal))).ToArray();
}
