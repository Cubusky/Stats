using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Level;

/// <summary>Adds levels up to the stat's maximum.</summary>
/// <param name="Value">The positive number of levels to increase.</param>
public readonly record struct Increase<TInteger>(TInteger Value) : IOperation<Level<TInteger>>
    where TInteger : IBinaryInteger<TInteger>
{
    static Increase()
    {
        OperationMap.Shared.Add<Level<TInteger>, Increase<TInteger>, Level<TInteger>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="level">The level to update.</param>
    /// <param name="increase">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Level<TInteger> level, in Increase<TInteger> increase, Level<TInteger>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(increase.Value, nameof(increase.Value));
        if (increase.Value == TInteger.Zero)
        {
            return;
        }

        if (level.TrySet(level.Value + increase.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Increase<TInteger>(level.Value - oldValue));
        }
    }
}
