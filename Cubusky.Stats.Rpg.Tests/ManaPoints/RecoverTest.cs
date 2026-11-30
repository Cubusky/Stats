using Chickensoft.Sync;
using Cubusky.Stats.Rpg.ManaPoints;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.ManaPoints;

[Collection(RpgOperationCollection.Name)]
public sealed class RecoverTest
{
    private static IDisposable Subscribe(ManaPoints<int> stat, Callback<Recover<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(5, 15, 5)]
    [InlineData(10, 20, 10)]
    [InlineData(20, 20, 10)]
    public void RecoverIsCappedAndBroadcastsChange(int amount, int expected, int broadcast)
    {
        using var stat = new ManaPoints<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Recover<int>(amount), Subscribe, new Recover<int>(broadcast));
        stat.Value.ShouldBe(expected);
        stat.IsDepleted.ShouldBe(expected <= 0);
    }

    [Theory]
    [InlineData(5, false)]
    [InlineData(0, true)]
    public void RecoverFromDepletionBroadcastsDepletionState(int initial, bool broadcast)
    {
        using var stat = new ManaPoints<int>(initial, 0, int.MaxValue);
        OperationAssertions.VerifyBroadcasts(stat, new Recover<int>(10, true), Subscribe, new Recover<int>(10, broadcast));
        stat.IsDepleted.ShouldBe(false);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 10)]
    public void RecoverWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new ManaPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Recover<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10)]
    public void NegativeRecoverIsRejectedEvenWhenDepleted(int initial)
    {
        using var stat = new ManaPoints<int>(initial, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Recover<int>(-1), nameof(Recover<>.Value));
    }
}
