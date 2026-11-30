using Chickensoft.Sync;
using Cubusky.Stats.Rpg.HitPoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.HitPoints;

[Collection(RpgOperationCollection.Name)]
public sealed class DamageTest
{
    private static IDisposable Subscribe(HitPoints<int> stat, Callback<Damage<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 8, 2)]
    [InlineData(10, 0, 10)]
    [InlineData(20, 0, 10)]
    public void DamageClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new HitPoints<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Damage<int>(amount), Subscribe, new Damage<int>(broadcast));
        stat.Value.ShouldBe(expected);
        stat.IsDead.ShouldBe(expected <= 0);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(0, 10)]
    public void DamageWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new HitPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Damage<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeDamageIsRejected()
    {
        using var stat = new HitPoints<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Damage<int>(-1), nameof(Damage<>.Value));
    }
}
