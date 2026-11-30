using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Level;

/// <summary>Subtracts levels down to the stat's minimum.</summary>
/// <param name="Value">The positive number of levels to decrease.</param>
public readonly record struct Decrease<TInteger>(TInteger Value) : IOperation<Level<TInteger>>
    where TInteger : IBinaryInteger<TInteger>
{
    static Decrease()
    {
        OperationMap.Shared.Add<Level<TInteger>, Decrease<TInteger>, Level<TInteger>.Broadcaster>(Callback);
    }

    /// <summary>Applies this decrease and broadcasts the operation.</summary>
    /// <param name="level">The level to update.</param>
    /// <param name="decrease">The requested decrease.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Level<TInteger> level, in Decrease<TInteger> decrease, Level<TInteger>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(decrease.Value, nameof(decrease.Value));
        if (decrease.Value == TInteger.Zero)
        {
            return;
        }

        if (level.TrySet(level.Value - decrease.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Decrease<TInteger>(oldValue - level.Value));
        }
    }
}
