using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Currency;

/// <summary>Subtracts currency or throws if insufficient funds.</summary>
/// <param name="Value">The positive amount of currency to spend.</param>
public readonly record struct Spend<TNumber>(TNumber Value) : IOperation<Currency<TNumber>>
    where TNumber : INumber<TNumber>
{
    static Spend()
    {
        OperationMap.Shared.Add<Currency<TNumber>, Spend<TNumber>, Currency<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this decrease and broadcasts the operation.</summary>
    /// <param name="currency">The currency to update.</param>
    /// <param name="spend">The requested decrease.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative or if there are insufficient funds.</exception>
    public static void Callback(Currency<TNumber> currency, in Spend<TNumber> spend, Currency<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(spend.Value, nameof(spend.Value));
        if (spend.Value == TNumber.Zero)
        {
            return;
        }

        ArgumentOutOfRangeException.ThrowIfGreaterThan(spend.Value, currency.Value, nameof(spend.Value));

        currency.Value -= spend.Value;
        broadcaster.Broadcast(spend);
    }
}
