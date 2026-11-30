#if NET10_0_OR_GREATER
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;
using System.Numerics;

namespace Cubusky.Stats.Stat;

/// <summary>Specifies how the current value is recovered when the maximum value increases.</summary>
public enum IncreaseMaxRecovery
{
    /// <summary>Do not recover the current value.</summary>
    None,

    /// <summary>Recover the current value by the same amount as the maximum increase.</summary>
    Recover,

    /// <summary>Recover the current value to the new maximum.</summary>
    FullRecover,
}

/// <summary>Increases a stat's maximum and optionally increases its current value by the same amount.</summary>
/// <typeparam name="TNumber">The numeric type used by the stat.</typeparam>
/// <param name="Value">The positive amount to add to the maximum.</param>
/// <param name="Recovery">Whether- and how to recover the current value.</param>
public readonly record struct IncreaseMax<TNumber>(TNumber Value, IncreaseMaxRecovery Recovery = IncreaseMaxRecovery.None) : IOperation<Stat<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static IncreaseMax()
    {
        OperationMap.Shared.Set<ClampedStat<TNumber>, IncreaseMax<TNumber>, ClampedStat<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="stat">The stat to update.</param>
    /// <param name="increaseMax">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(ClampedStat<TNumber> stat, in IncreaseMax<TNumber> increaseMax, ClampedStat<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(increaseMax.Value, nameof(increaseMax.Value));
        if (increaseMax.Value == TNumber.Zero)
        {
            return;
        }

        stat.Max += increaseMax.Value;
        broadcaster.Broadcast(increaseMax);

        stat.Value = increaseMax.Recovery switch
        {
            IncreaseMaxRecovery.None => stat.Value,
            IncreaseMaxRecovery.Recover => stat.Value + increaseMax.Value,
            IncreaseMaxRecovery.FullRecover => stat.Max,
            _ => throw new ArgumentOutOfRangeException(nameof(increaseMax.Recovery), increaseMax.Recovery, "Invalid recovery option."),
        };
    }
}
#endif
