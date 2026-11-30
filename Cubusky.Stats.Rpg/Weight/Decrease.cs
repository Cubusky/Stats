using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Weight;

/// <summary>Subtracts weight down to the stat's minimum.</summary>
/// <param name="Value">The positive amount of weight to decrease.</param>
public readonly record struct Decrease<TNumber>(TNumber Value) : IOperation<Weight<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Decrease()
    {
        OperationMap.Shared.Add<Weight<TNumber>, Decrease<TNumber>, Weight<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this decrease and broadcasts the operation.</summary>
    /// <param name="weight">The weight to update.</param>
    /// <param name="decrease">The requested decrease.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Weight<TNumber> weight, in Decrease<TNumber> decrease, Weight<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(decrease.Value, nameof(decrease.Value));
        if (decrease.Value == TNumber.Zero)
        {
            return;
        }

        if (weight.TrySet(weight.Value - decrease.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Decrease<TNumber>(oldValue - weight.Value));
        }
    }
}
