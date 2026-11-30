using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Weight;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Weight;

[Collection(RpgOperationCollection.Name)]
public sealed class DecreaseTest
{
    private static IDisposable Subscribe(Weight<int> stat, Callback<Decrease<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 8, 2)]
    [InlineData(10, 0, 10)]
    [InlineData(20, 0, 10)]
    public void DecreaseClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new Weight<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Decrease<int>(amount), Subscribe, new Decrease<int>(broadcast));
        stat.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(0, 10)]
    public void DecreaseWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new Weight<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Decrease<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeDecreaseIsRejected()
    {
        using var stat = new Weight<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Decrease<int>(-1), nameof(Decrease<>.Value));
    }
}
