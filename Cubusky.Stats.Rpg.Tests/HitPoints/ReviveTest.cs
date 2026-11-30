using Chickensoft.Sync;
using Cubusky.Stats.Rpg.HitPoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.HitPoints;

[Collection(RpgOperationCollection.Name)]
public sealed class ReviveTest
{
    private static IDisposable Subscribe(HitPoints<int> stat, Callback<Revive<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(5, 5, 5)]
    [InlineData(15, 15, 15)]
    [InlineData(25, 20, 20)]
    public void ReviveOnlyChangesDeadHitPoints(int amount, int expected, int broadcast)
    {
        using var stat = new HitPoints<int>(0, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Revive<int>(amount), Subscribe, new Revive<int>(broadcast));
        stat.Value.ShouldBe(expected);
        stat.IsDead.ShouldBe(false);
    }

    [Theory]
    [InlineData(10, 10)]
    [InlineData(0, 0)]
    public void ReviveWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new HitPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Revive<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void NegativeReviveThrows(int initial)
    {
        using var stat = new HitPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Revive<int>(-1), nameof(Revive<>.Value));
    }
}
