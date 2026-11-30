using Chickensoft.Sync;
using Cubusky.Stats.Rpg.ExperiencePoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.ExperiencePoints;

[Collection(RpgOperationCollection.Name)]
public sealed class IncreaseTest
{
    private static IDisposable Subscribe(ExperiencePoints<int> stat, Callback<Increase<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 0, 17, 2, 0)]
    [InlineData(5, 0, 20, 5, 0)]
    [InlineData(20, 0, 20, 5, 0)]
    [InlineData(5, 1, 10, 5, 1)]
    [InlineData(7, 1, 12, 7, 1)]
    [InlineData(7, 10, 12, 7, 1)]
    [InlineData(17, 2, 12, 17, 2)]
    [InlineData(25, 2, 20, 25, 2)]
    [InlineData(27, 1, 20, 15, 1)]
    public void IncreaseRespectsLoopLimitAndBroadcastsAppliedAmount(int amount, int allowedLoops, int expected, int broadcastAmount, int broadcastLoops)
    {
        using var stat = new ExperiencePoints<int>(15, 10, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Increase<int>(amount, allowedLoops), Subscribe, new Increase<int>(broadcastAmount, broadcastLoops));
        stat.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(15, 0)]
    [InlineData(20, 1)]
    public void IncreaseWithoutEffectiveChangeDoesNotBroadcast(int initial, int amount)
    {
        using var stat = new ExperiencePoints<int>(initial, 10, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Increase<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeIncreaseIsRejected()
    {
        using var stat = new ExperiencePoints<int>(15, 10, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Increase<int>(-1), nameof(Increase<>.Value));
    }
}
