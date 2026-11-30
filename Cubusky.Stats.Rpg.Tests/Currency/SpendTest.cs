using Chickensoft.Sync;
using Cubusky.Stats.Rpg.Currency;
using Cubusky.Stats.Testing;

namespace Cubusky.Stats.Rpg.Tests.Currency;

[Collection(RpgOperationCollection.Name)]
public sealed class SpendTest
{
    private static IDisposable Subscribe(Currency<int> stat, Callback<Spend<int>> callback) => stat.Bind().On(callback);

    [Theory]
    [InlineData(2, 8)]
    [InlineData(10, 0)]
    public void SpendDecreasesCurrencyAndBroadcastsAmount(int amount, int expectedValue)
    {
        using var stat = new Currency<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Spend<int>(amount), Subscribe, new Spend<int>(amount));
        stat.Value.ShouldBe(expectedValue);
    }

    [Fact]
    public void ZeroSpendDoesNotChangeOrBroadcast()
    {
        using var stat = new Currency<int>(10, 0, 20);
        OperationAssertions.VerifyBroadcasts(stat, new Spend<int>(0), Subscribe);
        stat.Value.ShouldBe(10);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void InvalidSpendThrowsWithoutChangingOrBroadcasting(int amount)
    {
        using var stat = new Currency<int>(10, 0, 20);
        OperationAssertions.VerifyOutOfRange(stat, new Spend<int>(amount), nameof(Spend<>.Value));
    }
}
