using Chickensoft.Sync;
using Cubusky.Stats.Stat;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Tests.Stat;

[Collection(OperationCollection.Name)]
public sealed class IncreaseMaxTest
{
    private static IDisposable Subscribe(ClampedStat<int> stat, Callback<IncreaseMax<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(5, IncreaseMaxRecovery.None, 15, 0)]
    [InlineData(5, IncreaseMaxRecovery.Recover, 15, 5)]
    [InlineData(5, IncreaseMaxRecovery.FullRecover, 15, 15)]
    public void IncreasingMaxAppliesConfiguredRecovery(int amount, IncreaseMaxRecovery recovery, int expectedMax, int expectedValue)
    {
        using var stat = new ClampedStat<int>(0, -10, 10);
        var operation = new IncreaseMax<int>(amount, recovery);

        OperationAssertions.VerifyBroadcasts(stat, operation, Subscribe, operation);

        stat.Max.ShouldBe(expectedMax);
        stat.Value.ShouldBe(expectedValue);
    }

    [Fact]
    public void ZeroIncreaseDoesNotBroadcast()
    {
        using var stat = new ClampedStat<int>(0, -10, 10);
        OperationAssertions.VerifyBroadcasts(stat, new IncreaseMax<int>(0), Subscribe);
    }

    [Fact]
    public void NegativeIncreaseThrows()
    {
        using var stat = new ClampedStat<int>(0, -10, 10);
        OperationAssertions.VerifyOutOfRange(stat, new IncreaseMax<int>(-5), nameof(IncreaseMax<>.Value));
    }
}
