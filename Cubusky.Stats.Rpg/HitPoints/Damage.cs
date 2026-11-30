using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.HitPoints;

/// <summary>Subtracts hit points down to the stat's minimum.</summary>
/// <param name="Value">The positive amount of hit points to damage.</param>
public readonly record struct Damage<TNumber>(TNumber Value) : IOperation<HitPoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Damage()
    {
        OperationMap.Shared.Add<HitPoints<TNumber>, Damage<TNumber>, HitPoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this damage and broadcasts the operation.</summary>
    /// <param name="hitPoints">The hit points to update.</param>
    /// <param name="damage">The requested damage.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(HitPoints<TNumber> hitPoints, in Damage<TNumber> damage, HitPoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damage.Value, nameof(damage.Value));
        if (damage.Value == TNumber.Zero)
        {
            return;
        }

        if (hitPoints.TrySet(hitPoints.Value - damage.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Damage<TNumber>(oldValue - hitPoints.Value));
        }
    }
}
