#if NET10_0_OR_GREATER
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;
using System.Numerics;

namespace Cubusky.Stats.Stat;

/// <summary>Decreases a stat's maximum clamped to the stat's minimum.</summary>
/// <typeparam name="TNumber">The numeric type used by the stat.</typeparam>
/// <param name="Value">The positive amount to subtract from the maximum.</param>
public readonly record struct DecreaseMax<TNumber>(TNumber Value) : IOperation<Stat<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static DecreaseMax()
    {
        OperationMap.Shared.Set<ClampedStat<TNumber>, DecreaseMax<TNumber>, ClampedStat<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this decrease and broadcasts the amount actually removed from the maximum.</summary>
    /// <param name="stat">The stat to update.</param>
    /// <param name="decreaseMax">The requested decrease.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(ClampedStat<TNumber> stat, in DecreaseMax<TNumber> decreaseMax, ClampedStat<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(decreaseMax.Value, nameof(decreaseMax.Value));
        if (decreaseMax.Value == TNumber.Zero)
        {
            return;
        }

        if (stat.TrySetMax(stat.Max - decreaseMax.Value, out var oldMax))
        {
            broadcaster.Broadcast(new DecreaseMax<TNumber>(oldMax - stat.Max));
        }
    }
}
#endif
