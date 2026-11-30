using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Weight;

/// <summary>Adds weight up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of weight to add.</param>
public readonly record struct Increase<TNumber>(TNumber Value) : IOperation<Weight<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Increase()
    {
        OperationMap.Shared.Add<Weight<TNumber>, Increase<TNumber>, Weight<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="weight">The weight to update.</param>
    /// <param name="increase">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Weight<TNumber> weight, in Increase<TNumber> increase, Weight<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(increase.Value, nameof(increase.Value));
        if (increase.Value == TNumber.Zero)
        {
            return;
        }

        if (weight.TrySet(weight.Value + increase.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Increase<TNumber>(weight.Value - oldValue));
        }
    }
}
