using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Currency;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Currency;

[Collection(RpgOperationCollection.Name)]
public sealed class EarnTest
{
    private static IDisposable Subscribe(Currency<int> stat, Callback<Earn<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 2, 12)]
    [InlineData(5, 5, 15)]
    [InlineData(20, 10, 20)]
    public void EarnIncreasesCurrencyAndBroadcastsAmount(int amount, int broadcastAmount, int expectedValue)
    {
        using var stat = new Currency<int>(10, 0, 20);

        OperationAssertions.VerifyBroadcasts(stat, new Earn<int>(amount), Subscribe, new Earn<int>(broadcastAmount));

        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(10, 0)]
    [InlineData(20, 5)]
    public void EarnWithoutEffectiveChangePreservesValue(int initial, int amount)
    {
        using var stat = new Currency<int>(initial, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Earn<int>(amount), Subscribe);
        stat.Value.ShouldBe(initial);
    }

    [Fact]
    public void NegativeEarnThrows()
    {
        using var stat = new Currency<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Earn<int>(-1), nameof(Earn<>.Value));
    }
}
