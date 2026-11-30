using Chickensoft.Sync;
using Cubusky.Stats.Rpg.HitPoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.HitPoints;

[Collection(RpgOperationCollection.Name)]
public sealed class HealTest
{
    private static IDisposable Subscribe(HitPoints<int> stat, Callback<Heal<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(5, 15, 5)]
    [InlineData(10, 20, 10)]
    [InlineData(20, 20, 10)]
    public void HealIsCappedAndBroadcastsChange(int amount, int expected, int broadcast)
    {
        using var stat = new HitPoints<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Heal<int>(amount), Subscribe, new Heal<int>(broadcast));
        stat.Value.ShouldBe(expected);
        stat.IsDead.ShouldBe(expected <= 0);
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(0, true)]
    public void HealFromDeathBroadcastsDeathState(int initial, bool broadcast)
    {
        using var stat = new HitPoints<int>(initial, 0, int.MaxValue);
        OperationAssertions.VerifyBroadcasts(stat, new Heal<int>(10, true), Subscribe, new Heal<int>(10, broadcast));
        stat.IsDead.ShouldBe(false);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 10)]
    [InlineData(0, 10)]
    public void HealWithNoChangeDoesNotBroadcast(int initial, int amount)
    {
        using var stat = new HitPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Heal<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void NegativeHealThrows(int initial)
    {
        using var stat = new HitPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Heal<int>(-1), nameof(Heal<>.Value));
    }
}
