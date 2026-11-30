using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Currency;

/// <summary>Adds currency up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of currency to earn.</param>
public readonly record struct Earn<TNumber>(TNumber Value) : IOperation<Currency<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Earn()
    {
        OperationMap.Shared.Add<Currency<TNumber>, Earn<TNumber>, Currency<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="currency">The currency to update.</param>
    /// <param name="earn">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Currency<TNumber> currency, in Earn<TNumber> earn, Currency<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(earn.Value, nameof(earn.Value));
        if (earn.Value == TNumber.Zero)
        {
            return;
        }

        if (currency.TrySet(currency.Value + earn.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Earn<TNumber>(currency.Value - oldValue));
        }
    }
}
