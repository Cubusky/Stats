using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Durability;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Durability;

[Collection(RpgOperationCollection.Name)]
public sealed class RepairTest
{
    private static IDisposable Subscribe(Durability<int> stat, Callback<Repair<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 12, 2)]
    [InlineData(10, 20, 10)]
    [InlineData(20, 20, 10)]
    public void RepairClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new Durability<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Repair<int>(amount), Subscribe, new Repair<int>(broadcast));
        stat.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 10)]
    public void RepairWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new Durability<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Repair<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeRepairIsRejected()
    {
        using var stat = new Durability<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Repair<int>(-1), nameof(Repair<>.Value));
    }
}
