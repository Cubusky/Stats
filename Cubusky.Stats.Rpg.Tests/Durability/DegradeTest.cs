using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Durability;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Durability;

[Collection(RpgOperationCollection.Name)]
public sealed class DegradeTest
{
    private static IDisposable Subscribe(Durability<int> stat, Callback<Degrade<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 8, 2)]
    [InlineData(10, 0, 10)]
    [InlineData(20, 0, 10)]
    public void DegradeClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new Durability<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Degrade<int>(amount), Subscribe, new Degrade<int>(broadcast));
        stat.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(0, 10)]
    public void DegradeWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new Durability<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Degrade<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeDegradeIsRejected()
    {
        using var stat = new Durability<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Degrade<int>(-1), nameof(Degrade<>.Value));
    }
}
