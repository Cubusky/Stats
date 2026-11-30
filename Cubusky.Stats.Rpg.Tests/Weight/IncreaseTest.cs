using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Weight;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Weight;

[Collection(RpgOperationCollection.Name)]
public sealed class IncreaseTest
{
    private static IDisposable Subscribe(Weight<int> stat, Callback<Increase<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 12, 2)]
    [InlineData(10, 20, 10)]
    [InlineData(20, 20, 10)]
    public void IncreaseClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new Weight<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Increase<int>(amount), Subscribe, new Increase<int>(broadcast));
        stat.Value.ShouldBe(expected);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 10)]
    public void IncreaseWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new Weight<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Increase<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeIncreaseIsRejected()
    {
        using var stat = new Weight<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Increase<int>(-1), nameof(Increase<>.Value));
    }
}
