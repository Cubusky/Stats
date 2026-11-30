using Chickensoft.Sync;
using Cubusky.Stats.Rpg.ManaPoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.ManaPoints;

[Collection(RpgOperationCollection.Name)]
public sealed class ConsumeTest
{
    private static IDisposable Subscribe(ManaPoints<int> stat, Callback<Consume<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 8, 2)]
    [InlineData(10, 0, 10)]
    [InlineData(20, 0, 10)]
    public void ConsumeClampsAndBroadcastsActualChange(int amount, int expected, int broadcast)
    {
        using var stat = new ManaPoints<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Consume<int>(amount), Subscribe, new Consume<int>(broadcast));
        stat.Value.ShouldBe(expected);
        stat.IsDepleted.ShouldBe(expected <= 0);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(0, 10)]
    public void ConsumeWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new ManaPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Consume<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeConsumeIsRejected()
    {
        using var stat = new ManaPoints<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Consume<int>(-1), nameof(Consume<>.Value));
    }
}
