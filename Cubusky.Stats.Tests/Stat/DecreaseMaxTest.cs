using Chickensoft.Sync;
using Cubusky.Stats.Stat;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Tests.Stat;

[Collection(OperationCollection.Name)]
public sealed class DecreaseMaxTest
{
    private static IDisposable Subscribe(ClampedStat<int> stat, Callback<DecreaseMax<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(5, 5, 5, 0)]
    [InlineData(15, 15, -5, -5)]
    [InlineData(25, 20, -10, -10)]
    public void DecreasingMaxClampsStateAndBroadcastsActualDecrease(int amount, int broadcastAmount, int expectedMax, int expectedValue)
    {
        using var stat = new ClampedStat<int>(0, -10, 10);

        OperationAssertions.VerifyBroadcasts(stat, new DecreaseMax<int>(amount), Subscribe, new DecreaseMax<int>(broadcastAmount));

        stat.Max.ShouldBe(expectedMax);
        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(-10, 5)]
    public void ZeroDecreaseDoesNotBroadcast(int initial, int amount)
    {
        using var stat = new ClampedStat<int>(-10, -10, initial);
        OperationAssertions.VerifyBroadcasts(stat, new DecreaseMax<int>(amount), Subscribe);
        stat.Max.ShouldBe(initial);
    }

    [Fact]
    public void NegativeDecreaseThrows()
    {
        using var stat = new ClampedStat<int>(0, -10, 10);
        OperationAssertions.VerifyOutOfRange(stat, new DecreaseMax<int>(-5), nameof(DecreaseMax<>.Value));
    }
}
